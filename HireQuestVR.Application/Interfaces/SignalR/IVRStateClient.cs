using HireQuestVR.Domain.Models.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface IVRStateClient
    {
        Task VRStateUpdated(VRStateUpdate state);
        Task VRCalibrationRequired();
        Task VRTrackingLost();
        Task VRTrackingRestored();
    }
}
