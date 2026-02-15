namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class GenerateQuestionWithIdRequest
    {
        public string InterviewId { get; set; } = string.Empty;
        public GenerateQuestionRequest QuestionRequest { get; set; } = default!;
    }
}
