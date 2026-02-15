using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Application.Interfaces.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Hubs
{
    [Authorize]
    public class FeedbackHub : Hub<IFeedbackClient>
    {
        private readonly ILogger<FeedbackHub> _logger;

        public FeedbackHub(ILogger<FeedbackHub> logger)
        {
            _logger = logger;
        }

        public async Task SubmitFeedback(FeedbackDto feedback)
        {
            try
            {
                feedback.CreatedAt = DateTime.UtcNow;

                // Notify the feedback recipient
                await Clients.Group($"session_{feedback.SessionId}").FeedbackReceived(feedback);
                await Clients.Caller.FeedbackSubmitted(feedback);

                _logger.LogInformation("Feedback submitted for session {SessionId}", feedback.SessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting feedback");
                throw;
            }
        }

        public async Task UpdateFeedback(FeedbackDto feedback)
        {
            try
            {
                await Clients.Group($"session_{feedback.SessionId}").FeedbackUpdated(feedback);
                _logger.LogInformation("Feedback {FeedbackId} updated", feedback.FeedbackId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating feedback");
                throw;
            }
        }
    }
}
