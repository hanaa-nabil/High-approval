using HireQuestVR.Application.Common.Constants;
using HireQuestVR.Application.DTOs.Auth.OTP;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.authorization
{
    public class OtpService : IOtpService
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public OtpService(
            UserManager<User> userManager,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<OtpResponse?> SendOtpAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return null;

            //if (user.EmailConfirmed)
            //    return null;

            var otpCode = GenerateOtpCode();
            var expirationMinutes = int.Parse(_configuration[ConfigurationKeys.OtpExpirationMinutes] ?? "10");
            var expiryTime = DateTime.UtcNow.AddMinutes(expirationMinutes);

            user.OtpCode = otpCode;
            user.OtpExpiryTime = expiryTime;
            user.OtpAttempts = 0;

            await _userManager.UpdateAsync(user);

            var emailSent = await _emailService.SendOtpEmailAsync(
                user.Email!,
                otpCode,
                $"{user.FirstName} {user.LastName}");

            if (!emailSent)
                return null;

            return new OtpResponse(AuthConstants.OtpSentSuccessfully, expiryTime);
        }

        public async Task<bool> VerifyOtpAsync(string email, string otpCode)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;

            //if (user.EmailConfirmed)
            //    return false;

            if (string.IsNullOrEmpty(user.OtpCode) ||
                user.OtpExpiryTime == null ||
                user.OtpExpiryTime < DateTime.UtcNow)
            {
                return false;
            }

            if (user.OtpAttempts >= 3)
            {
                user.OtpCode = null;
                user.OtpExpiryTime = null;
                await _userManager.UpdateAsync(user);
                return false;
            }

            if (user.OtpCode != otpCode)
            {
                user.OtpAttempts++;
                await _userManager.UpdateAsync(user);
                return false;
            }

            user.OtpCode = null;
            user.OtpExpiryTime = null;
            user.OtpAttempts = 0;
            //user.EmailConfirmed = true;

            await _userManager.UpdateAsync(user);
            return true;
        }

        public async Task<OtpResponse?> ResendOtpAsync(string email)
        {
            return await SendOtpAsync(email);
        }

        private string GenerateOtpCode()
        {
            var otpLength = int.Parse(_configuration[ConfigurationKeys.OtpLength] ?? "6");
            var randomNumber = new byte[4];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            var code = BitConverter.ToUInt32(randomNumber, 0) % (int)Math.Pow(10, otpLength);
            return code.ToString($"D{otpLength}");
        }
    }
}
