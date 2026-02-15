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
    public interface IInterviewSessionService
    {
        Task<InterviewSessionDto> StartInterviewAsync(string interviewId, string userId);
        Task<QuestionDto> GetNextQuestionAsync(string interviewId);
        Task<bool> SubmitAnswerAsync(string interviewId, AnswerSubmissionDto answer);
        Task UpdateInterviewStageAsync(string interviewId, InterviewStatus stage);
        Task<FeedbackDto> EndInterviewAsync(string interviewId);
        Task<InterviewSessionDto> GetInterviewSessionAsync(string interviewId);
    }
}
