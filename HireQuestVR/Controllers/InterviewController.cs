using HireQuestVR.Application.DTOs.InterviewRequests;
using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HireQuestVR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _interviewService;

        public InterviewController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        [HttpPost("analyze-intro")]
        public async Task<ActionResult<string>> AnalyzeIntro([FromBody] AnalyzeIntroRequest request)
        {
            var result = await _interviewService.AnalyzeIntroAsync(request);
            return Ok(result);
        }

        [HttpPost("generate-question")]
        public async Task<ActionResult<string>> GenerateQuestion([FromBody] GenerateQuestionRequest request)
        {
            var result = await _interviewService.GenerateQuestionAsync(request);
            return Ok(result);
        }

        [HttpPost("evaluate-answer")]
        public async Task<ActionResult<string>> EvaluateAnswer([FromBody] EvaluateAnswerRequest request)
        {
            var result = await _interviewService.EvaluateAnswerAsync(request);
            return Ok(result);
        }

        [HttpPost("generate-summary")]
        public async Task<ActionResult<string>> GenerateSummary([FromBody] SummaryRequest request)
        {
            var result = await _interviewService.GenerateSummaryAsync(request);
            return Ok(result);
        }
    }
}
