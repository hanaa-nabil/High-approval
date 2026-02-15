using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Hubs
{
    [Authorize]
    public class InterviewHub : Hub<IInterviewClient>
    {
        private readonly IInterviewSessionService _interviewService;
        private readonly ILogger<InterviewHub> _logger;

        public InterviewHub(
            IInterviewSessionService interviewService,
            ILogger<InterviewHub> logger)
        {
            _interviewService = interviewService;
            _logger = logger;
        }

        public async Task StartInterview(string interviewId)
        {
            try
            {
                var userId = GetUserId();
                var session = await _interviewService.StartInterviewAsync(interviewId, userId);

                await Groups.AddToGroupAsync(Context.ConnectionId, $"interview_{interviewId}");

                await Clients.Caller.InterviewStarted(session);

                // Send first question
                var firstQuestion = await _interviewService.GetNextQuestionAsync(interviewId);
                if (firstQuestion != null)
                {
                    await Clients.Caller.QuestionPresented(firstQuestion);
                }

                _logger.LogInformation("Interview {InterviewId} started for user {UserId}",
                    interviewId, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting interview {InterviewId}", interviewId);
                throw;
            }
        }

        public async Task SubmitAnswer(string interviewId, AnswerSubmissionDto answer)
        {
            try
            {
                var success = await _interviewService.SubmitAnswerAsync(interviewId, answer);

                if (success)
                {
                    await Clients.Group($"interview_{interviewId}").AnswerSubmitted(answer);

                    // Get next question
                    var nextQuestion = await _interviewService.GetNextQuestionAsync(interviewId);
                    if (nextQuestion != null)
                    {
                        await Task.Delay(1000); // Small delay for UX
                        await Clients.Caller.QuestionPresented(nextQuestion);
                    }
                    else
                    {
                        // Interview completed
                        var feedback = await _interviewService.EndInterviewAsync(interviewId);
                        await Clients.Caller.InterviewEnded(interviewId, "Completed");
                        await Clients.Caller.FeedbackReceived(feedback);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting answer for interview {InterviewId}", interviewId);
                throw;
            }
        }

        public async Task UpdateStage(string interviewId, InterviewStatus stage)
        {
            try
            {
                await _interviewService.UpdateInterviewStageAsync(interviewId, stage);
                await Clients.Group($"interview_{interviewId}").InterviewStageChanged(stage);

                _logger.LogInformation("Interview {InterviewId} stage changed to {Stage}",
                    interviewId, stage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating interview stage");
                throw;
            }
        }

        public async Task SendInterviewerReaction(string interviewId, InterviewerReactionDto reaction)
        {
            try
            {
                await Clients.Group($"interview_{interviewId}").InterviewerReactionReceived(reaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending interviewer reaction");
            }
        }

        public async Task NotifyTimeWarning(string interviewId, int secondsRemaining)
        {
            try
            {
                await Clients.Group($"interview_{interviewId}").TimeWarning(secondsRemaining);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending time warning");
            }
        }

        public async Task EndInterview(string interviewId, string reason)
        {
            try
            {
                var feedback = await _interviewService.EndInterviewAsync(interviewId);
                await Clients.Group($"interview_{interviewId}").InterviewEnded(interviewId, reason);
                await Clients.Group($"interview_{interviewId}").FeedbackReceived(feedback);

                _logger.LogInformation("Interview {InterviewId} ended: {Reason}", interviewId, reason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending interview");
                throw;
            }
        }

        private string GetUserId()
        {
            return Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Context.User?.FindFirst("sub")?.Value;
        }
    }
}
