using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.SignalR
{
    public class PresenceService : IPresenceService
    {
        private readonly ConcurrentDictionary<string, UserPresenceDto> _presenceCache = new();
        private readonly IHubContext<SessionHub, ISessionClient> _hubContext;
        private readonly ILogger<PresenceService> _logger;

        public PresenceService(
            IHubContext<SessionHub, ISessionClient> hubContext,
            ILogger<PresenceService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task SetUserOnlineAsync(string userId, string connectionId)
        {
            var presence = new UserPresenceDto
            {
                UserId = userId,
                ConnectionId = connectionId,
                Status = PresenceStatus.Online,
                LastSeen = DateTime.UtcNow
            };

            _presenceCache.AddOrUpdate(userId, presence, (key, old) => presence);

            await Task.CompletedTask;
            _logger.LogInformation("User {UserId} is now online", userId);
        }

        public async Task SetUserOfflineAsync(string userId, string connectionId)
        {
            if (_presenceCache.TryGetValue(userId, out var presence))
            {
                presence.Status = PresenceStatus.Offline;
                presence.LastSeen = DateTime.UtcNow;
            }

            await Task.CompletedTask;
            _logger.LogInformation("User {UserId} is now offline", userId);
        }

        public async Task UpdateUserPresenceAsync(string userId, PresenceStatus status)
        {
            if (_presenceCache.TryGetValue(userId, out var presence))
            {
                presence.Status = status;
                presence.LastSeen = DateTime.UtcNow;
            }

            await Task.CompletedTask;
        }

        public async Task<UserPresenceDto> GetUserPresenceAsync(string userId)
        {
            _presenceCache.TryGetValue(userId, out var presence);
            return await Task.FromResult(presence);
        }

        public async Task<List<UserPresenceDto>> GetOnlineUsersAsync()
        {
            var onlineUsers = _presenceCache.Values
                .Where(p => p.Status != PresenceStatus.Offline)
                .ToList();

            return await Task.FromResult(onlineUsers);
        }
    }
}
