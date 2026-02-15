using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface IConnectionMappingService
    {
        void Add(string userId, string connectionId);
        void Remove(string userId, string connectionId);
        IEnumerable<string> GetConnections(string userId);
        string GetUserId(string connectionId);
        int GetConnectionCount(string userId);
        Dictionary<string, List<string>> GetAllConnections();
    }
}
