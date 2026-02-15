using HireQuestVR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Models.SignalR
{
    public class InterviewSessionDto
    {
        public string InterviewId { get; set; }
        public string CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string JobTitle { get; set; }
        public InterviewStatus CurrentStage { get; set; }
        public List<QuestionDto> Questions { get; set; }
        public DateTime ScheduledTime { get; set; }
        public int Duration { get; set; }
    }
}
