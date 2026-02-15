using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class SummaryResponse
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;

        [JsonPropertyName("total_score")]
        public int TotalScore { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}
