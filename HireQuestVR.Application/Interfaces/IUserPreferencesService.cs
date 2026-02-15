using HireQuestVR.Application.DTOs.UserPreferences;

namespace HireQuestVR.Application.Interfaces
{
    public interface IUserPreferencesService
    {
        Task<UserPreferencesDto> GetUserPreferencesAsync(string userId); // from token
        Task<UserPreferencesDto> CreateUserPreferencesAsync(UserPreferencesDto dto);
        Task<UserPreferencesDto> UpdateUserPreferencesAsync(UserPreferencesDto dto);
    }
}
