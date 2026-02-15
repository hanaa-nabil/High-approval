using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Models.SignalR
{
    public class VRStateUpdate
    {
        public string SessionId { get; set; }
        public Vector3Dto HeadPosition { get; set; }
        public Vector3Dto HeadRotation { get; set; }
        public Vector3Dto LeftHandPosition { get; set; }
        public Vector3Dto RightHandPosition { get; set; }
        public Dictionary<string, bool> ButtonStates { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
