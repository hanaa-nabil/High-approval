using HireQuestVR.Application.DTOs.SignalR;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface ISessionClient
    {
        Task SessionConnected(string connectionId);
        Task SessionDisconnected(string reason);
        Task SessionStateChanged(SessionStatus status);
        Task SessionProgressUpdated(SessionProgressDto progress);
        Task UserJoinedSession(UserPresenceDto user);
        Task UserLeftSession(string userId);
        Task ReceiveNotification(NotificationDto notification);
        Task ErrorOccurred(string errorMessage);
        Task KeepAlive();
    }
}
