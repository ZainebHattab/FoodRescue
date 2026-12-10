using System.Security.Claims;
using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    public class MyReservationDto
    {
        public int Id { get; set; }
        public int OfferId { get; set; }
        public string OfferTitle { get; set; } = "";
        public string StoreName { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string PickupCode { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
        public DateTime PickupStartUtc { get; set; }
        public DateTime PickupEndUtc { get; set; }
        public bool HasReview { get; set; }
    }

    [ApiController]
    [Route("api/reservations")]
    [Produces("application/json")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Customer")]
    public class ReservationsApiController : ControllerBase
    {
        private readonly IReservationService _reservations;

        public ReservationsApiController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        [HttpGet("mine")]
        [ProducesResponseType(typeof(List<MyReservationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<MyReservationDto>>> GetMine()
        {
            // The user id comes from the token, never from the URL or the request body
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var items = await _reservations.GetForCustomerAsync(userId);

            return Ok(items.Select(r => new MyReservationDto
            {
                Id = r.Id,
                OfferId = r.OfferId,
                OfferTitle = r.OfferTitle,
                StoreName = r.StoreName,
                Address = r.Address,
                City = r.City,
                Quantity = r.Quantity,
                UnitPrice = r.UnitPrice,
                TotalPrice = r.UnitPrice * r.Quantity,
                PickupCode = r.PickupCode,
                Status = r.Status.ToString(),
                CreatedAtUtc = r.CreatedAtUtc,
                PickupStartUtc = r.PickupStartUtc,
                PickupEndUtc = r.PickupEndUtc,
                HasReview = r.HasReview
            }).ToList());
        }
    }
}