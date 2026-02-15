namespace HireQuestVR.Application.DTOs.InterviewRequests
{
    public class EvaluateAnswerWithIdRequest
    {
        public int QuestionId { get; set; }
        public EvaluateAnswerRequest EvaluationRequest { get; set; } = default!;
    }
}
