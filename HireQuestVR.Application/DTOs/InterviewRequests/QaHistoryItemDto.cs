using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
        public class QaHistoryItemDto
        {
        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

            [JsonPropertyName("score")]
            public int Score { get; set; }
        }
    }
