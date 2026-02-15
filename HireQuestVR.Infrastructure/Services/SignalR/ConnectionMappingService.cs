using HireQuestVR.Application.Interfaces.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.SignalR
{
    public class ConnectionMappingService : IConnectionMappingService
    {
        private readonly ConcurrentDictionary<string, HashSet<string>> _userConnections = new();
        private readonly ConcurrentDictionary<string, string> _connectionUsers = new();
        private readonly object _lock = new();

        public void Add(string userId, string connectionId)
        {
            lock (_lock)
            {
                if (!_userConnections.TryGetValue(userId, out var connections))
                {
                    connections = new HashSet<string>();
                    _userConnections[userId] = connections;
                }
                connections.Add(connectionId);
                _connectionUsers[connectionId] = userId;
            }
        }

        public void Remove(string userId, string connectionId)
        {
            lock (_lock)
            {
                if (_userConnections.TryGetValue(userId, out var connections))
                {
                    connections.Remove(connectionId);
                    if (connections.Count == 0)
                    {
                        _userConnections.TryRemove(userId, out _);
                    }
                }
                _connectionUsers.TryRemove(connectionId, out _);
            }
        }

        public IEnumerable<string> GetConnections(string userId)
        {
            lock (_lock)
            {
                return _userConnections.TryGetValue(userId, out var connections)
                    ? connections.ToList()
                    : Enumerable.Empty<string>();
            }
        }

        public string GetUserId(string connectionId)
        {
            return _connectionUsers.TryGetValue(connectionId, out var userId) ? userId : null;
        }

        public int GetConnectionCount(string userId)
        {
            lock (_lock)
            {
                return _userConnections.TryGetValue(userId, out var connections)
                    ? connections.Count
                    : 0;
            }
        }

        public Dictionary<string, List<string>> GetAllConnections()
        {
            lock (_lock)
            {
                return _userConnections.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.ToList()
                );
            }
        }
    }
}
