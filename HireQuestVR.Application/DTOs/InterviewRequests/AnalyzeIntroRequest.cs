using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class AnalyzeIntroRequest
    {

        [JsonPropertyName("session_data")]
        public InterviewSessionDto SessionData { get; set; } = default!;

        [JsonPropertyName("user_input")]
        public string UserInput { get; set; } = string.Empty;

    }
}
