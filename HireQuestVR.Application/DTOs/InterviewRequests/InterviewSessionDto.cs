using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class InterviewSessionDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("graduation_year")]
        public int GraduationYear { get; set; }

        [JsonPropertyName("years_of_experience")]
        public int YearsOfExperience { get; set; }

        [JsonPropertyName("track_name")]
        public string TrackName { get; set; } = string.Empty;

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; } = string.Empty;

        [JsonPropertyName("interviewer_personality")]
        public string InterviewerPersonality { get; set; } = string.Empty;

        [JsonPropertyName("question_mode")]
        public string QuestionMode { get; set; } = string.Empty;

        [JsonPropertyName("num_questions")]
        public int NumQuestions { get; set; }
    }
}
