using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class UserPresenceDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ConnectionId { get; set; }
        public PresenceStatus Status { get; set; }
        public DateTime LastSeen { get; set; }
        public string CurrentSessionId { get; set; }
    }
}
