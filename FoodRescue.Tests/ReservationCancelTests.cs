using FoodRescue.web.Models.Entities;
using FoodRescue.web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FoodRescue.Tests;

public class ReservationCancelTests
{
    private static ReservationService CreateService(TestDb t) =>
        new ReservationService(t.Db, NullLogger<ReservationService>.Instance);

    // The seeded window is already over. This moves it into the future and sets stock to 4
    // (as if one bag were already reserved).
    private static async Task OpenPickupWindowAsync(TestDb t)
    {
        var offer = await t.Db.Offers.SingleAsync(o => o.Id == t.OfferId);
        offer.PickupStartUtc = DateTime.UtcNow.AddHours(2);
        offer.PickupEndUtc = DateTime.UtcNow.AddHours(4);
        offer.QuantityAvailable = 4;
        await t.Db.SaveChangesAsync();
    }

    // ExecuteUpdateAsync writes straight to the database and bypasses the change tracker,
    // so we read the real values back with AsNoTracking projections.
    private static async Task<int> StockAsync(TestDb t) =>
        await t.Db.Offers.AsNoTracking()
            .Where(o => o.Id == t.OfferId)
            .Select(o => o.QuantityAvailable)
            .SingleAsync();

    private static async Task<ReservationStatus> StatusAsync(TestDb t, int reservationId) =>
        await t.Db.Reservations.AsNoTracking()
            .Where(r => r.Id == reservationId)
            .Select(r => r.Status)
            .SingleAsync();

    [Fact]
    public async Task Cancel_OwnReservationBeforeWindow_Succeeds_AndReturnsBagToStock()
    {
        using var t = new TestDb();
        await OpenPickupWindowAsync(t);
        var reservationId = await t.AddReservationAsync(ReservationStatus.Reserved, TestDb.CustomerId);

        var result = await CreateService(t).CancelAsync(reservationId, TestDb.CustomerId);

        Assert.True(result.Succeeded);
        Assert.Equal(ReservationStatus.Cancelled, await StatusAsync(t, reservationId));
        Assert.Equal(5, await StockAsync(t)); // 4 + the 1 bag given back
    }

    [Fact]
    public async Task Cancel_ReservationOfAnotherCustomer_Fails_AndChangesNothing()
    {
        using var t = new TestDb();
        await OpenPickupWindowAsync(t);
        var reservationId = await t.AddReservationAsync(ReservationStatus.Reserved, TestDb.CustomerId);

        var result = await CreateService(t).CancelAsync(reservationId, TestDb.OtherCustomerId);

        Assert.False(result.Succeeded);
        Assert.Equal(ReservationStatus.Reserved, await StatusAsync(t, reservationId));
        Assert.Equal(4, await StockAsync(t));
    }

    [Fact]
    public async Task Cancel_AfterPickupWindowStarted_Fails_AndChangesNothing()
    {
        using var t = new TestDb();
        // No OpenPickupWindowAsync here: the seeded window started 2 hours ago.
        var reservationId = await t.AddReservationAsync(ReservationStatus.Reserved, TestDb.CustomerId);

        var result = await CreateService(t).CancelAsync(reservationId, TestDb.CustomerId);

        Assert.False(result.Succeeded);
        Assert.Equal(ReservationStatus.Reserved, await StatusAsync(t, reservationId));
        Assert.Equal(5, await StockAsync(t)); // untouched seed value
    }

    [Theory]
    [InlineData(ReservationStatus.PickedUp)]
    [InlineData(ReservationStatus.Cancelled)]
    [InlineData(ReservationStatus.NoShow)]
    public async Task Cancel_StatusNotReserved_Fails_AndStockIsNotGivenBackTwice(ReservationStatus status)
    {
        using var t = new TestDb();
        await OpenPickupWindowAsync(t);
        var reservationId = await t.AddReservationAsync(status, TestDb.CustomerId);

        var result = await CreateService(t).CancelAsync(reservationId, TestDb.CustomerId);

        Assert.False(result.Succeeded);
        Assert.Equal(status, await StatusAsync(t, reservationId));
        Assert.Equal(4, await StockAsync(t));
    }
}