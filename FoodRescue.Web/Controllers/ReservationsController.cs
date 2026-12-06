using System.Security.Claims;
using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers;

[Authorize(Roles = "Customer")]
public class ReservationsController : Controller
{
    private readonly IReservationService _reservations;

    public ReservationsController(IReservationService reservations)
    {
        _reservations = reservations;
    }

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var items = await _reservations.GetForCustomerAsync(userId);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(int offerId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var result = await _reservations.ReserveAsync(offerId, userId, quantity);

        if (result.Succeeded)
        {
            TempData["Success"] = "Bag reserved. Show your pickup code at the store.";
            return RedirectToAction(nameof(Mine));
        }

        TempData["Error"] = result.Error;
        return RedirectToAction("Details", "Browse", new { id = offerId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var result = await _reservations.CancelAsync(id, userId);

        if (result.Succeeded)
        {
            TempData["Success"] = "Reservation cancelled.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Mine));
    }
}