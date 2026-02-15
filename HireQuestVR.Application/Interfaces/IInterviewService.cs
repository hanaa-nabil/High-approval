using HireQuestVR.Application.DTOs.InterviewRequests;
using HireQuestVR.Application.DTOs.InterviewResponses;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface IInterviewService
    {
        Task<string> AnalyzeIntroAsync(AnalyzeIntroRequest request);
        Task<string> GenerateQuestionAsync(GenerateQuestionRequest request);
        Task<string> EvaluateAnswerAsync(EvaluateAnswerRequest request);
        Task<string> GenerateSummaryAsync(SummaryRequest request);
    }
}
