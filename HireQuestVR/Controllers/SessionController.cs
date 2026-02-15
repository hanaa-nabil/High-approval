using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService _sessionService;
        private readonly IHubContext<SessionHub, ISessionClient> _hubContext;
        private readonly ILogger<SessionController> _logger;

        public SessionController(
            ISessionService sessionService,
            IHubContext<SessionHub, ISessionClient> hubContext,
            ILogger<SessionController> logger)
        {
            _sessionService = sessionService;
            _hubContext = hubContext;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateSession([FromBody] CreateSessionRequest request)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var session = await _sessionService.CreateSessionAsync(userId, request.InterviewId);

                return Ok(new { success = true, session });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session");
                return StatusCode(500, new { success = false, message = "Failed to create session" });
            }
        }

        [HttpGet("{sessionId}")]
        public async Task<IActionResult> GetSession(string sessionId)
        {
            try
            {
                var session = await _sessionService.GetSessionAsync(sessionId);
                if (session == null)
                {
                    return NotFound(new { success = false, message = "Session not found" });
                }

                return Ok(new { success = true, session });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving session");
                return StatusCode(500, new { success = false, message = "Failed to retrieve session" });
            }
        }

        [HttpPut("{sessionId}/status")]
        public async Task<IActionResult> UpdateSessionStatus(
            string sessionId,
            [FromBody] UpdateSessionStatusRequest request)
        {
            try
            {
                var session = await _sessionService.UpdateSessionStateAsync(sessionId, request.Status);

                // Notify via SignalR
                await _hubContext.Clients.Group(sessionId).SessionStateChanged(request.Status);

                return Ok(new { success = true, session });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating session status");
                return StatusCode(500, new { success = false, message = "Failed to update session" });
            }
        }

        [HttpPost("{sessionId}/end")]
        public async Task<IActionResult> EndSession(string sessionId)
        {
            try
            {
                var success = await _sessionService.EndSessionAsync(sessionId);

                if (success)
                {
                    await _hubContext.Clients.Group(sessionId)
                        .SessionDisconnected("Session ended by user");
                }

                return Ok(new { success });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session");
                return StatusCode(500, new { success = false, message = "Failed to end session" });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveSessions()
        {
            try
            {
                var sessions = await _sessionService.GetActiveSessionsAsync();
                return Ok(new { success = true, sessions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active sessions");
                return StatusCode(500, new { success = false, message = "Failed to retrieve sessions" });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserSessions(string userId)
        {
            try
            {
                var sessions = await _sessionService.GetUserSessionsAsync(userId);
                return Ok(new { success = true, sessions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user sessions");
                return StatusCode(500, new { success = false, message = "Failed to retrieve sessions" });
            }
        }

        [HttpPost("{sessionId}/notify")]
        public async Task<IActionResult> SendNotification(
            string sessionId,
            [FromBody] NotificationDto notification)
        {
            try
            {
                await _hubContext.Clients.Group(sessionId).ReceiveNotification(notification);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification");
                return StatusCode(500, new { success = false, message = "Failed to send notification" });
            }
        }
    }

}
