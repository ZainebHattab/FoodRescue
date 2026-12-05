using FoodRescue.web.Models.Entities;
using FoodRescue.web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FoodRescue.Tests;

public class AdminDashboardServiceTests
{
    private static AdminDashboardService CreateService(TestDb t) =>
        new AdminDashboardService(t.Db);

    // Ajoute une réservation sur l'offre donnée, avec la quantité voulue.
    private static async Task AddReservationAsync(TestDb t, int offerId, ReservationStatus status, int quantity)
    {
        t.Db.Reservations.Add(new Reservation
        {
            OfferId = offerId,
            CustomerId = TestDb.CustomerId,
            Quantity = quantity,
            PickupCode = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            Status = status,
            CreatedAtUtc = DateTime.UtcNow
        });
        await t.Db.SaveChangesAsync();
    }

    [Fact]
    public async Task Get_WithNoReservationsOrReviews_ReturnsZerosAndNullAverage()
    {
        using var t = new TestDb();

        var vm = await CreateService(t).GetAsync();

        // TestDb crée 3 utilisateurs (sans rôle), 1 magasin approuvé, 1 offre Published
        Assert.Equal(3, vm.TotalUsers);
        Assert.Equal(0, vm.UsersByRole["Customer"]);
        Assert.Equal(0, vm.UsersByRole["StoreOwner"]);
        Assert.Equal(0, vm.UsersByRole["Admin"]);
        Assert.Equal(1, vm.ApprovedStores);
        Assert.Equal(0, vm.PendingStores);
        Assert.Equal(1, vm.OffersByStatus["Published"]);
        Assert.Equal(0, vm.OffersByStatus["Draft"]);
        Assert.Equal(0, vm.OffersByStatus["Cancelled"]);

        // Les 4 statuts de réservation sont présents, tous à 0
        Assert.Equal(4, vm.ReservationsByStatus.Count);
        Assert.All(vm.ReservationsByStatus.Values, v => Assert.Equal(0, v));

        Assert.Equal(0, vm.BagsRescued);
        Assert.Equal(0, vm.ReviewCount);
        Assert.Null(vm.AverageRating);
        Assert.Empty(vm.TopStores);
        Assert.Empty(vm.LatestReservations);
    }

    [Fact]
    public async Task Get_CountsReservationsByStatus_AndBagsRescuedOnlyFromPickedUp()
    {
        using var t = new TestDb();
        await AddReservationAsync(t, t.OfferId, ReservationStatus.Reserved, 1);
        await AddReservationAsync(t, t.OfferId, ReservationStatus.Reserved, 1);
        await AddReservationAsync(t, t.OfferId, ReservationStatus.PickedUp, 3);
        await AddReservationAsync(t, t.OfferId, ReservationStatus.PickedUp, 1);
        await AddReservationAsync(t, t.OfferId, ReservationStatus.Cancelled, 2);

        var vm = await CreateService(t).GetAsync();

        Assert.Equal(2, vm.ReservationsByStatus["Reserved"]);
        Assert.Equal(2, vm.ReservationsByStatus["PickedUp"]);
        Assert.Equal(1, vm.ReservationsByStatus["Cancelled"]);
        Assert.Equal(0, vm.ReservationsByStatus["NoShow"]);
        // 3 + 1 = 4 : la somme des Quantity PickedUp, pas le nombre de réservations
        Assert.Equal(4, vm.BagsRescued);
    }

    [Fact]
    public async Task Get_TopStores_AreSortedByPickedUpBags_AndIgnoreOtherStatuses()
    {
        using var t = new TestDb();

        // Second magasin avec sa propre offre
        var category = await t.Db.Categories.FirstAsync();
        var store2 = new Store
        {
            Name = "Second Shop",
            City = "Sfax",
            Address = "2 Test Street",
            IsApproved = true,
            OwnerId = TestDb.OwnerId
        };
        t.Db.Stores.Add(store2);
        await t.Db.SaveChangesAsync();

        var offer2 = new Offer
        {
            StoreId = store2.Id,
            CategoryId = category.Id,
            Title = "Second bag",
            OriginalPrice = 8m,
            DiscountedPrice = 3m,
            QuantityAvailable = 5,
            PickupStartUtc = DateTime.UtcNow.AddHours(-2),
            PickupEndUtc = DateTime.UtcNow.AddHours(-1),
            Status = OfferStatus.Published
        };
        t.Db.Offers.Add(offer2);
        await t.Db.SaveChangesAsync();

        // Test Bakery : 1 sac récupéré. Second Shop : 3 sacs récupérés + 10 seulement réservés.
        await AddReservationAsync(t, t.OfferId, ReservationStatus.PickedUp, 1);
        await AddReservationAsync(t, offer2.Id, ReservationStatus.PickedUp, 3);
        await AddReservationAsync(t, offer2.Id, ReservationStatus.Reserved, 10);

        var vm = await CreateService(t).GetAsync();

        Assert.Equal(2, vm.TopStores.Count);
        Assert.Equal("Second Shop", vm.TopStores[0].StoreName);
        Assert.Equal(3, vm.TopStores[0].BagsRescued);
        Assert.Equal("Test Bakery", vm.TopStores[1].StoreName);
        Assert.Equal(1, vm.TopStores[1].BagsRescued);
    }

    [Fact]
    public async Task Get_LatestReservations_ReturnsAtMostTen_WithCustomerFullName()
    {
        using var t = new TestDb();
        for (var i = 0; i < 12; i++)
        {
            await AddReservationAsync(t, t.OfferId, ReservationStatus.Reserved, 1);
        }

        var vm = await CreateService(t).GetAsync();

        Assert.Equal(10, vm.LatestReservations.Count);
        Assert.All(vm.LatestReservations, r => Assert.Equal("Sara Ben Ali", r.CustomerName));
    }
}