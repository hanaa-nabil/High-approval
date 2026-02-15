using HireQuestVR.Application.DTOs.UserPreferences;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Enums;

namespace HireQuestVR.Infrastructure.Services
{
    public class UserPreferencesOptionsService : IUserPreferencesOptionsService
    {
        public UserPreferencesOptionsDto GetUserPreferencesOptions()
        {
            return new UserPreferencesOptionsDto
            {
                JobTitles = GetEnumValues<JobTitle>(),
                UserLevels = GetEnumValues<UserLevel>(),
                EnvironmentTypes = GetEnumValues<EnvironmentType>(),
                InterviewerPersonalities = GetEnumValues<InterviewerPersonality>(),
                InterviewerGenders = GetEnumValues<InterviewerGender>(),
                InterviewLanguages = GetEnumValues<InterviewLanguage>()
            };
        }
        private static IEnumerable<UserPreferencesOptionsItemDto> GetEnumValues<T>()
                where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e => new UserPreferencesOptionsItemDto
                {
                    Id = Convert.ToInt32(e),
                    Name = e.ToString()
                });
        }

    }
}
