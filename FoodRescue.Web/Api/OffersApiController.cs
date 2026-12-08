using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/offers")]
    [Produces("application/json")]
    public class OffersApiController : ControllerBase
    {
        private readonly IOfferBrowseService _service;

        public OffersApiController(IOfferBrowseService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<OfferSummaryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<OfferSummaryDto>>> GetOffers(
            [FromQuery] string? city,
            [FromQuery] int? categoryId,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1)
        {
            var vm = await _service.SearchAsync(city, categoryId, maxPrice, page);

            return Ok(new PagedResultDto<OfferSummaryDto>
            {
                Page = vm.Page,
                PageSize = vm.PageSize,
                TotalCount = vm.TotalCount,
                TotalPages = vm.TotalPages,
                Items = vm.Items.Select(ToSummary).ToList()
            });
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(OfferDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OfferDetailsDto>> GetOffer(int id)
        {
            var vm = await _service.GetDetailsAsync(id);
            if (vm == null)
            {
                return NotFound();
            }
            return Ok(ToDetails(vm));
        }

        private static OfferSummaryDto ToSummary(OfferCardViewModel o) => new()
        {
            Id = o.Id,
            Title = o.Title,
            StoreName = o.StoreName,
            City = o.City,
            CategoryName = o.CategoryName,
            OriginalPrice = o.OriginalPrice,
            DiscountedPrice = o.DiscountedPrice,
            QuantityAvailable = o.QuantityAvailable,
            PickupStartUtc = o.PickupStartUtc,
            PickupEndUtc = o.PickupEndUtc,
            ImageUrl = o.ImageUrl
        };

        private static OfferDetailsDto ToDetails(OfferDetailsViewModel o) => new()
        {
            Id = o.Id,
            Title = o.Title,
            Description = o.Description,
            CategoryName = o.CategoryName,
            OriginalPrice = o.OriginalPrice,
            DiscountedPrice = o.DiscountedPrice,
            QuantityAvailable = o.QuantityAvailable,
            PickupStartUtc = o.PickupStartUtc,
            PickupEndUtc = o.PickupEndUtc,
            ImageUrl = o.ImageUrl,
            StoreId = o.StoreId,
            StoreName = o.StoreName,
            StoreDescription = o.StoreDescription,
            City = o.City,
            Address = o.Address,
            AverageRating = o.AverageRating,
            ReviewCount = o.ReviewCount,
            IsSoldOut = o.IsSoldOut,
            IsExpired = o.IsExpired,
            CanReserve = o.CanReserve
        };
    }
}