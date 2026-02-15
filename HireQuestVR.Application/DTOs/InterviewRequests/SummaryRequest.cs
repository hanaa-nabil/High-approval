using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class SummaryRequest
    {
        [JsonPropertyName("session")]
        public InterviewSessionDto Session { get; set; } = default!;

        [JsonPropertyName("history")]
        public List<QaHistoryItemDto> History { get; set; } = default!;
    }
}
