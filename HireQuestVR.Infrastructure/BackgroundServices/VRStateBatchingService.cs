using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Domain.Models.SignalR;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.BackgroundServices
{
    public class VRStateBatchingService : BackgroundService
    {
        private readonly IHubContext<VRStateHub, IVRStateClient> _hubContext;
        private readonly ILogger<VRStateBatchingService> _logger;
        private readonly ConcurrentDictionary<string, List<VRStateUpdate>> _batchQueue = new();
        private readonly int _batchIntervalMs = 50; // 20 FPS
        private readonly int _maxBatchSize = 10;

        public VRStateBatchingService(
            IHubContext<VRStateHub, IVRStateClient> hubContext,
            ILogger<VRStateBatchingService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public void AddUpdate(string sessionId, VRStateUpdate update)
        {
            _batchQueue.AddOrUpdate(
                sessionId,
                new List<VRStateUpdate> { update },
                (key, existing) =>
                {
                    if (existing.Count >= _maxBatchSize)
                    {
                        existing.RemoveAt(0);
                    }
                    existing.Add(update);
                    return existing;
                });
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("VR State Batching Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_batchIntervalMs, stoppingToken);
                    await ProcessBatchesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in VR State Batching Service");
                }
            }

            _logger.LogInformation("VR State Batching Service stopped");
        }

        private async Task ProcessBatchesAsync()
        {
            foreach (var kvp in _batchQueue)
            {
                var sessionId = kvp.Key;
                var updates = kvp.Value.ToList();

                if (updates.Any())
                {
                    // Send latest state to session group
                    var latestUpdate = updates.Last();
                    await _hubContext.Clients.Group(sessionId).VRStateUpdated(latestUpdate);

                    // Clear processed updates
                    _batchQueue.TryUpdate(sessionId, new List<VRStateUpdate>(), updates);
                }
            }
        }
    }
}
