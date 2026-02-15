using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
using HireQuestVR.Infrastructure.DBContext;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.SignalR
{
    public class SessionService : ISessionService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHubContext<SessionHub, ISessionClient> _hubContext;
        private readonly ILogger<SessionService> _logger;

        public SessionService(
            ApplicationDbContext dbContext,
            IHubContext<SessionHub, ISessionClient> hubContext,
            ILogger<SessionService> logger)
        {
            _dbContext = dbContext;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<VRSession> CreateSessionAsync(string userId, string interviewId)
        {
            var session = new VRSession
            {
                SessionId = Guid.NewGuid().ToString(),
                UserId = userId,
                InterviewId = interviewId,
                Status = SessionStatus.Initializing,
                StartTime = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>()
            };

            await _dbContext.Sessions.AddAsync(session);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Session {SessionId} created for user {UserId}",
                session.SessionId, userId);

            return session;
        }

        public async Task<VRSession> GetSessionAsync(string sessionId)
        {
            return await _dbContext.Sessions.FindAsync(sessionId);
        }

        public async Task<VRSession> UpdateSessionStateAsync(string sessionId, SessionStatus status)
        {
            var session = await GetSessionAsync(sessionId);
            if (session == null)
            {
                throw new InvalidOperationException($"Session {sessionId} not found");
            }

            session.Status = status;
            session.LastActivity = DateTime.UtcNow;

            if (status == SessionStatus.Completed || status == SessionStatus.Error)
            {
                session.EndTime = DateTime.UtcNow;
            }

            _dbContext.Sessions.Update(session);
            await _dbContext.SaveChangesAsync();

            // Notify clients
            await _hubContext.Clients.Group(sessionId).SessionStateChanged(status);

            _logger.LogInformation("Session {SessionId} state updated to {Status}",
                sessionId, status);

            return session;
        }

        public async Task UpdateSessionProgressAsync(string sessionId, SessionProgressDto progress)
        {
            var session = await GetSessionAsync(sessionId);
            if (session == null)
            {
                throw new InvalidOperationException($"Session {sessionId} not found");
            }

            session.LastActivity = DateTime.UtcNow;

            _dbContext.Sessions.Update(session);
            await _dbContext.SaveChangesAsync();

            // Notify clients through hub
            await _hubContext.Clients.Group(sessionId).SessionProgressUpdated(progress);

            _logger.LogInformation("Session {SessionId} progress updated: {Percentage}%",
                sessionId, progress.CompletionPercentage);
        }

        public async Task<bool> EndSessionAsync(string sessionId)
        {
            try
            {
                await UpdateSessionStateAsync(sessionId, SessionStatus.Completed);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session {SessionId}", sessionId);
                return false;
            }
        }

        public async Task<List<VRSession>> GetActiveSessionsAsync()
        {
            return await _dbContext.Sessions
                .Where(s => s.Status == SessionStatus.Active)
                .ToListAsync();
        }

        public async Task<List<VRSession>> GetUserSessionsAsync(string userId)
        {
            return await _dbContext.Sessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();
        }

        public async Task UpdateLastActivityAsync(string sessionId)
        {
            var session = await GetSessionAsync(sessionId);
            if (session != null)
            {
                session.LastActivity = DateTime.UtcNow;
                _dbContext.Sessions.Update(session);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}