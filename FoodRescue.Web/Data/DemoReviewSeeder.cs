using FoodRescue.web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Data;

public static class DemoReviewSeeder
{
    private record DemoReview(string OfferTitle, string CustomerEmail, int Rating, string Comment, double HoursAgo);

    private static readonly DemoReview[] Reviews =
    {
        new("Croissants d'hier", "customer1@foodrescue.local", 5,
            "Croissants encore croustillants et le retrait était très rapide. Merci !", 20),
        new("Croissants d'hier", "customer2@foodrescue.local", 4,
            "Très bon rapport qualité-prix, un peu d'attente au comptoir.", 18),
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILogger<ApplicationUser>>();
        var now = DateTime.UtcNow;

        foreach (var r in Reviews)
        {
            // Only a PickedUp reservation can be reviewed (same rule as the real app).
            var reservation = await db.Set<Reservation>()
                .Include(x => x.Offer)
                .FirstOrDefaultAsync(x =>
                    x.Offer.Title == r.OfferTitle
                    && x.Customer.Email == r.CustomerEmail
                    && x.Status == ReservationStatus.PickedUp);

            if (reservation is null)
            {
                logger.LogWarning("Demo review on {Title} skipped: no picked-up reservation found.", r.OfferTitle);
                continue;
            }

            // Idempotent: one review per reservation (the same rule as the unique index).
            var exists = await db.Set<Review>().AnyAsync(x => x.ReservationId == reservation.Id);
            if (exists)
                continue;

            db.Set<Review>().Add(new Review
            {
                ReservationId = reservation.Id,
                StoreId = reservation.Offer.StoreId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = now.AddHours(-r.HoursAgo)
            });
        }

        await db.SaveChangesAsync();
    }
}