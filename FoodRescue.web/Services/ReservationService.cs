using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services;

public interface IReservationService
{
    Task<ReserveResult> ReserveAsync(int offerId, string userId, int qty);
    Task<List<MyReservationViewModel>> GetForCustomerAsync(string userId);
    Task<ReserveResult> ConfirmPickupAsync(string ownerId, string pickupCode);
    Task<ReserveResult> CancelAsync(int reservationId, string userId);
}

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<ReservationService> _logger;

    public ReservationService(ApplicationDbContext db, ILogger<ReservationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ReserveResult> ReserveAsync(int offerId, string userId, int qty)
    {
        if (qty < 1)
        {
            return ReserveResult.Fail("Quantity must be at least 1.");
        }

        // Required because EnableRetryOnFailure is on: EF Core must be able to replay the whole block.
        var strategy = _db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            // One atomic SQL UPDATE: check + decrement together.
            var updated = await _db.Offers
                .Where(o => o.Id == offerId
                         && o.Status == OfferStatus.Published
                         && o.QuantityAvailable >= qty
                         && o.PickupEndUtc > DateTime.UtcNow)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    o => o.QuantityAvailable, o => o.QuantityAvailable - qty));

            if (updated == 0)
            {
                return ReserveResult.Fail("This offer is no longer available.");
            }

            var reservation = new Reservation
            {
                OfferId = offerId,
                CustomerId = userId,
                Quantity = qty,
                PickupCode = CodeGenerator.New(),
                Status = ReservationStatus.Reserved,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.Reservations.Add(reservation);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            _logger.LogInformation(
                "Reservation {ReservationId} created for offer {OfferId} (qty {Qty})",
                reservation.Id, offerId, qty);

            return ReserveResult.Ok(reservation.Id);
        });
    }

    public async Task<List<MyReservationViewModel>> GetForCustomerAsync(string userId)
    {
        return await _db.Reservations
            .AsNoTracking()
            .Where(r => r.CustomerId == userId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new MyReservationViewModel
            {
                Id = r.Id,
                OfferId = r.OfferId,
                OfferTitle = r.Offer.Title,
                StoreName = r.Offer.Store.Name,
                Address = r.Offer.Store.Address,
                City = r.Offer.Store.City,
                Quantity = r.Quantity,
                UnitPrice = r.Offer.DiscountedPrice,
                PickupCode = r.PickupCode,
                Status = r.Status,
                CreatedAtUtc = r.CreatedAtUtc,
                PickupStartUtc = r.Offer.PickupStartUtc,
                PickupEndUtc = r.Offer.PickupEndUtc,
                HasReview = r.Review != null
            })
            .ToListAsync();
    }

    public async Task<ReserveResult> ConfirmPickupAsync(string ownerId, string pickupCode)
    {
        var code = (pickupCode ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0)
        {
            return ReserveResult.Fail("Please enter a pickup code.");
        }

        // Ownership check: the reservation must belong to an offer of a store owned by this user.
        var reservationId = await _db.Reservations
            .AsNoTracking()
            .Where(r => r.PickupCode == code
                     && r.Status == ReservationStatus.Reserved
                     && r.Offer.Store.OwnerId == ownerId)
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync();

        // Same message for "wrong code", "already used" and "not your store": we reveal nothing.
        if (reservationId == null)
        {
            return ReserveResult.Fail("Invalid code, or this reservation cannot be confirmed.");
        }

        // Atomic: only one request can switch Reserved -> PickedUp.
        var updated = await _db.Reservations
            .Where(r => r.Id == reservationId && r.Status == ReservationStatus.Reserved)
            .ExecuteUpdateAsync(s => s.SetProperty(
                r => r.Status, ReservationStatus.PickedUp));

        if (updated == 0)
        {
            return ReserveResult.Fail("Invalid code, or this reservation cannot be confirmed.");
        }

        _logger.LogInformation(
            "Pickup confirmed for reservation {ReservationId} by owner {OwnerId}",
            reservationId, ownerId);

        return ReserveResult.Ok(reservationId.Value);
    }

    public async Task<ReserveResult> CancelAsync(int reservationId, string userId)
    {
        var strategy = _db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var now = DateTime.UtcNow;

            // Atomic: only one request can switch Reserved -> Cancelled.
            // Ownership (CustomerId) and the "before pickup window" rule are inside the WHERE.
            var updated = await _db.Reservations
                .Where(r => r.Id == reservationId
                         && r.CustomerId == userId
                         && r.Status == ReservationStatus.Reserved
                         && r.Offer.PickupStartUtc > now)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    r => r.Status, ReservationStatus.Cancelled));

            if (updated == 0)
            {
                return ReserveResult.Fail("This reservation cannot be cancelled.");
            }

            // Read what to give back (the reservation is already ours and Cancelled).
            var info = await _db.Reservations
                .AsNoTracking()
                .Where(r => r.Id == reservationId)
                .Select(r => new { r.OfferId, r.Quantity })
                .FirstAsync();

            // Same atomic pattern as ReserveAsync, in reverse.
            await _db.Offers
                .Where(o => o.Id == info.OfferId)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    o => o.QuantityAvailable, o => o.QuantityAvailable + info.Quantity));

            await tx.CommitAsync();

            _logger.LogInformation(
                "Reservation {ReservationId} cancelled, {Qty} bag(s) returned to offer {OfferId}",
                reservationId, info.Quantity, info.OfferId);

            return ReserveResult.Ok(reservationId);
        });
    }
}