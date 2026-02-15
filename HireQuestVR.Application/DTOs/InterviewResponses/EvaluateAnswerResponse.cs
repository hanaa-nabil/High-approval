using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class EvaluateAnswerResponse
    {
        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("emotion")]
        public string Emotion { get; set; } = string.Empty;

        [JsonPropertyName("feedback")]
        public string Feedback { get; set; } = string.Empty;
    }

}
