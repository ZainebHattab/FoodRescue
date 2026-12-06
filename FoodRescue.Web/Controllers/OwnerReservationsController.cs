using System.Security.Claims;
using FoodRescue.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers;

[Authorize(Roles = "StoreOwner")]
public class OwnerReservationsController : Controller
{
    private readonly IReservationService _reservations;

    public OwnerReservationsController(IReservationService reservations)
    {
        _reservations = reservations;
    }

    [HttpGet]
    public IActionResult Pickup()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pickup(string pickupCode)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (ownerId == null)
        {
            return Challenge();
        }

        var result = await _reservations.ConfirmPickupAsync(ownerId, pickupCode);

        if (result.Succeeded)
        {
            TempData["Success"] = "Pickup confirmed. You can hand over the bag.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Pickup));
    }
}