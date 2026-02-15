using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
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
    public class SessionTimeoutService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SessionTimeoutService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);
        private readonly TimeSpan _sessionTimeout = TimeSpan.FromMinutes(30);

        public SessionTimeoutService(
            IServiceProvider serviceProvider,
            ILogger<SessionTimeoutService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Session Timeout Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_checkInterval, stoppingToken);
                    await CheckAndTimeoutSessionsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Session Timeout Service");
                }
            }

            _logger.LogInformation("Session Timeout Service stopped");
        }

        private async Task CheckAndTimeoutSessionsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var sessionService = scope.ServiceProvider.GetRequiredService<ISessionService>();
            var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<SessionHub, ISessionClient>>();

            var activeSessions = await sessionService.GetActiveSessionsAsync();
            var now = DateTime.UtcNow;

            foreach (var session in activeSessions)
            {
                var inactiveTime = now - session.LastActivity;

                if (inactiveTime > _sessionTimeout)
                {
                    _logger.LogWarning("Session {SessionId} timed out after {Minutes} minutes of inactivity",
                        session.SessionId, inactiveTime.TotalMinutes);

                    await sessionService.UpdateSessionStateAsync(session.SessionId, SessionStatus.Disconnected);

                    await hubContext.Clients.Group(session.SessionId)
                        .SessionDisconnected("Session timed out due to inactivity");
                }
            }
        }
    }
}
