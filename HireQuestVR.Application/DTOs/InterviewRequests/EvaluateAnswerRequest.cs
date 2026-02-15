using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class EvaluateAnswerRequest
    {
        [JsonPropertyName("session_data")]
        public InterviewSessionDto SessionData { get; set; } = default!;

        [JsonPropertyName("current_question")]
        public string CurrentQuestion { get; set; } = string.Empty;

        [JsonPropertyName("user_answer")]
        public string UserAnswer { get; set; } = string.Empty;

    }

}
