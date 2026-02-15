using HireQuestVR.Application.Interfaces.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PresenceController : ControllerBase
    {
        private readonly IPresenceService _presenceService;
        private readonly IConnectionMappingService _connectionMapping;
        private readonly ILogger<PresenceController> _logger;

        public PresenceController(
            IPresenceService presenceService,
            IConnectionMappingService connectionMapping,
            ILogger<PresenceController> logger)
        {
            _presenceService = presenceService;
            _connectionMapping = connectionMapping;
            _logger = logger;
        }

        [HttpGet("online")]
        public async Task<IActionResult> GetOnlineUsers()
        {
            try
            {
                var users = await _presenceService.GetOnlineUsersAsync();
                return Ok(new { success = true, users });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving online users");
                return StatusCode(500, new { success = false, message = "Failed to retrieve users" });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPresence(string userId)
        {
            try
            {
                var presence = await _presenceService.GetUserPresenceAsync(userId);
                if (presence == null)
                {
                    return NotFound(new { success = false, message = "User presence not found" });
                }

                return Ok(new { success = true, presence });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user presence");
                return StatusCode(500, new { success = false, message = "Failed to retrieve presence" });
            }
        }

        [HttpGet("connections")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllConnections()
        {
            try
            {
                var connections = _connectionMapping.GetAllConnections();
                return Ok(new { success = true, connections });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving connections");
                return StatusCode(500, new { success = false, message = "Failed to retrieve connections" });
            }
        }
    }
}
