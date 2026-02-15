using HireQuestVR.Domain.Entities;
using HireQuestVR.Domain.Models;

namespace HireQuestVR.Application.Interfaces
{
    public interface IInterviewRepository
    {
        Task<Interview> CreateInterviewAsync(Interview interview);
        Task<InterviewQuestion> AddQuestionAsync(InterviewQuestion question);
        Task<InterviewQuestion?> GetQuestionByIdAsync(int questionId);
        Task<InterviewQuestion> UpdateQuestionAsync(InterviewQuestion question);
        Task<Interview?> GetInterviewByIdWithQuestionsAsync(string interviewId);
        Task<Interview> UpdateInterviewAsync(Interview interview);
        Task<List<Interview>> GetUserInterviewsAsync(string userId);
    }
}
