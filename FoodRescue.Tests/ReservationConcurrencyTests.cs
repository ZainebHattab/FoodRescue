using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FoodRescue.Tests;

public class ReservationConcurrencyTests
{
    private static ApplicationDbContext CreateContext()
    {
        var cs = Environment.GetEnvironmentVariable("FOODRESCUE_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                "Environment variable FOODRESCUE_TEST_CONNECTION is not set.");
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(cs, sql => sql.EnableRetryOnFailure())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    [Trait("Category", "Concurrency")]
    public async Task Twenty_parallel_requests_for_five_bags_exactly_five_succeed()
    {
        const int bags = 5;
        const int requests = 20;

       

        var suffix = Guid.NewGuid().ToString("N");
        var userId = Guid.NewGuid().ToString();
        int storeId, categoryId, offerId;

        // Arrange: one user, one category, one store, one offer with 5 bags.
        await using (var arrangeDb = CreateContext())
        {
            arrangeDb.Users.Add(new ApplicationUser
            {
                Id = userId,
                UserName = $"conc-{suffix}@test.local",
                NormalizedUserName = $"CONC-{suffix}@TEST.LOCAL".ToUpperInvariant(),
                Email = $"conc-{suffix}@test.local",
                NormalizedEmail = $"CONC-{suffix}@TEST.LOCAL".ToUpperInvariant(),
                FullName = "Concurrency Test"
            });

            var category = new Category { Name = $"ConcCat-{suffix}" };
            arrangeDb.Categories.Add(category);
            await arrangeDb.SaveChangesAsync();
            categoryId = category.Id;

            var store = new Store
            {
                Name = $"ConcStore-{suffix}",
                Description = "Concurrency test store",
                City = "Tunis",
                Address = "1 Test Street",
                IsApproved = true,
                OwnerId = userId
            };
            arrangeDb.Stores.Add(store);
            await arrangeDb.SaveChangesAsync();
            storeId = store.Id;

            var offer = new Offer
            {
                StoreId = storeId,
                CategoryId = categoryId,
                Title = $"ConcOffer-{suffix}",
                OriginalPrice = 10m,
                DiscountedPrice = 4m,
                QuantityAvailable = bags,
                PickupStartUtc = DateTime.UtcNow.AddHours(-1),
                PickupEndUtc = DateTime.UtcNow.AddHours(2),
                Status = OfferStatus.Published
            };
            arrangeDb.Offers.Add(offer);
            await arrangeDb.SaveChangesAsync();
            offerId = offer.Id;
        }

        try
        {
            // Act: 20 tasks wait on a gate, then all start at the same moment.
            var gate = new TaskCompletionSource();

            var tasks = Enumerable.Range(0, requests).Select(_ => Task.Run(async () =>
            {
                await gate.Task;
                await using var db = CreateContext();
                var service = new ReservationService(db, NullLogger<ReservationService>.Instance);
                return await service.ReserveAsync(offerId, userId, 1);
            })).ToList();

            gate.SetResult();
            var results = await Task.WhenAll(tasks);

            // Assert
            var succeeded = results.Count(r => r.Succeeded);
            Assert.Equal(bags, succeeded);

            await using var checkDb = CreateContext();
            var remaining = await checkDb.Offers
                .Where(o => o.Id == offerId)
                .Select(o => o.QuantityAvailable)
                .SingleAsync();
            var reservationCount = await checkDb.Reservations
                .CountAsync(r => r.OfferId == offerId);

            Assert.Equal(0, remaining);
            Assert.Equal(bags, reservationCount);
        }
        finally
        {
            // Cleanup: children first, then parents.
            await using var cleanDb = CreateContext();
            await cleanDb.Reservations.Where(r => r.OfferId == offerId).ExecuteDeleteAsync();
            await cleanDb.Offers.Where(o => o.Id == offerId).ExecuteDeleteAsync();
            await cleanDb.Stores.Where(s => s.Id == storeId).ExecuteDeleteAsync();
            await cleanDb.Categories.Where(c => c.Id == categoryId).ExecuteDeleteAsync();
            await cleanDb.Users.Where(u => u.Id == userId).ExecuteDeleteAsync();
        }
    }
}