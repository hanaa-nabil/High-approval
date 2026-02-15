using HireQuestVR.Application.Interfaces.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.BackgroundServices
{
    public class PresenceCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PresenceCleanupService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(5);
        private readonly TimeSpan _presenceTimeout = TimeSpan.FromMinutes(10);

        public PresenceCleanupService(
            IServiceProvider serviceProvider,
            ILogger<PresenceCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Presence Cleanup Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_checkInterval, stoppingToken);
                    await CleanupStalePresenceAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Presence Cleanup Service");
                }
            }

            _logger.LogInformation("Presence Cleanup Service stopped");
        }

        private async Task CleanupStalePresenceAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var presenceService = scope.ServiceProvider.GetRequiredService<IPresenceService>();

            var onlineUsers = await presenceService.GetOnlineUsersAsync();
            var now = DateTime.UtcNow;

            foreach (var user in onlineUsers)
            {
                var inactiveTime = now - user.LastSeen;

                if (inactiveTime > _presenceTimeout)
                {
                    _logger.LogInformation("Cleaning up stale presence for user {UserId}", user.UserId);
                    await presenceService.SetUserOfflineAsync(user.UserId, user.ConnectionId);
                }
            }
        }
    }
}
