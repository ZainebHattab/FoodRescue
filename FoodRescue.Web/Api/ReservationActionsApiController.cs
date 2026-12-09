using System.Security.Claims;
using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [Route("api/reservations")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Customer")]
    public class ReservationActionsApiController : ControllerBase
    {
        private readonly IReservationService _reservations;

        public ReservationActionsApiController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // POST /api/reservations  (atomic: same service as the web site)
        [HttpPost]
        public async Task<IActionResult> Reserve([FromBody] ReserveRequestDto input)
        {
            var result = await _reservations.ReserveAsync(input.OfferId, CurrentUserId, input.Quantity);
            if (!result.Succeeded)
            {
                return Problem(detail: result.Error ?? "Could not reserve this offer.",
                               statusCode: StatusCodes.Status400BadRequest);
            }

            return StatusCode(StatusCodes.Status201Created,
                new { message = "Bag reserved. See GET /api/reservations/mine for your pickup code." });
        }

        // DELETE /api/reservations/5  (cancels and gives the bags back)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _reservations.CancelAsync(id, CurrentUserId);
            if (!result.Succeeded)
            {
                return Problem(detail: result.Error ?? "This reservation cannot be cancelled.",
                               statusCode: StatusCodes.Status400BadRequest);
            }

            return NoContent();
        }
    }
}