using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class StartInterviewRequest
    {
        [JsonPropertyName("session_data")]
        public InterviewSessionDto SessionData { get; set; } = default!;
    }
}
