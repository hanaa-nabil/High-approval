using HireQuestVR.Application.DTOs.UserProfile;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{
    public interface IUserProfileService
    { 
        Task<UserProfileResponse?> GetUserProfileAsync(
            string userId,
            bool includePreferences = false,
            bool includeStatistics = false);

        Task<bool> UpdateUserProfileAsync(string userId, UpdateProfileRequest request);

        Task<string?> UploadAvatarAsync(string userId, IFormFile file);

        Task<bool> DeleteAvatarAsync(string userId);

        //Task<UserStatisticsResponse?> GetUserStatisticsAsync(string userId);
    }
}
