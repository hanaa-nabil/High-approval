using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Common.Constants
{
    public static class ConfigurationKeys
    {
        public const string JwtSecretKey = "JwtSettings:SecretKey";
        public const string JwtIssuer = "JwtSettings:Issuer";
        public const string JwtAudience = "JwtSettings:Audience";
        public const string JwtExpirationMinutes = "JwtSettings:ExpirationMinutes";
        public const string JwtRefreshTokenExpirationDays = "JwtSettings:RefreshTokenExpirationDays";

        public const string OtpExpirationMinutes = "OtpSettings:ExpirationMinutes";
        public const string OtpLength = "OtpSettings:Length";

        public const string SmtpHost = "EmailSettings:SmtpHost";
        public const string SmtpPort = "EmailSettings:SmtpPort";
        public const string SmtpUsername = "EmailSettings:Username";
        public const string SmtpPassword = "EmailSettings:Password";
        public const string SmtpFromEmail = "EmailSettings:FromEmail";
        public const string SmtpFromName = "EmailSettings:FromName";
    }
}
