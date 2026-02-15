using HireQuestVR.Application.DTOs.InterviewRequests;

public class CompleteSummaryRequest
{
    public string InterviewId { get; set; } = string.Empty;
    public SummaryRequest SummaryRequest { get; set; } = default!;
}
