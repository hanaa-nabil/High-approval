using HireQuestVR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Models.SignalR
{
    public class QuestionDto
    {
        public string QuestionId { get; set; }
        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public QuestionMode Difficulty { get; set; }
        public int TimeLimit { get; set; }
        public List<string> Options { get; set; }
    }
}
