using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.Auth.change_password
{
    public record VerifyEmailChangeRequest(
        [Required]
        [EmailAddress]
        string NewEmail,

        [Required]
        string VerificationCode
    );
}
