using HireQuestVR.Application.DTOs.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces.SignalR
{
    public interface IFeedbackClient
    {
        Task FeedbackSubmitted(FeedbackDto feedback);
        Task FeedbackUpdated(FeedbackDto feedback);
        Task FeedbackReceived(FeedbackDto feedback);
    }
}
