using HireQuestVR.Application.DTOs.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface IPresenceService
    {
        Task SetUserOnlineAsync(string userId, string connectionId);
        Task SetUserOfflineAsync(string userId, string connectionId);
        Task UpdateUserPresenceAsync(string userId, PresenceStatus status);
        Task<UserPresenceDto> GetUserPresenceAsync(string userId);
        Task<List<UserPresenceDto>> GetOnlineUsersAsync();
    }
}
