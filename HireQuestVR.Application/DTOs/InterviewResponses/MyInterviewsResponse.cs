using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class MyInterviewsResponse
    {
        [JsonPropertyName("interview_id")]
        public string InterviewId { get; set; } = string.Empty;

        [JsonPropertyName("track_name")]
        public string TrackName { get; set; } = string.Empty;

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("completed_at")]
        public DateTime? CompletedAt { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("average_score")]
        public decimal AverageScore { get; set; }

        [JsonPropertyName("total_questions")]
        public int TotalQuestions { get; set; }

        [JsonPropertyName("answered_questions")]
        public int AnsweredQuestions { get; set; }
    }

}
