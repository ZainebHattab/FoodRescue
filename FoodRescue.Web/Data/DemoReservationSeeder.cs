using FoodRescue.web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Data;

public static class DemoReservationSeeder
{
    private record DemoReservation(
        string OfferTitle, string CustomerEmail, int Quantity,
        ReservationStatus Status, double CreatedHoursAgo);

    private static readonly DemoReservation[] Reservations =
    {
        // Live offers: bags currently held by customers
        new("Panier viennoiseries du soir", "customer1@foodrescue.local", 2, ReservationStatus.Reserved, 1),
        new("Cagette de légumes de saison", "customer2@foodrescue.local", 1, ReservationStatus.Reserved, 2),
        new("Panier de fruits mûrs",        "customer1@foodrescue.local", 1, ReservationStatus.Reserved, 3),

        // Cancelled by the customer: the bag went back to the offer, so no quantity is taken
        new("Baguettes et pain complet",    "customer2@foodrescue.local", 1, ReservationStatus.Cancelled, 5),

        // Past offer (expired): two pickups done, one no-show
        new("Croissants d'hier", "customer1@foodrescue.local", 1, ReservationStatus.PickedUp, 30),
        new("Croissants d'hier", "customer2@foodrescue.local", 1, ReservationStatus.PickedUp, 29),
        new("Croissants d'hier", "customer1@foodrescue.local", 1, ReservationStatus.NoShow,   28),
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = services.GetRequiredService<ILogger<ApplicationUser>>();
        var now = DateTime.UtcNow;

        foreach (var r in Reservations)
        {
            var offer = await db.Set<Offer>().FirstOrDefaultAsync(o => o.Title == r.OfferTitle);
            var customer = await userManager.FindByEmailAsync(r.CustomerEmail);
            if (offer is null || customer is null)
            {
                logger.LogWarning("Demo reservation on {Title} skipped: offer or customer not found.", r.OfferTitle);
                continue;
            }

            // Idempotent: same offer, customer and status is never created twice.
            var exists = await db.Set<Reservation>().AnyAsync(x =>
                x.OfferId == offer.Id && x.CustomerId == customer.Id && x.Status == r.Status);
            if (exists)
                continue;

            db.Set<Reservation>().Add(new Reservation
            {
                OfferId = offer.Id,
                CustomerId = customer.Id,
                Quantity = r.Quantity,
                Status = r.Status,
                PickupCode = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                CreatedAtUtc = now.AddHours(-r.CreatedHoursAgo)
            });

            // Keep the stock consistent: every reservation except a cancelled one holds its bags.
            if (r.Status != ReservationStatus.Cancelled)
                offer.QuantityAvailable = Math.Max(0, offer.QuantityAvailable - r.Quantity);
        }

        await db.SaveChangesAsync();
    }
}