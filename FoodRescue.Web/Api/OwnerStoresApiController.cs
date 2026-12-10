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
    [Route("api/owner/stores")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "StoreOwner")]
    public class OwnerStoresApiController : ControllerBase
    {
        private readonly IStoreService _stores;

        public OwnerStoresApiController(IStoreService stores)
        {
            _stores = stores;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static StoreDto ToDto(Store s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            City = s.City,
            Address = s.Address,
            IsApproved = s.IsApproved
        };

        private static StoreFormViewModel ToViewModel(int id, StoreInputDto d) => new()
        {
            Id = id,
            Name = d.Name,
            Description = d.Description,
            City = d.City,
            Address = d.Address
        };

        // GET /api/owner/stores
        [HttpGet]
        public async Task<ActionResult<List<StoreDto>>> GetAll()
        {
            var stores = await _stores.GetByOwnerAsync(CurrentUserId);
            return Ok(stores.Select(ToDto).ToList());
        }

        // GET /api/owner/stores/3
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StoreDto>> GetById(int id)
        {
            var stores = await _stores.GetByOwnerAsync(CurrentUserId);
            var store = stores.FirstOrDefault(s => s.Id == id);
            if (store == null) return NotFound();

            return Ok(ToDto(store));
        }

        // POST /api/owner/stores  (created as not approved)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StoreInputDto input)
        {
            var model = ToViewModel(0, input);
            if (!TryValidateModel(model)) return ValidationProblem(ModelState);

            var newId = await _stores.CreateAsync(CurrentUserId, model);
            return StatusCode(StatusCodes.Status201Created,
                new { id = newId, message = "Store created. It will be visible once an admin approves it." });
        }

        // PUT /api/owner/stores/3
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StoreInputDto input)
        {
            var model = ToViewModel(id, input);
            if (!TryValidateModel(model)) return ValidationProblem(ModelState);

            var ok = await _stores.UpdateAsync(CurrentUserId, model);
            if (!ok) return NotFound();

            return NoContent();
        }
    }
}