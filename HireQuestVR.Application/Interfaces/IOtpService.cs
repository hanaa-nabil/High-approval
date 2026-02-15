using HireQuestVR.Application.DTOs.Auth.OTP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface IOtpService
    {
        Task<OtpResponse?> SendOtpAsync(string email);
        Task<bool> VerifyOtpAsync(string email, string otpCode);
        Task<OtpResponse?> ResendOtpAsync(string email);
    }
}
