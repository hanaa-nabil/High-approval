using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Models.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Hubs
{
    [Authorize]
    public class VRStateHub : Hub<IVRStateClient>
    {
        private readonly ILogger<VRStateHub> _logger;
        private static readonly ConcurrentDictionary<string, VRStateUpdate> _latestStates = new();

        public VRStateHub(ILogger<VRStateHub> logger)
        {
            _logger = logger;
        }

        public async Task UpdateVRState(VRStateUpdate state)
        {
            try
            {
                state.Timestamp = DateTime.UtcNow;
                _latestStates.AddOrUpdate(Context.ConnectionId, state, (key, old) => state);

                // Broadcast to session group
                if (!string.IsNullOrEmpty(state.SessionId))
                {
                    await Clients.OthersInGroup(state.SessionId).VRStateUpdated(state);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating VR state");
            }
        }

        public async Task NotifyTrackingLost()
        {
            await Clients.Caller.VRTrackingLost();
        }

        public async Task NotifyTrackingRestored()
        {
            await Clients.Caller.VRTrackingRestored();
        }

        public async Task RequestCalibration()
        {
            await Clients.Caller.VRCalibrationRequired();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            _latestStates.TryRemove(Context.ConnectionId, out _);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
