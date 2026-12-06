using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminStoresController : Controller
    {
        private readonly IStoreService _stores;

        public AdminStoresController(IStoreService stores)
        {
            _stores = stores;
        }

        // GET: /AdminStores
        public async Task<IActionResult> Index()
        {
            var pending = await _stores.GetPendingAsync();
            return View(pending);
        }

        // POST: /AdminStores/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var ok = await _stores.ApproveAsync(id);
            if (!ok) return NotFound();

            TempData["Message"] = "Store approved.";
            return RedirectToAction(nameof(Index));
        }
    }
}