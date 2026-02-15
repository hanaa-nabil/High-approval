using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface ISessionService
    {
        Task<VRSession> CreateSessionAsync(string userId, string interviewId);
        Task<VRSession> GetSessionAsync(string sessionId);
        Task<VRSession> UpdateSessionStateAsync(string sessionId, SessionStatus status);
        Task UpdateSessionProgressAsync(string sessionId, SessionProgressDto progress);
        Task<bool> EndSessionAsync(string sessionId);
        Task<List<VRSession>> GetActiveSessionsAsync();
        Task<List<VRSession>> GetUserSessionsAsync(string userId);
        Task UpdateLastActivityAsync(string sessionId);
    }

}
