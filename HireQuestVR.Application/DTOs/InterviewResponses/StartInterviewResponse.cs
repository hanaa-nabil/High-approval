using System.Text.Json.Serialization;

namespace HireQuestVR.Application.DTOs.InterviewResponses
{
    public class StartInterviewResponse
    {
       

        [JsonPropertyName("response")]
        public string? Response { get; set; }

    
    }

}
