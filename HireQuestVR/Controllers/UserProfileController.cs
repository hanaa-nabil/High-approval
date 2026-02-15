using HireQuestVR.Application.Common;
using HireQuestVR.Application.DTOs.UserProfile;
using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;
        private readonly ILogger<UserProfileController> _logger;

        public UserProfileController(
            IUserProfileService userProfileService,
            ILogger<UserProfileController> logger)
        {
            _userProfileService = userProfileService;
            _logger = logger;
        }

        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetMyProfile(
            [FromQuery] bool includePreferences = false,
            [FromQuery] bool includeStatistics = false)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<UserProfileResponse>.ErrorResponse(
                        "User not authenticated"));

                var profile = await _userProfileService.GetUserProfileAsync(
                    userId,
                    includePreferences,
                    includeStatistics);

                if (profile == null)
                    return NotFound(ApiResponse<UserProfileResponse>.ErrorResponse(
                        "User profile not found"));

                return Ok(ApiResponse<UserProfileResponse>.SuccessResponse(
                    profile,
                    "User profile retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user profile");
                return StatusCode(500, ApiResponse<UserProfileResponse>.ErrorResponse(
                    "Failed to retrieve user profile"));
            }
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetUserProfile(
            string userId,
            [FromQuery] bool includePreferences = false,
            [FromQuery] bool includeStatistics = false)
        {
            try
            {
                var profile = await _userProfileService.GetUserProfileAsync(
                    userId,
                    includePreferences,
                    includeStatistics);

                if (profile == null)
                    return NotFound(ApiResponse<UserProfileResponse>.ErrorResponse(
                        "User profile not found"));

                return Ok(ApiResponse<UserProfileResponse>.SuccessResponse(
                    profile,
                    "User profile retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user profile for {UserId}", userId);
                return StatusCode(500, ApiResponse<UserProfileResponse>.ErrorResponse(
                    "Failed to retrieve user profile"));
            }
        }

        [HttpPut("me")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateMyProfile(
            [FromBody] UpdateProfileRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<bool>.ErrorResponse(
                        "User not authenticated"));

                var result = await _userProfileService.UpdateUserProfileAsync(userId, request);

                if (!result)
                    return BadRequest(ApiResponse<bool>.ErrorResponse(
                        "Failed to update profile"));

                return Ok(ApiResponse<bool>.SuccessResponse(
                    true,
                    "Profile updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    "Failed to update user profile"));
            }
        }

        [HttpPost("me/avatar")]
        public async Task<ActionResult<ApiResponse<UploadAvatarResponse>>> UploadAvatar(IFormFile file)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<UploadAvatarResponse>.ErrorResponse(
                        "User not authenticated"));

                if (file == null || file.Length == 0)
                    return BadRequest(ApiResponse<UploadAvatarResponse>.ErrorResponse(
                        "No file provided"));

                var avatarUrl = await _userProfileService.UploadAvatarAsync(userId, file);

                if (string.IsNullOrEmpty(avatarUrl))
                    return BadRequest(ApiResponse<UploadAvatarResponse>.ErrorResponse(
                        "Failed to upload avatar. Please check file type and size."));

                var response = new UploadAvatarResponse
                {
                    ProfilePictureUrl = avatarUrl,
                    Message = "Avatar uploaded successfully"
                };

                return Ok(ApiResponse<UploadAvatarResponse>.SuccessResponse(
                    response,
                    "Avatar uploaded successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading avatar");
                return StatusCode(500, ApiResponse<UploadAvatarResponse>.ErrorResponse(
                    "Failed to upload avatar"));
            }
        }

        [HttpDelete("me/avatar")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteAvatar()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<bool>.ErrorResponse(
                        "User not authenticated"));

                var result = await _userProfileService.DeleteAvatarAsync(userId);

                if (!result)
                    return BadRequest(ApiResponse<bool>.ErrorResponse(
                        "Failed to delete avatar"));

                return Ok(ApiResponse<bool>.SuccessResponse(
                    true,
                    "Avatar deleted successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting avatar");
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    "Failed to delete avatar"));
            }
        }

        /// <summary>
        /// Get user statistics
        /// </summary>
        //[HttpGet("me/statistics")]
        //public async Task<ActionResult<ApiResponse<UserStatisticsResponse>>> GetMyStatistics()
        //{
        //    try
        //    {
        //        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //        if (string.IsNullOrEmpty(userId))
        //            return Unauthorized(ApiResponse<UserStatisticsResponse>.ErrorResponse(
        //                "User not authenticated"));

        //        //var statistics = await _userProfileService.GetUserStatisticsAsync(userId);

        //        if (statistics == null)
        //            return NotFound(ApiResponse<UserStatisticsResponse>.ErrorResponse(
        //                "Statistics not found"));

        //        return Ok(ApiResponse<UserStatisticsResponse>.SuccessResponse(
        //            statistics,
        //            "Statistics retrieved successfully"));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving user statistics");
        //        return StatusCode(500, ApiResponse<UserStatisticsResponse>.ErrorResponse(
        //            "Failed to retrieve statistics"));
        //    }
        //}
    }
}

