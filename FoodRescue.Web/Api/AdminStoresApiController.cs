using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    [ApiController]
    [Route("api/admin/stores")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    public class AdminStoresApiController : ControllerBase
    {
        private readonly IStoreService _stores;

        public AdminStoresApiController(IStoreService stores)
        {
            _stores = stores;
        }

        // GET /api/admin/stores/pending
        [HttpGet("pending")]
        public async Task<ActionResult<List<StoreDto>>> GetPending()
        {
            var stores = await _stores.GetPendingAsync();
            return Ok(stores.Select(s => new StoreDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                City = s.City,
                Address = s.Address,
                IsApproved = s.IsApproved
            }).ToList());
        }

        // POST /api/admin/stores/3/approve
        [HttpPost("{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var ok = await _stores.ApproveAsync(id);
            if (!ok) return NotFound();

            return NoContent();
        }
    }
}