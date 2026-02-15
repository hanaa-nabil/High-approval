using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Domain.Enums
{
    public enum SessionStatus
    {
        Initializing,
        Active,
        Paused,
        Completed,
        Disconnected,
        Error
    }
}
