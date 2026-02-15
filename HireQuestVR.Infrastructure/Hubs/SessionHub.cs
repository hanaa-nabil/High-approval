using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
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
    public class SessionHub : Hub<ISessionClient>
    {
        private readonly ISessionService _sessionService;
        private readonly IConnectionMappingService _connectionMapping;
        private readonly IPresenceService _presenceService;
        private readonly ILogger<SessionHub> _logger;

        public SessionHub(
            ISessionService sessionService,
            IConnectionMappingService connectionMapping,
            IPresenceService presenceService,
            ILogger<SessionHub> logger)
        {
            _sessionService = sessionService;
            _connectionMapping = connectionMapping;
            _presenceService = presenceService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("Connection attempt without valid user ID");
                    Context.Abort();
                    return;
                }

                _connectionMapping.Add(userId, Context.ConnectionId);
                await _presenceService.SetUserOnlineAsync(userId, Context.ConnectionId);

                // Add to user-specific group
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

                _logger.LogInformation("User {UserId} connected with connection {ConnectionId}",
                    userId, Context.ConnectionId);

                await Clients.Caller.SessionConnected(Context.ConnectionId);
                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnConnectedAsync");
                throw;
            }
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            try
            {
                var userId = GetUserId();
                if (!string.IsNullOrEmpty(userId))
                {
                    _connectionMapping.Remove(userId, Context.ConnectionId);
                    await _presenceService.SetUserOfflineAsync(userId, Context.ConnectionId);

                    _logger.LogInformation("User {UserId} disconnected", userId);
                }

                await base.OnDisconnectedAsync(exception);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnDisconnectedAsync");
            }
        }

        public async Task JoinSession(string sessionId)
        {
            try
            {
                var userId = GetUserId();
                var session = await _sessionService.GetSessionAsync(sessionId);

                if (session == null)
                {
                    await Clients.Caller.ErrorOccurred("Session not found");
                    return;
                }

                await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);

                var presence = await _presenceService.GetUserPresenceAsync(userId);
                await Clients.Group(sessionId).UserJoinedSession(presence);

                _logger.LogInformation("User {UserId} joined session {SessionId}", userId, sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error joining session {SessionId}", sessionId);
                await Clients.Caller.ErrorOccurred($"Failed to join session: {ex.Message}");
            }
        }

        public async Task LeaveSession(string sessionId)
        {
            try
            {
                var userId = GetUserId();
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);
                await Clients.Group(sessionId).UserLeftSession(userId);

                _logger.LogInformation("User {UserId} left session {SessionId}", userId, sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error leaving session {SessionId}", sessionId);
            }
        }

        public async Task UpdateSessionProgress(string sessionId, SessionProgressDto progress)
        {
            try
            {
                await _sessionService.UpdateSessionProgressAsync(sessionId, progress);
                await Clients.Group(sessionId).SessionProgressUpdated(progress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating session progress");
                await Clients.Caller.ErrorOccurred("Failed to update progress");
            }
        }

        public async Task UpdateSessionState(string sessionId, SessionStatus status)
        {
            try
            {
                await _sessionService.UpdateSessionStateAsync(sessionId, status);
                await Clients.Group(sessionId).SessionStateChanged(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating session state");
                await Clients.Caller.ErrorOccurred("Failed to update state");
            }
        }

        public async Task SendNotificationToUser(string targetUserId, NotificationDto notification)
        {
            try
            {
                await Clients.Group($"user_{targetUserId}").ReceiveNotification(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to user {UserId}", targetUserId);
            }
        }

        public async Task SendNotificationToSession(string sessionId, NotificationDto notification)
        {
            try
            {
                await Clients.Group(sessionId).ReceiveNotification(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to session {SessionId}", sessionId);
            }
        }

        public async Task Ping()
        {
            try
            {
                var userId = GetUserId();
                if (!string.IsNullOrEmpty(userId))
                {
                    var sessionId = Context.Items["CurrentSessionId"] as string;
                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        await _sessionService.UpdateLastActivityAsync(sessionId);
                    }
                }
                await Clients.Caller.KeepAlive();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Ping");
            }
        }

        private string GetUserId()
        {
            return Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Context.User?.FindFirst("sub")?.Value;
        }
    }
}
