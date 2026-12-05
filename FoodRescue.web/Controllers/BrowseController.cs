using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers
{
    [AllowAnonymous]
    public class BrowseController : Controller
    {
        private readonly IOfferBrowseService _service;
        private readonly IReviewService _reviews;

        public BrowseController(IOfferBrowseService service, IReviewService reviews)
        {
            _service = service;
            _reviews = reviews;
        }

        public async Task<IActionResult> Index(string? city, int? categoryId, decimal? maxPrice, int page = 1)
        {
            var vm = await _service.SearchAsync(city, categoryId, maxPrice, page);
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vm = await _service.GetDetailsAsync(id);
            if (vm == null)
            {
                return NotFound();
            }
            return View(vm);
        }

        public async Task<IActionResult> Store(int id)
        {
            var vm = await _reviews.GetForStoreAsync(id);
            if (vm == null)
            {
                return NotFound();
            }
            return View(vm);
        }
    }
}