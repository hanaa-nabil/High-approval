using HireQuestVR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Models.SignalR
{
    public class VRSession
    {
        public string SessionId { get; set; }
        public string UserId { get; set; }
        public string InterviewId { get; set; }
        public SessionStatus Status { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime LastActivity { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }
}
