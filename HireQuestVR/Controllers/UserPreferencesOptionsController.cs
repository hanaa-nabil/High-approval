using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPreferencesOptionsController : ControllerBase
    {
        private readonly IUserPreferencesOptionsService _userPreferencesOptionsService;
        public UserPreferencesOptionsController(IUserPreferencesOptionsService userPreferencesOptionsService)
        {
            _userPreferencesOptionsService = userPreferencesOptionsService;
        }
        [HttpGet]
        public IActionResult GetUserPreferencesOptions()
        {
            return Ok(_userPreferencesOptionsService.GetUserPreferencesOptions());
        }
    }
}
