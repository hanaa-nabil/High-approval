using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Common.Constants
{
    public static class AuthConstants
    {
        public const string RegistrationFailed = "Registration failed. Email may already be in use.";
        public const string UserRegisteredSuccessfully = "User registered successfully";
        public const string InvalidEmailOrPassword = "Invalid email or password";
        public const string LoginSuccessful = "Login successful";
        public const string InvalidOrExpiredRefreshToken = "Invalid or expired refresh token";
        public const string TokenRefreshedSuccessfully = "Token refreshed successfully";
        public const string UserNotFound = "User not found";
        public const string FailedToRevokeToken = "Failed to revoke token";
        public const string TokenRevokedSuccessfully = "Token revoked successfully";
        public const string UserRetrievedSuccessfully = "User retrieved successfully";
        //otp
        public const string OtpSentSuccessfully = "OTP sent successfully to your email";
        public const string InvalidOtp = "Invalid or expired OTP";
        public const string OtpVerifiedSuccessfully = "OTP verified successfully";
        public const string EmailAlreadyVerified = "Email is already verified";
        public const string EmailNotVerified = "Please verify your email first";
        // Password Reset
        public const string PasswordResetEmailSent = "Password reset TOKEN sent to your email";
        public const string InvalidResetToken = "Invalid or expired reset token";
        public const string PasswordResetSuccessful = "Password reset successful";
        public const string PasswordResetFailed = "Password reset failed";

        // Change Password
        public const string PasswordChangedSuccessfully = "Password changed successfully";
        public const string CurrentPasswordIncorrect = "Current password is incorrect";
        public const string PasswordChangeFailed = "Password change failed";

        // Change Email
        public const string EmailChangeVerificationSent = "Verification code sent to new email";
        public const string EmailChangedSuccessfully = "Email changed successfully";
        public const string EmailAlreadyInUse = "Email is already in use";
        public const string InvalidEmailChangeToken = "Invalid or expired email change token";

    }
}
