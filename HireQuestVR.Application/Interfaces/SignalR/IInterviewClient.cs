using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{

    public interface IInterviewClient
    {
        Task InterviewStarted(InterviewSessionDto session);
        Task InterviewEnded(string interviewId, string reason);
        Task QuestionPresented(QuestionDto question);
        Task AnswerSubmitted(AnswerSubmissionDto answer);
        Task InterviewStageChanged(InterviewStatus stage);
        Task InterviewerReactionReceived(InterviewerReactionDto reaction);
        Task TimeWarning(int secondsRemaining);
        Task FeedbackReceived(FeedbackDto feedback);
    }
}
