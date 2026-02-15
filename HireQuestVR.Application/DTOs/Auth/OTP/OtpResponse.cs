using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.Auth.OTP
{
    public record OtpResponse(
       string Message,
       DateTime ExpiryTime
   );
}
