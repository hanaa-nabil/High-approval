using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Models.SignalR
{
    public class SessionProgress
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        public int CurrentQuestionIndex { get; set; }
        public int TotalQuestions { get; set; }
        public double CompletionPercentage { get; set; }
        public TimeSpan ElapsedTime { get; set; }
        public string CurrentStage { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
