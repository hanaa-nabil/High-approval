    using HireQuestVR.Domain.Enums;
    namespace HireQuestVR.Application.DTOs.UserPreferences
    {
        public class UserPreferencesDto
        {
            public int? UserPreferencesId { get; set; }
            public string? UserId { get; set; }
            public JobTitle JobTitle { get; set; } 
            public UserLevel UserLevel { get; set; }
            public EnvironmentType EnvironmentType { get; set; } 
            public InterviewerPersonality InterviewerPersonality { get; set; }
            public InterviewerGender InterviewerGender { get; set; }
            public InterviewLanguage InterviewLanguage { get; set; } 
            public DateTime? LastUpdated { get; set; }
        }
    }
