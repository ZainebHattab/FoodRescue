using System.Security.Claims;
using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers
{
    [Authorize(Roles = "StoreOwner")]
    public class StoresController : Controller
    {
        private readonly IStoreService _stores;

        public StoresController(IStoreService stores)
        {
            _stores = stores;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /Stores
        public async Task<IActionResult> Index()
        {
            var list = await _stores.GetByOwnerAsync(CurrentUserId);
            return View(list);
        }

        // GET: /Stores/Create
        public IActionResult Create()
        {
            return View(new StoreFormViewModel());
        }

        // POST: /Stores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StoreFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _stores.CreateAsync(CurrentUserId, model);
            TempData["Message"] = "Store created. It will be visible once an admin approves it.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Stores/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _stores.GetForEditAsync(id, CurrentUserId);
            if (model == null) return NotFound();
            return View(model);
        }

        // POST: /Stores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StoreFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var ok = await _stores.UpdateAsync(CurrentUserId, model);
            if (!ok) return NotFound();

            TempData["Message"] = "Store updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}