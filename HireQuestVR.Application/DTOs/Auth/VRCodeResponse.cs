using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.Auth
{
    public class VRCodeResponse
    {
        public string Code { get; set; }
        public string FormattedCode { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
