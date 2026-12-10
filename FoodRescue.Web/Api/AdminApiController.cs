using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [Route("api/admin")]
    [Produces("application/json")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    public class AdminApiController : ControllerBase
    {
        private readonly IAdminDashboardService _dashboard;

        public AdminApiController(IAdminDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        [HttpGet("stats")]
        [ProducesResponseType(typeof(AdminDashboardViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<AdminDashboardViewModel>> GetStats()
        {
            return Ok(await _dashboard.GetAsync());
        }
    }
}