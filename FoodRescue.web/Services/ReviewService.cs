using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services;

public interface IReviewService
{
    Task<ReviewFormViewModel?> GetFormAsync(string userId, int reservationId);
    Task<ReserveResult> CreateAsync(string userId, int reservationId, int rating, string? comment);
    Task<StoreReviewsViewModel?> GetForStoreAsync(int storeId);
}

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(ApplicationDbContext db, ILogger<ReviewService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ReviewFormViewModel?> GetFormAsync(string userId, int reservationId)
    {
        // Ownership, status and "no review yet" are all inside the query.
        // Returns null when the form must not be shown.
        return await _db.Reservations
            .AsNoTracking()
            .Where(r => r.Id == reservationId
                     && r.CustomerId == userId
                     && r.Status == ReservationStatus.PickedUp
                     && r.Review == null)
            .Select(r => new ReviewFormViewModel
            {
                ReservationId = r.Id,
                OfferTitle = r.Offer.Title,
                StoreName = r.Offer.Store.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<StoreReviewsViewModel?> GetForStoreAsync(int storeId)
    {
        // Only approved stores are public.
        var vm = await _db.Stores
            .AsNoTracking()
            .Where(s => s.Id == storeId && s.IsApproved)
            .Select(s => new StoreReviewsViewModel
            {
                StoreId = s.Id,
                StoreName = s.Name,
                City = s.City,
                Address = s.Address
            })
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            return null;
        }

        // (double?) makes the average return null (not an exception) when there is no review.
        vm.AverageRating = await _db.Reviews
            .Where(r => r.StoreId == storeId)
            .AverageAsync(r => (double?)r.Rating);

        vm.ReviewCount = await _db.Reviews
            .CountAsync(r => r.StoreId == storeId);

        // Latest 50 reviews, newest first.
        vm.Reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.StoreId == storeId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .Take(50)
            .Select(r => new ReviewItemViewModel
            {
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc,
                AuthorFullName = r.Reservation.Customer.FullName
            })
            .ToListAsync();

        return vm;
    }

    public async Task<ReserveResult> CreateAsync(string userId, int reservationId, int rating, string? comment)
    {
        if (rating < 1 || rating > 5)
        {
            return ReserveResult.Fail("The rating must be between 1 and 5.");
        }

        var cleanComment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (cleanComment != null && cleanComment.Length > 1000)
        {
            return ReserveResult.Fail("The comment cannot be longer than 1000 characters.");
        }

        // Ownership is inside the query: a reservation of another customer is simply "not found".
        var info = await _db.Reservations
            .AsNoTracking()
            .Where(r => r.Id == reservationId && r.CustomerId == userId)
            .Select(r => new
            {
                r.Status,
                StoreId = r.Offer.StoreId,
                HasReview = r.Review != null
            })
            .FirstOrDefaultAsync();

        // Same message for "does not exist" and "not yours": we reveal nothing.
        if (info == null)
        {
            return ReserveResult.Fail("This reservation cannot be reviewed.");
        }

        if (info.Status != ReservationStatus.PickedUp)
        {
            return ReserveResult.Fail("You can only review a reservation after you picked it up.");
        }

        if (info.HasReview)
        {
            return ReserveResult.Fail("You have already reviewed this reservation.");
        }

        var review = new Review
        {
            ReservationId = reservationId,
            StoreId = info.StoreId, // taken from the database, never from the form
            Rating = rating,
            Comment = cleanComment,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Reviews.Add(review);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Rare case: two requests passed the check above at the same time.
            // The unique index on ReservationId rejected the second insert.
            var alreadyThere = await _db.Reviews
                .AsNoTracking()
                .AnyAsync(r => r.ReservationId == reservationId);

            if (alreadyThere)
            {
                return ReserveResult.Fail("You have already reviewed this reservation.");
            }

            throw; // any other database problem must not be hidden
        }

        _logger.LogInformation(
            "Review {ReviewId} created for reservation {ReservationId} (store {StoreId}, rating {Rating})",
            review.Id, reservationId, info.StoreId, rating);

        return ReserveResult.Ok(reservationId);

        if (info.Status != ReservationStatus.PickedUp)
        {
            return ReserveResult.Fail("You can only review a reservation after you picked it up.");
        }
    }
}