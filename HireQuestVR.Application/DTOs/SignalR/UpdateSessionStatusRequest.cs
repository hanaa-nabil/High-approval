using HireQuestVR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class UpdateSessionStatusRequest
    {
        public SessionStatus Status { get; set; }
    }
}
