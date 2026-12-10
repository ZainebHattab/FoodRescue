using FoodRescue.web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Api
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    [ApiController]
    [Route("api/categories")]
    public class CategoriesApiController : ControllerBase
    {
        private readonly IOfferService _offers;

        public CategoriesApiController(IOfferService offers)
        {
            _offers = offers;
        }

        // GET /api/categories  (public, like GET /api/offers)
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            var categories = await _offers.GetCategoriesAsync();
            return Ok(categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList());
        }
    }
}