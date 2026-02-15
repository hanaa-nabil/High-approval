using HireQuestVR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class InterviewerReactionDto
    {
        public string InterviewId { get; set; }
        public InterviewerEmotion Reaction { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
