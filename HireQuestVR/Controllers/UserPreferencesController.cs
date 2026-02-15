using HireQuestVR.Application.DTOs.UserPreferences;
using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserPreferencesController : ControllerBase
    {
        private readonly IUserPreferencesService _userPreferencesService;
        public UserPreferencesController(IUserPreferencesService userPreferencesService)
        {
            _userPreferencesService = userPreferencesService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dto = await _userPreferencesService.GetUserPreferencesAsync(userId);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<ActionResult> Create(UserPreferencesDto dto)
        {
            dto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var created = await _userPreferencesService.CreateUserPreferencesAsync(dto);
            return Ok(created);
        }
        [HttpPut]
        public async Task<ActionResult> Update(UserPreferencesDto dto)
        {
            dto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var updated = await _userPreferencesService.UpdateUserPreferencesAsync(dto);
            return Ok(updated);
        }

    }
}
