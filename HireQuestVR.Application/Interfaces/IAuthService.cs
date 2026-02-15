using HireQuestVR.Application.DTOs.Auth;
using HireQuestVR.Application.DTOs.Auth.change_password;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface IAuthService
    {
       // Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request);
        Task<bool> RevokeTokenAsync(string userId);
        Task<AuthResponse?> VerifyEmailAsync(string email, string otpCode);
        Task<(bool success, string? message, AuthResponse? response)> RegisterAsync(RegisterRequest request);

        // Password Reset
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
        Task<bool> ChangePasswordAsync(string userId, ChangePasswordRequest request);

        // Email Change
        Task<bool> RequestEmailChangeAsync(string userId, string newEmail);
        Task<bool> VerifyEmailChangeAsync(string userId, VerifyEmailChangeRequest request);


        Task<AuthResponse> GenerateTokensForUserAsync(string userId);
        Task<string> GenerateVRLoginCodeAsync(string userId);
        Task<AuthResponse?> VRLoginAsync(string code);
    }
}
