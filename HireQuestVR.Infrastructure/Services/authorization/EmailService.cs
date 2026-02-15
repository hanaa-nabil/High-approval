using HireQuestVR.Application.Common.Constants;
using HireQuestVR.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.authorization
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string otpCode, string userName)
        {
            var subject = "Your OTP Code - HireQuestVR";
            var body = GenerateOtpEmailBody(userName, otpCode);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetToken, string userName)
        {
            var subject = "Password Reset Request - HireQuestVR";
            var body = GeneratePasswordResetEmailBody(userName, resetToken);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendEmailChangeVerificationAsync(string toEmail, string verificationCode, string userName)
        {
            var subject = "Verify Your New Email - HireQuestVR";
            var body = GenerateEmailChangeVerificationBody(userName, verificationCode);
            return await SendEmailAsync(toEmail, subject, body);
        }

        private static string GenerateOtpEmailBody(string userName, string otpCode)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f4f4;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 40px 20px;
            text-align: center;
        }}
        .header h1 {{
            color: #ffffff;
            margin: 0;
            font-size: 28px;
            font-weight: 600;
        }}
        .content {{
            padding: 40px 30px;
        }}
        .greeting {{
            font-size: 18px;
            color: #333333;
            margin-bottom: 20px;
        }}
        .message {{
            font-size: 16px;
            color: #666666;
            line-height: 1.6;
            margin-bottom: 30px;
        }}
        .otp-container {{
            background: linear-gradient(135deg, #667eea15 0%, #764ba215 100%);
            border-left: 4px solid #667eea;
            border-radius: 8px;
            padding: 30px;
            text-align: center;
            margin: 30px 0;
        }}
        .otp-label {{
            font-size: 14px;
            color: #666666;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 10px;
        }}
        .otp-code {{
            font-size: 36px;
            font-weight: bold;
            color: #667eea;
            letter-spacing: 8px;
            font-family: 'Courier New', monospace;
            margin: 10px 0;
        }}
        .expiry-notice {{
            font-size: 13px;
            color: #999999;
            margin-top: 10px;
        }}
        .warning {{
            background-color: #fff3cd;
            border-left: 4px solid #ffc107;
            border-radius: 8px;
            padding: 15px;
            margin: 20px 0;
        }}
        .warning-text {{
            font-size: 14px;
            color: #856404;
            margin: 0;
        }}
        .footer {{
            background-color: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e9ecef;
        }}
        .footer-text {{
            font-size: 14px;
            color: #666666;
            margin: 5px 0;
        }}
        .brand {{
            font-weight: 600;
            color: #667eea;
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='header'>
            <h1>🎮 HireQuestVR</h1>
        </div>
        
        <div class='content'>
            <div class='greeting'>
                Hello <strong>{userName}</strong>,
            </div>
            
            <div class='message'>
                Thank you for registering with HireQuestVR! To complete your email verification, please use the One-Time Password (OTP) below:
            </div>
            
            <div class='otp-container'>
                <div class='otp-label'>Your Verification Code</div>
                <div class='otp-code'>{otpCode}</div>
                <div class='expiry-notice'>⏱️ This code expires in 10 minutes</div>
            </div>
            
            <div class='warning'>
                <p class='warning-text'>
                    <strong>⚠️ Security Notice:</strong> If you didn't request this verification code, please ignore this email. Never share this code with anyone.
                </p>
            </div>
        </div>
        
        <div class='footer'>
            <p class='footer-text'>Best regards,</p>
            <p class='footer-text'><span class='brand'>HireQuestVR Team</span></p>
            <p class='footer-text' style='margin-top: 20px; font-size: 12px; color: #999999;'>
                This is an automated message, please do not reply to this email.
            </p>
        </div>
    </div>
</body>
</html>";
        }

        private static string GeneratePasswordResetEmailBody(string userName, string resetToken)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f4f4;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 40px 20px;
            text-align: center;
        }}
        .header h1 {{
            color: #ffffff;
            margin: 0;
            font-size: 28px;
            font-weight: 600;
        }}
        .content {{
            padding: 40px 30px;
        }}
        .greeting {{
            font-size: 18px;
            color: #333333;
            margin-bottom: 20px;
        }}
        .message {{
            font-size: 16px;
            color: #666666;
            line-height: 1.6;
            margin-bottom: 30px;
        }}
        .token-container {{
            background: linear-gradient(135deg, #667eea15 0%, #764ba215 100%);
            border-left: 4px solid #667eea;
            border-radius: 8px;
            padding: 30px;
            margin: 30px 0;
        }}
        .token-label {{
            font-size: 14px;
            color: #666666;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 15px;
        }}
        .token-code {{
            font-size: 14px;
            font-weight: 500;
            color: #333333;
            background-color: #ffffff;
            padding: 15px;
            border-radius: 6px;
            word-break: break-all;
            font-family: 'Courier New', monospace;
            border: 1px solid #e0e0e0;
        }}
        .expiry-notice {{
            font-size: 13px;
            color: #999999;
            margin-top: 15px;
        }}
        .warning {{
            background-color: #fff3cd;
            border-left: 4px solid #ffc107;
            border-radius: 8px;
            padding: 15px;
            margin: 20px 0;
        }}
        .warning-text {{
            font-size: 14px;
            color: #856404;
            margin: 0;
        }}
        .footer {{
            background-color: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e9ecef;
        }}
        .footer-text {{
            font-size: 14px;
            color: #666666;
            margin: 5px 0;
        }}
        .brand {{
            font-weight: 600;
            color: #667eea;
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='header'>
            <h1>🎮 HireQuestVR</h1>
        </div>
        
        <div class='content'>
            <div class='greeting'>
                Hello <strong>{userName}</strong>,
            </div>
            
            <div class='message'>
                We received a request to reset your password. Use the reset token below to set a new password for your account:
            </div>
            
            <div class='token-container'>
                <div class='token-label'>Your Password Reset Token</div>
                <div class='token-code'>{resetToken}</div>
                <div class='expiry-notice'>⏱️ This token expires in 10 minutes</div>
            </div>
            
            <div class='warning'>
                <p class='warning-text'>
                    <strong>⚠️ Security Notice:</strong> If you didn't request a password reset, please ignore this email and ensure your account is secure. Never share this token with anyone.
                </p>
            </div>
        </div>
        
        <div class='footer'>
            <p class='footer-text'>Best regards,</p>
            <p class='footer-text'><span class='brand'>HireQuestVR Team</span></p>
            <p class='footer-text' style='margin-top: 20px; font-size: 12px; color: #999999;'>
                This is an automated message, please do not reply to this email.
            </p>
        </div>
    </div>
</body>
</html>";
        }

        private static string GenerateEmailChangeVerificationBody(string userName, string verificationCode)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f4f4;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 40px 20px;
            text-align: center;
        }}
        .header h1 {{
            color: #ffffff;
            margin: 0;
            font-size: 28px;
            font-weight: 600;
        }}
        .content {{
            padding: 40px 30px;
        }}
        .greeting {{
            font-size: 18px;
            color: #333333;
            margin-bottom: 20px;
        }}
        .message {{
            font-size: 16px;
            color: #666666;
            line-height: 1.6;
            margin-bottom: 30px;
        }}
        .code-container {{
            background: linear-gradient(135deg, #667eea15 0%, #764ba215 100%);
            border-left: 4px solid #667eea;
            border-radius: 8px;
            padding: 30px;
            text-align: center;
            margin: 30px 0;
        }}
        .code-label {{
            font-size: 14px;
            color: #666666;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 10px;
        }}
        .code {{
            font-size: 36px;
            font-weight: bold;
            color: #667eea;
            letter-spacing: 8px;
            font-family: 'Courier New', monospace;
            margin: 10px 0;
        }}
        .expiry-notice {{
            font-size: 13px;
            color: #999999;
            margin-top: 10px;
        }}
        .warning {{
            background-color: #fff3cd;
            border-left: 4px solid #ffc107;
            border-radius: 8px;
            padding: 15px;
            margin: 20px 0;
        }}
        .warning-text {{
            font-size: 14px;
            color: #856404;
            margin: 0;
        }}
        .footer {{
            background-color: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e9ecef;
        }}
        .footer-text {{
            font-size: 14px;
            color: #666666;
            margin: 5px 0;
        }}
        .brand {{
            font-weight: 600;
            color: #667eea;
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='header'>
            <h1>🎮 HireQuestVR</h1>
        </div>
        
        <div class='content'>
            <div class='greeting'>
                Hello <strong>{userName}</strong>,
            </div>
            
            <div class='message'>
                Your email address has been changed. To verify this new email and complete the process, please use the verification code below:
            </div>
            
            <div class='code-container'>
                <div class='code-label'>Verification Code</div>
                <div class='code'>{verificationCode}</div>
                <div class='expiry-notice'>⏱️ This code expires in 10 minutes</div>
            </div>
            
            <div class='warning'>
                <p class='warning-text'>
                    <strong>⚠️ Security Notice:</strong> Your email address has been changed. If you didn't request this change, please contact support immediately as your account security may be compromised.
                </p>
            </div>
        </div>
        
        <div class='footer'>
            <p class='footer-text'>Best regards,</p>
            <p class='footer-text'><span class='brand'>HireQuestVR Team</span></p>
            <p class='footer-text' style='margin-top: 20px; font-size: 12px; color: #999999;'>
                This is an automated message, please do not reply to this email.
            </p>
        </div>
    </div>
</body>
</html>";
        }
        private async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                // Configuration
                var smtpHost = _configuration[ConfigurationKeys.SmtpHost];
                var smtpPort = int.Parse(_configuration[ConfigurationKeys.SmtpPort]!);
                var smtpUsername = _configuration[ConfigurationKeys.SmtpUsername];
                var smtpPassword = _configuration[ConfigurationKeys.SmtpPassword];
                var fromEmail = _configuration[ConfigurationKeys.SmtpFromEmail];
                var fromName = _configuration[ConfigurationKeys.SmtpFromName];

                // SMTP Client
                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                // Mail Message
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail!, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                // Send
                await client.SendMailAsync(mailMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}