namespace HireQuestVR.Application.DTOs.UserPreferences
{
    public class UserPreferencesOptionsDto
    {
        public IEnumerable<UserPreferencesOptionsItemDto> JobTitles { get; set; } = [];
        public IEnumerable<UserPreferencesOptionsItemDto> UserLevels { get; set; } = [];
        public IEnumerable<UserPreferencesOptionsItemDto> EnvironmentTypes { get; set; } = [];
        public IEnumerable<UserPreferencesOptionsItemDto> InterviewerPersonalities { get; set; } = [];
        public IEnumerable<UserPreferencesOptionsItemDto> InterviewerGenders { get; set; } = [];
        public IEnumerable<UserPreferencesOptionsItemDto> InterviewLanguages { get; set; } = [];

    }
}
