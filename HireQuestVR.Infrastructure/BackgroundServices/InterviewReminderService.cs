using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.BackgroundServices
{
    public class InterviewReminderService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<InterviewReminderService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);
        private readonly TimeSpan _reminderWindow = TimeSpan.FromMinutes(15);

        public InterviewReminderService(
            IServiceProvider serviceProvider,
            ILogger<InterviewReminderService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Interview Reminder Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_checkInterval, stoppingToken);
                    //await SendUpcomingInterviewRemindersAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Interview Reminder Service");
                }
            }

            _logger.LogInformation("Interview Reminder Service stopped");
        }

        //private async Task SendUpcomingInterviewRemindersAsync()
        //{
        //    using var scope = _serviceProvider.CreateScope();
        //    var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<SessionHub, ISessionClient>>();

        //    // Query upcoming interviews from database
        //    var upcomingInterviews = await GetUpcomingInterviewsAsync();

        //    var now = DateTime.UtcNow;

        //    foreach (var interview in upcomingInterviews)
        //    {
        //        var timeUntilInterview = interview.ScheduledTime - now;

        //        if (timeUntilInterview > TimeSpan.Zero && timeUntilInterview <= _reminderWindow)
        //        {
        //            var notification = new NotificationDto
        //            {
        //                NotificationId = Guid.NewGuid().ToString(),
        //                Type = NotificationType.InterviewReminder,
        //                Title = "Upcoming Interview",
        //                Message = $"Your interview starts in {timeUntilInterview.TotalMinutes:F0} minutes",
        //                Priority = NotificationPriority.High,
        //                CreatedAt = DateTime.UtcNow,
        //                Data = new Dictionary<string, object>
        //                {
        //                    ["interviewId"] = interview.InterviewId,
        //                    ["scheduledTime"] = interview.ScheduledTime
        //                }
        //            };

        //            await hubContext.Clients.Group($"user_{interview.CandidateId}")
        //                .ReceiveNotification(notification);

        //            _logger.LogInformation("Sent reminder for interview {InterviewId}", interview.InterviewId);
        //        }
        //    }
       // }
    }
}
