using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.UserProfile
{
    public class UserStatisticsResponse
    {
        public int TotalSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int ActiveSessions { get; set; }
        public int TotalFeedbackReports { get; set; }
        public decimal? AverageScore { get; set; }
        public decimal? HighestScore { get; set; }
        public DateTime? LastSessionDate { get; set; }
        public int TotalSessionTime { get; set; } // in minutes
    }
}
