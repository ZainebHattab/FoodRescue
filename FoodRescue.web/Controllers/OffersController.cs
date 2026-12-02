using System.Security.Claims;
using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodRescue.web.Controllers
{
    [Authorize(Roles = "StoreOwner")]
    public class OffersController : Controller
    {
        private readonly IOfferService _offers;
        private readonly IStoreService _stores;

        public OffersController(IOfferService offers, IStoreService stores)
        {
            _offers = offers;
            _stores = stores;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task FillDropdownsAsync()
        {
            var stores = await _stores.GetByOwnerAsync(CurrentUserId);
            var categories = await _offers.GetCategoriesAsync();
            ViewBag.Stores = new SelectList(stores, "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }

        // GET: /Offers
        public async Task<IActionResult> Index()
        {
            var list = await _offers.GetByOwnerAsync(CurrentUserId);
            return View(list);
        }

        // GET: /Offers/Create
        public async Task<IActionResult> Create()
        {
            var stores = await _stores.GetByOwnerAsync(CurrentUserId);
            if (stores.Count == 0)
            {
                TempData["Error"] = "Create a store first, then you can add offers.";
                return RedirectToAction("Index", "Stores");
            }

            // Default pickup window: starts at the next full hour (Tunis time), lasts 2 hours.
            var localNow = DateTime.UtcNow.AddHours(1);
            var start = new DateTime(localNow.Year, localNow.Month, localNow.Day, localNow.Hour, 0, 0).AddHours(1);

            await FillDropdownsAsync();
            return View(new OfferFormViewModel
            {
                PickupStart = start,
                PickupEnd = start.AddHours(2),
                QuantityAvailable = 1
            });
        }

        // POST: /Offers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OfferFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _offers.CreateAsync(CurrentUserId, model);
                if (success)
                {
                    TempData["Message"] = "Offer created as a draft. Publish it when you are ready.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error ?? "Could not create the offer.");
            }

            await FillDropdownsAsync();
            return View(model);
        }

        // GET: /Offers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _offers.GetForEditAsync(id, CurrentUserId);
            if (model == null) return NotFound();

            await FillDropdownsAsync();
            return View(model);
        }

        // POST: /Offers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OfferFormViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var (success, error) = await _offers.UpdateAsync(CurrentUserId, model);
                if (success)
                {
                    TempData["Message"] = "Offer updated.";
                    return RedirectToAction(nameof(Index));
                }
                if (error == "Offer not found.") return NotFound();
                ModelState.AddModelError(string.Empty, error ?? "Could not update the offer.");
            }

            await FillDropdownsAsync();
            return View(model);
        }

        // POST: /Offers/Publish/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var (success, error) = await _offers.PublishAsync(id, CurrentUserId);
            if (success)
                TempData["Message"] = "Offer published.";
            else
                TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Offers/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var ok = await _offers.CancelAsync(id, CurrentUserId);
            if (!ok) return NotFound();

            TempData["Message"] = "Offer cancelled.";
            return RedirectToAction(nameof(Index));
        }
    }
}