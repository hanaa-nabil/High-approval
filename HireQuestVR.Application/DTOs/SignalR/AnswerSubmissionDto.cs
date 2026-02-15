using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class AnswerSubmissionDto
    {
        public string QuestionId { get; set; }
        public string Answer { get; set; }
        public TimeSpan TimeSpent { get; set; }
        public DateTime SubmittedAt { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }
}
