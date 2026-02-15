using AutoMapper;
using HireQuestVR.Application.Common;
using HireQuestVR.Application.Common.Constants;
using HireQuestVR.Application.DTOs.Auth;
using HireQuestVR.Application.DTOs.Auth.change_password;
using HireQuestVR.Application.DTOs.Auth.OTP;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models;
using HireQuestVR.Infrastructure.Services.authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IOtpService _otpService;
        private readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            IOtpService otpService,
            IMapper mapper,
            UserManager<User> userManager,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _otpService = otpService;
            _mapper = mapper;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<string>>> Register(RegisterRequest request)
        {
            var (success, message, response) = await _authService.RegisterAsync(request);

            if (!success)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(
                    message ?? AuthConstants.RegistrationFailed));
            }

            return Ok(ApiResponse<string>.SuccessResponse(
                AuthConstants.OtpSentSuccessfully,
                AuthConstants.UserRegisteredSuccessfully));
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null)
            {
                return BadRequest(ApiResponse<AuthResponse>.ErrorResponse(
                    AuthConstants.EmailNotVerified));
            }

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                AuthConstants.LoginSuccessful));
        }

        [HttpPost("verify-Email")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> VerifyEmail(VerifyOtpRequest request)
        {
            var result = await _authService.VerifyEmailAsync(request.Email, request.OtpCode);
            if (result == null)
                return BadRequest(ApiResponse<AuthResponse>.ErrorResponse(
                    AuthConstants.InvalidOtp));

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                AuthConstants.OtpVerifiedSuccessfully));
        }

        [HttpPost("resend-otp")]
        public async Task<ActionResult<ApiResponse<OtpResponse>>> ResendOtp(ResendOtpRequest request)
        {
            var result = await _otpService.ResendOtpAsync(request.Email);
            if (result == null)
                return BadRequest(ApiResponse<OtpResponse>.ErrorResponse(
                    AuthConstants.UserNotFound));

            return Ok(ApiResponse<OtpResponse>.SuccessResponse(
                result,
                AuthConstants.OtpSentSuccessfully));
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> RefreshToken(RefreshTokenRequest request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            if (result == null)
                return Unauthorized(ApiResponse<AuthResponse>.ErrorResponse(
                    AuthConstants.InvalidOrExpiredRefreshToken));

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                AuthConstants.TokenRefreshedSuccessfully));
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse<bool>>> RevokeToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<bool>.ErrorResponse(AuthConstants.UserNotFound));

            var result = await _authService.RevokeTokenAsync(userId);
            if (!result)
                return BadRequest(ApiResponse<bool>.ErrorResponse(AuthConstants.FailedToRevokeToken));

            return Ok(ApiResponse<bool>.SuccessResponse(true, AuthConstants.TokenRevokedSuccessfully));
          
        }

        //  Lightweight user info for unity
        [Authorize]
        [HttpGet("me")]
        public ActionResult<ApiResponse<object>> GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<object>.ErrorResponse("User not authenticated"));

            var userData = new
            {
                userId,
                email,
                name
            };

            return Ok(ApiResponse<object>.SuccessResponse(userData, AuthConstants.UserRetrievedSuccessfully));
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<ApiResponse<string>>> ForgotPassword(ForgotPasswordRequest request)
        {
            await _authService.ForgotPasswordAsync(request.Email);
            return Ok(ApiResponse<string>.SuccessResponse(
                "If your email exists, you will receive a password reset code.",
                "Password reset code sent"));
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<ApiResponse<bool>>> ResetPassword(ResetPasswordRequest request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            if (!result)
                return BadRequest(ApiResponse<bool>.ErrorResponse(AuthConstants.InvalidResetToken));

            _logger.LogInformation("Password reset attempt for email: {Email}", request.Email);

            return Ok(ApiResponse<bool>.SuccessResponse(
                true,
                AuthConstants.PasswordResetSuccessful));
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResponse<bool>>> ChangePassword(ChangePasswordRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<bool>.ErrorResponse(AuthConstants.UserNotFound));

            var result = await _authService.ChangePasswordAsync(userId, request);
            if (!result)
                return BadRequest(ApiResponse<bool>.ErrorResponse(AuthConstants.CurrentPasswordIncorrect));

            return Ok(ApiResponse<bool>.SuccessResponse(
                true,
                AuthConstants.PasswordChangedSuccessfully));
        }

        [Authorize]
        [HttpPost("request-email-change")]
        public async Task<ActionResult<ApiResponse<string>>> RequestEmailChange(ChangeEmailRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<string>.ErrorResponse(AuthConstants.UserNotFound));

            var result = await _authService.RequestEmailChangeAsync(userId, request.NewEmail);
            if (!result)
                return BadRequest(ApiResponse<string>.ErrorResponse(AuthConstants.EmailAlreadyInUse));

            return Ok(ApiResponse<string>.SuccessResponse(
                AuthConstants.EmailChangeVerificationSent,
                AuthConstants.EmailChangeVerificationSent));
        }

        [Authorize]
        [HttpPost("verify-email-change")]
        public async Task<ActionResult<ApiResponse<bool>>> VerifyEmailChange(VerifyEmailChangeRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<bool>.ErrorResponse(AuthConstants.UserNotFound));

            var result = await _authService.VerifyEmailChangeAsync(userId, request);
            if (!result)
                return BadRequest(ApiResponse<bool>.ErrorResponse(AuthConstants.InvalidEmailChangeToken));

            return Ok(ApiResponse<bool>.SuccessResponse(
                true,
                AuthConstants.EmailChangedSuccessfully));
        }

        [Authorize]
        [HttpPost("generate-vr-code")]
        public async Task<ActionResult<ApiResponse<VRCodeResponse>>> GenerateVRCode()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<VRCodeResponse>.ErrorResponse(AuthConstants.UserNotFound));

                var code = await _authService.GenerateVRLoginCodeAsync(userId);

                var response = new VRCodeResponse
                {
                    Code = code,
                    FormattedCode = $"{code.Substring(0, 3)}-{code.Substring(3, 3)}",
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10)
                };

                return Ok(ApiResponse<VRCodeResponse>.SuccessResponse(
                    response,
                    "VR login code generated successfully. Enter this code in your VR headset."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating VR code");
                return BadRequest(ApiResponse<VRCodeResponse>.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("vr-login")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> VRLogin([FromBody] VRLoginRequest request)
        {
            var result = await _authService.VRLoginAsync(request.Code);

            if (result == null)
                return BadRequest(ApiResponse<AuthResponse>.ErrorResponse(
                    "Invalid or expired VR login code"));

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                "VR login successful"));
        }
    }
}
