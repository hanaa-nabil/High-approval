using HireQuestVR.Application.DTOs.UserProfile;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Enums;
using HireQuestVR.Domain.Models;
using HireQuestVR.Infrastructure.DBContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HireQuestVR.Infrastructure.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserPreferencesService _userPreferencesService;
        private readonly ApplicationDbContext _db;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<UserProfileService> _logger;

        public UserProfileService(
            UserManager<User> userManager,
            IUserPreferencesService userPreferencesService,
            ApplicationDbContext db,
            IHostEnvironment environment,
            ILogger<UserProfileService> logger)
        {
            _userManager = userManager;
            _userPreferencesService = userPreferencesService;
            _db = db;
            _environment = environment;
            _logger = logger;
        }

        #region Public Methods

        public async Task<UserProfileResponse?> GetUserProfileAsync(
            string userId,
            bool includePreferences = false,
            bool includeStatistics = false)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found: {UserId}", userId);
                    return null;
                }

                var roles = await _userManager.GetRolesAsync(user);

                // Get profile picture or default avatar
                var profilePictureUrl = string.IsNullOrEmpty(user.ProfilePictureURL)
                    ? GetDefaultAvatar(user.FirstName, user.LastName)
                    : user.ProfilePictureURL;

                var profile = new UserProfileResponse
                {
                    UserId = user.Id,
                    Email = user.Email!,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = $"{user.FirstName} {user.LastName}",
                    PhoneNumber = user.PhoneNumber,
                    Country = user.Country,
                    EmailConfirmed = user.EmailConfirmed,
                    PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                    Roles = roles.ToList(),
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    ProfilePictureUrl = profilePictureUrl,
                    IsActive = user.IsActive
                };

                if (includePreferences)
                {
                    profile.Preferences = await _userPreferencesService
                        .GetUserPreferencesAsync(userId);
                }

                //if (includeStatistics)
                //{
                //    profile.Statistics = await GetUserStatisticsAsync(userId);
                //}

                return profile;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile for {UserId}", userId);
                throw;
            }
        }
        public async Task<bool> UpdateUserProfileAsync(string userId, UpdateProfileRequest request)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for update: {UserId}", userId);
                    return false;
                }

                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.PhoneNumber = request.PhoneNumber;
                user.Country = request.Country;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to update user profile: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    return false;
                }

                _logger.LogInformation("User profile updated successfully for {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile for {UserId}", userId);
                throw;
            }
        }

        public async Task<string?> UploadAvatarAsync(string userId, IFormFile file)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for avatar upload: {UserId}", userId);
                    return null;
                }

                // Validate file
                if (!IsValidImageFile(file, out string? errorMessage))
                {
                    _logger.LogWarning("Invalid file upload: {Error}", errorMessage);
                    return null;
                }

                // Delete old avatar if exists and it's not a default avatar
                if (!string.IsNullOrEmpty(user.ProfilePictureURL) && !IsDefaultAvatar(user.ProfilePictureURL))
                {
                    await DeleteAvatarFileAsync(user.ProfilePictureURL);
                }

                // Save new avatar
                var avatarUrl = await SaveAvatarFileAsync(userId, file);

                // Update user profile
                user.ProfilePictureURL = avatarUrl;
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("Avatar uploaded successfully for {UserId}", userId);
                return avatarUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading avatar for {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> DeleteAvatarAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for avatar deletion: {UserId}", userId);
                    return false;
                }

                // Don't delete if it's already using default avatar or null
                if (string.IsNullOrEmpty(user.ProfilePictureURL) || IsDefaultAvatar(user.ProfilePictureURL))
                {
                    _logger.LogInformation("User {UserId} already using default avatar", userId);
                    return false;
                }

                await DeleteAvatarFileAsync(user.ProfilePictureURL);

                // Set to null so GetUserProfileAsync will return default avatar
                user.ProfilePictureURL = null;
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("Avatar deleted successfully for {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting avatar for {UserId}", userId);
                throw;
            }
        }

        //public async Task<UserStatisticsResponse?> GetUserStatisticsAsync(string userId)
        //{
        //    try
        //    {
        //        // Get sessions statistics
        //        var sessions = await _db.Interviews
        //            .Where(s => s.UserId == userId)
        //            .ToListAsync();

        //        // Get feedback reports statistics
        //        var feedbackReports = await _db.FeedbackReports
        //            .Where(f => f.UserId == userId)
        //            .ToListAsync();

        //        var completedSessions = sessions
        //            .Where(s => s.SessionStatus == SessionStatus.Completed)
        //            .ToList();

        //        var activeSessions = sessions
        //            .Where(s => s.SessionStatus == SessionStatus.Active)
        //            .ToList();

        //        var statistics = new UserStatisticsResponse
        //        {
        //            TotalSessions = sessions.Count,
        //            CompletedSessions = completedSessions.Count,
        //            ActiveSessions = activeSessions.Count,
        //            TotalFeedbackReports = feedbackReports.Count,
        //            LastSessionDate = sessions
        //                .OrderByDescending(s => s.CreatedAt)
        //                .FirstOrDefault()?.CreatedAt
        //        };

        //        // Calculate average score from feedback reports if available
        //        var reportsWithScores = feedbackReports
        //           .Where(f => f.OverallScore.HasValue)
        //           .ToList();


        //        if (reportsWithScores.Any())
        //        {
        //            statistics.AverageScore = (decimal)reportsWithScores.Average(f => f.OverallScore!.Value);
        //            statistics.HighestScore = (decimal)reportsWithScores.Max(f => f.OverallScore!.Value);
        //        }

        //        // Calculate total session time from completed sessions
        //        if (completedSessions.Any())
        //        {
        //            statistics.TotalSessionTime = completedSessions
        //                .Where(s => s.EndedAt.HasValue)
        //                .Sum(s => (int)(s.EndedAt!.Value - s.CreatedAt).TotalMinutes);
        //        }

        //        return statistics;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error getting user statistics for {UserId}", userId);
        //        throw;
        //    }
        //}

        #endregion

        #region Helper Methods

        private async Task<string> SaveAvatarFileAsync(string userId, IFormFile file)
        {
            // Use ContentRootPath instead of WebRootPath
            var uploadsPath = Path.Combine(_environment.ContentRootPath, "uploads", "avatars");
            Directory.CreateDirectory(uploadsPath);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{userId}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/avatars/{fileName}";
        }

        // Update DeleteAvatarFileAsync:
        private Task DeleteAvatarFileAsync(string avatarUrl)
        {
            try
            {
                if (IsDefaultAvatar(avatarUrl))
                    return Task.CompletedTask;

                var fileName = Path.GetFileName(avatarUrl);
                var filePath = Path.Combine(_environment.ContentRootPath, "uploads", "avatars", fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("Avatar file deleted: {FilePath}", filePath);
                }
                else
                {
                    _logger.LogWarning("Avatar file not found for deletion: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting avatar file: {AvatarUrl}", avatarUrl);
            }

            return Task.CompletedTask;
        }

        // Update GetAvatarDirectoryPath:
        private string GetAvatarDirectoryPath()
        {
            return Path.Combine(_environment.ContentRootPath, "uploads", "avatars");
        }
        private string GetDefaultAvatar(string firstName, string lastName)
        {
            return $"https://ui-avatars.com/api/?name={firstName}+{lastName}&background=random&size=200&bold=true";
        }

        private bool IsDefaultAvatar(string url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return url.Contains("ui-avatars.com") ||
                   url.Contains("dicebear.com") ||
                   url.Contains("gravatar.com") ||
                   url.Equals("/images/default-avatar.png");
        }

        private bool IsValidImageFile(IFormFile file, out string? errorMessage)
        {
            errorMessage = null;

            if (file == null || file.Length == 0)
            {
                errorMessage = "No file provided";
                return false;
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                errorMessage = $"Invalid file extension: {extension}. Allowed: {string.Join(", ", allowedExtensions)}";
                return false;
            }

            // Check file size (5MB limit)
            const int maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
            {
                errorMessage = $"File size exceeds limit. Max size: {maxFileSize / 1024 / 1024}MB";
                return false;
            }

            // Optional: Check MIME type
            var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                errorMessage = $"Invalid file type: {file.ContentType}";
                return false;
            }

            return true;
        }

       
        private string GetGravatarHash(string email)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var inputBytes = System.Text.Encoding.ASCII.GetBytes(email.Trim().ToLowerInvariant());
                var hashBytes = md5.ComputeHash(inputBytes);

                var sb = new System.Text.StringBuilder();
                foreach (var b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private void EnsureAvatarDirectoryExists()
        {
            var path = GetAvatarDirectoryPath();
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                _logger.LogInformation("Avatar directory created: {Path}", path);
            }
        }

        #endregion
    }
}