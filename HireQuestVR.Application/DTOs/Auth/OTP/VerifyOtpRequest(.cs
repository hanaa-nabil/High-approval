using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.Auth.OTP
{
    public record VerifyOtpRequest(
        [Required]
        [EmailAddress]
        string Email,

        [Required]
        [StringLength(6, MinimumLength = 6)]
        string OtpCode
    );
}
