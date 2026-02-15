using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendOtpEmailAsync(string toEmail, string otpCode, string userName);
        Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetToken, string userName);
        Task<bool> SendEmailChangeVerificationAsync(string toEmail, string verificationCode, string userName);
    
    }
}
