using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.SignalR
{
    public class FeedbackDto
    {
        public string FeedbackId { get; set; }
        public string SessionId { get; set; }
        public string InterviewId { get; set; }
        public int OverallRating { get; set; }
        public Dictionary<string, int> CategoryRatings { get; set; }
        public string Comments { get; set; }
        public List<string> Strengths { get; set; }
        public List<string> AreasForImprovement { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
