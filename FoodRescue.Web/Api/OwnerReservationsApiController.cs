using System.Security.Claims;
using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [Route("api/owner/reservations")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "StoreOwner")]
    public class OwnerReservationsApiController : ControllerBase
    {
        private readonly IReservationService _reservations;

        public OwnerReservationsApiController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // POST /api/owner/reservations/confirm-pickup
        [HttpPost("confirm-pickup")]
        public async Task<IActionResult> ConfirmPickup([FromBody] ConfirmPickupRequestDto input)
        {
            var result = await _reservations.ConfirmPickupAsync(CurrentUserId, input.PickupCode);
            if (!result.Succeeded)
            {
                return Problem(detail: result.Error ?? "Could not confirm this pickup.",
                               statusCode: StatusCodes.Status400BadRequest);
            }

            return Ok(new { message = "Pickup confirmed." });
        }
    }
}