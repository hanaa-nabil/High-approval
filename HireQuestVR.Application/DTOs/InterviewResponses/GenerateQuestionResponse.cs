using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class GenerateQuestionResponse
    {
        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
