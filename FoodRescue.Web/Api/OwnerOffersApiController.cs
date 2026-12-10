using System.Security.Claims;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [Route("api/owner/offers")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "StoreOwner")]
    public class OwnerOffersApiController : ControllerBase
    {
        private const string NotFoundMessage = "Offer not found.";

        private readonly IOfferService _offers;

        public OwnerOffersApiController(IOfferService offers)
        {
            _offers = offers;
        }

        // The owner id always comes from the JWT, never from the URL or the body.
        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static OwnerOfferDto ToDto(Offer o, DateTime nowUtc) => new()
        {
            Id = o.Id,
            StoreId = o.StoreId,
            StoreName = o.Store?.Name ?? "",
            CategoryId = o.CategoryId,
            CategoryName = o.Category?.Name ?? "",
            Title = o.Title,
            Description = o.Description,
            OriginalPrice = o.OriginalPrice,
            DiscountedPrice = o.DiscountedPrice,
            QuantityAvailable = o.QuantityAvailable,
            PickupStartLocal = o.PickupStartUtc.AddHours(1),
            PickupEndLocal = o.PickupEndUtc.AddHours(1),
            ImageUrl = o.ImageUrl,
            Status = o.Status.ToString(),
            IsSoldOut = o.QuantityAvailable == 0,
            IsExpired = o.PickupEndUtc < nowUtc
        };

        private static OfferFormViewModel ToViewModel(int id, OwnerOfferInputDto d) => new()
        {
            Id = id,
            StoreId = d.StoreId,
            CategoryId = d.CategoryId,
            Title = d.Title,
            Description = d.Description,
            OriginalPrice = d.OriginalPrice,
            DiscountedPrice = d.DiscountedPrice,
            QuantityAvailable = d.QuantityAvailable,
            PickupStart = d.PickupStartLocal,
            PickupEnd = d.PickupEndLocal,
            ExistingImageUrl = d.ImageUrl
        };

        // Turns a service error into 404 (not found) or 400 (anything else).
        private ActionResult ErrorResult(string? error)
        {
            if (error == NotFoundMessage) return NotFound();
            return Problem(detail: error ?? "The request could not be completed.",
                           statusCode: StatusCodes.Status400BadRequest);
        }

        // GET /api/owner/offers
        [HttpGet]
        public async Task<ActionResult<List<OwnerOfferDto>>> GetAll()
        {
            var offers = await _offers.GetByOwnerAsync(CurrentUserId);
            var nowUtc = DateTime.UtcNow;
            return Ok(offers.Select(o => ToDto(o, nowUtc)).ToList());
        }

        // GET /api/owner/offers/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OwnerOfferDto>> GetById(int id)
        {
            var offers = await _offers.GetByOwnerAsync(CurrentUserId);
            var offer = offers.FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            return Ok(ToDto(offer, DateTime.UtcNow));
        }

        // POST /api/owner/offers  (creates a Draft)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OwnerOfferInputDto input)
        {
            var model = ToViewModel(0, input);
            if (!TryValidateModel(model)) return ValidationProblem(ModelState);

            var (success, error) = await _offers.CreateAsync(CurrentUserId, model);
            if (!success) return ErrorResult(error);

            return StatusCode(StatusCodes.Status201Created,
                new { message = "Offer created as a draft. Publish it when you are ready." });
        }

        // PUT /api/owner/offers/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OwnerOfferInputDto input)
        {
            var model = ToViewModel(id, input);
            if (!TryValidateModel(model)) return ValidationProblem(ModelState);

            var (success, error) = await _offers.UpdateAsync(CurrentUserId, model);
            if (!success) return ErrorResult(error);

            return NoContent();
        }

        // POST /api/owner/offers/5/publish
        [HttpPost("{id:int}/publish")]
        public async Task<IActionResult> Publish(int id)
        {
            var (success, error) = await _offers.PublishAsync(id, CurrentUserId);
            if (!success) return ErrorResult(error);

            return NoContent();
        }

        // DELETE /api/owner/offers/5  (cancels the offer, it is not removed)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var ok = await _offers.CancelAsync(id, CurrentUserId);
            if (!ok) return NotFound();

            return NoContent();
        }
    }
}