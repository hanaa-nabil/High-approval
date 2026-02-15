using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class NotificationDto
    {
        public string NotificationId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public NotificationPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public Dictionary<string, object> Data { get; set; }
    }
}
