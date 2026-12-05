using System.Security.Claims;
using FoodRescue.web.Services;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.web.Controllers;

[Authorize(Roles = "Customer")]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var form = await _reviews.GetFormAsync(userId, id);
        if (form == null)
        {
            TempData["Error"] = "This reservation cannot be reviewed.";
            return RedirectToAction("Mine", "Reservations");
        }

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            // OfferTitle and StoreName are not posted back: reload them from the database.
            var form = await _reviews.GetFormAsync(userId, model.ReservationId);
            if (form == null)
            {
                TempData["Error"] = "This reservation cannot be reviewed.";
                return RedirectToAction("Mine", "Reservations");
            }

            model.OfferTitle = form.OfferTitle;
            model.StoreName = form.StoreName;
            return View(model);
        }

        var result = await _reviews.CreateAsync(userId, model.ReservationId, model.Rating, model.Comment);

        if (result.Succeeded)
        {
            TempData["Success"] = "Thank you, your review has been saved.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction("Mine", "Reservations");
    }
}