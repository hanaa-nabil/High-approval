using AutoMapper;
using Azure.Core;
using HireQuestVR.Application.DTOs.Auth;
using HireQuestVR.Application.DTOs.Auth.change_password;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HireQuestVR.Infrastructure.Services.authorization
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<User> userManager,
            IJwtService jwtService,
            IConfiguration configuration,
            IOtpService otpService,
            IEmailService emailService,
            IMapper mapper,
            IMemoryCache cache,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _configuration = configuration;
            _otpService = otpService;
            _emailService = emailService;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return null;

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
                return null;

            if (user.EmailConfirmed)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
                return await GenerateAuthResponse(user);
            }

            await _otpService.SendOtpAsync(request.Email);
            return null;
        }

        public async Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
                return null;

            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null ||
                user.RefreshToken != request.RefreshToken ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return null;

            return await GenerateAuthResponse(user);
        }

        public async Task<(bool success, string? message, AuthResponse? response)> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return (false, "Email already exists", null);

            var user = _mapper.Map<User>(request);

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)), null);
            if (string.IsNullOrWhiteSpace(user.ProfilePictureURL))
            {
                user.ProfilePictureURL = GetDefaultAvatar(user.FirstName, user.LastName);
            }
            await _otpService.SendOtpAsync(user.Email);

            return (true, "OTP sent to email", null);
        }

        public async Task<bool> RevokeTokenAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Logout attempt for non-existent user: {UserId}", userId);
                return false;
            }
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                _logger.LogInformation("User logged out successfully: {UserId}", userId);
            }
            else
            {
                _logger.LogError("Failed to logout user {UserId}: {Errors}",
                    userId, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return result.Succeeded;
        }

        public async Task<AuthResponse?> VerifyEmailAsync(string email, string otpCode)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("User not found for email: {Email}", email);
                return null;
            }

            var isOtpValid = await _otpService.VerifyOtpAsync(email, otpCode);
            if (!isOtpValid)
            {
                _logger.LogWarning("Invalid OTP for email: {Email}", email);
                return null;
            }

            // Explicitly set email confirmed
            user.EmailConfirmed = true;
            user.LastLoginAt = DateTime.UtcNow;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                _logger.LogError("Failed to update user email confirmation: {Errors}",
                    string.Join(", ", updateResult.Errors.Select(e => e.Description)));
                return null;
            }

            _logger.LogInformation("Email confirmed successfully for user: {Email}", email);

            return await GenerateAuthResponse(user);
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return true;

            await _otpService.SendOtpAsync(email);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return false;
            }

            var isOtpValid = await _otpService.VerifyOtpAsync(request.Email, request.OtpCode);
            if (!isOtpValid)
            {
                return false;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

            if (!result.Succeeded)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var result = await _userManager.ChangePasswordAsync(
                user,
                request.CurrentPassword,
                request.NewPassword);

            return result.Succeeded;
        }

        public async Task<bool> RequestEmailChangeAsync(string userId, string newEmail)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var existingUser = await _userManager.FindByEmailAsync(newEmail);
            if (existingUser != null)
                return false;

            user.Email = newEmail;
            user.UserName = newEmail;
            user.NormalizedEmail = newEmail.ToUpper();
            user.NormalizedUserName = newEmail.ToUpper();
            user.EmailConfirmed = false;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return false;

            await _otpService.SendOtpAsync(newEmail);

            return true;
        }

        public async Task<bool> VerifyEmailChangeAsync(string userId, VerifyEmailChangeRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var isOtpValid = await _otpService.VerifyOtpAsync(request.NewEmail, request.VerificationCode);
            if (!isOtpValid)
                return false;

            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            return true;
        }

        public async Task<string> GenerateVRLoginCodeAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogError("User not found: {UserId}", userId);
                throw new InvalidOperationException("User not found");
            }

            if (!user.EmailConfirmed)
            {
                _logger.LogWarning("Email not confirmed for user: {UserId}", userId);
                throw new InvalidOperationException("Email not confirmed");
            }

            // Generate 6-digit code
            var random = new Random();
            var code = random.Next(0, 999999).ToString("D6");

            // Store in cache with 10 minute expiration
            var cacheKey = $"vr_login:{code}";
            _cache.Set(cacheKey, userId, TimeSpan.FromMinutes(10));

            _logger.LogInformation("VR login code generated for user {UserId}: {Code}", userId, code);

            return code;
        }

        public async Task<AuthResponse?> VRLoginAsync(string code)
        {
            var cacheKey = $"vr_login:{code}";

            if (!_cache.TryGetValue(cacheKey, out string userId))
            {
                _logger.LogWarning("Invalid VR login code attempt: {Code}", code);
                return null;
            }

            // Remove code from cache (one-time use)
            _cache.Remove(cacheKey);

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogError("User not found for VR login: {UserId}", userId);
                return null;
            }

            if (!user.EmailConfirmed)
            {
                _logger.LogWarning("Email not confirmed for VR login: {UserId}", userId);
                return null;
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("VR login successful for user: {UserId}", userId);

            return await GenerateAuthResponse(user);
        }

        private async Task<AuthResponse> GenerateAuthResponse(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var token = _jwtService.GenerateAccessToken(claims);
            var refreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
                Convert.ToDouble(_configuration["JwtSettings:RefreshTokenExpirationDays"]));
            await _userManager.UpdateAsync(user);

            return new AuthResponse(
                token,
                refreshToken,
                DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["JwtSettings:ExpirationMinutes"])),
                user.Email!,
                user.Id
            );
        }

        public async Task<AuthResponse> GenerateTokensForUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }
            if (!user.EmailConfirmed)
            {
                throw new InvalidOperationException("Email not verified");
            }

            var roles = await _userManager.GetRolesAsync(user);

            // Generate JWT token (reuse your existing method)
            var token = GenerateJwtToken(user, roles);

            var refreshToken = GenerateRefreshToken();

            // Update user's refresh token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var expiration = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["JWT:ExpirationHours"] ?? "1"));

            return new AuthResponse(
                Token: token,
                RefreshToken: refreshToken,
                Expiration: expiration,
                Email: user.Email!,
                UserId: user.Id
            );
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        private string GenerateJwtToken(User user, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["JWT:ExpirationHours"] ?? "1"));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string GetDefaultAvatar(string firstName, string lastName)
        {
            return $"https://ui-avatars.com/api/?name={firstName}+{lastName}&background=random&size=200&bold=true";
        }
    }
}