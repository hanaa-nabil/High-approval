using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class InterviewDetailsResponse
    {
        [JsonPropertyName("interview_id")]
        public string InterviewId { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("track_name")]
        public string TrackName { get; set; } = string.Empty;

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; } = string.Empty;

        [JsonPropertyName("interviewer_personality")]
        public string InterviewerPersonality { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("completed_at")]
        public DateTime? CompletedAt { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("summary")]
        public string? Summary { get; set; }

        [JsonPropertyName("average_score")]
        public decimal AverageScore { get; set; }

        [JsonPropertyName("questions")]
        public List<QuestionDetails> Questions { get; set; } = new();
    }

    public class QuestionDetails
    {
        [JsonPropertyName("question_id")]
        public int QuestionId { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("user_answer")]
        public string? UserAnswer { get; set; }

        [JsonPropertyName("score")]
        public decimal? Score { get; set; }

        [JsonPropertyName("feedback")]
        public string? Feedback { get; set; }

        [JsonPropertyName("ai_feedback")]
        public string? AiFeedback { get; set; }

        [JsonPropertyName("asked_at")]
        public DateTime AskedAt { get; set; }

        [JsonPropertyName("answered_at")]
        public DateTime? AnsweredAt { get; set; }
    }

}
