using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface ISessionManager
    {
        Task<VRSession> CreateSessionAsync(string userId);
        Task<VRSession> GetSessionAsync(string sessionId);
        Task UpdateSessionStateAsync(string sessionId, SessionStatus state);
        Task EndSessionAsync(string sessionId);
    }
}
