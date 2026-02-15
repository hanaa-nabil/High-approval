using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class GenerateQuestionRequest
    {
        [JsonPropertyName("session")]
        public InterviewSessionDto SessionData { get; set; } = default!;

        [JsonPropertyName("asked_questions")]
        public List<string> AskedQuestions { get; set; } = new();

        [JsonPropertyName("previous_scores")]
        public List<int> PreviousScores { get; set; } = new();

    }

}
