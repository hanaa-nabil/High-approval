using HireQuestVR.Application.DTOs.InterviewRequests;
using HireQuestVR.Application.Interfaces;
using System.Net.Http.Json;

namespace HireQuestVR.Infrastructure.Services
{
    public class InterviewService : IInterviewService
    {
        private readonly HttpClient _httpClient;

        public InterviewService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private async Task<string> PostAsync<TRequest>(
            string endpoint,
            TRequest dto)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, dto);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException(
                    $"AI API Error ({response.StatusCode}): {content}");
            }

            return content;
        }

        public Task<string> AnalyzeIntroAsync(AnalyzeIntroRequest request)
            => PostAsync("analyze_intro", request);

        public Task<string> GenerateQuestionAsync(GenerateQuestionRequest request)
            => PostAsync("generate_question", request);

        public Task<string> EvaluateAnswerAsync(EvaluateAnswerRequest request)
            => PostAsync("evaluate_answer", request);

        public Task<string> GenerateSummaryAsync(SummaryRequest request)
            => PostAsync("generate_summary", request);
    }
}