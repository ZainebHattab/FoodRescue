using FoodRescue.web.Models.Entities;
using FoodRescue.web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FoodRescue.Tests;

public class ReviewServiceTests
{
    private static ReviewService CreateService(TestDb t) =>
        new ReviewService(t.Db, NullLogger<ReviewService>.Instance);

    [Fact]
    public async Task TestDb_CreatesSchemaAndSeedData()
    {
        using var t = new TestDb();

        var id = await t.AddReservationAsync(ReservationStatus.PickedUp, TestDb.CustomerId);

        Assert.True(id > 0);
        Assert.Equal(1, await t.Db.Reservations.CountAsync());
    }

    [Fact]
    public async Task Create_ValidReview_Succeeds_AndStoreIdComesFromTheReservation()
    {
        using var t = new TestDb();
        var reservationId = await t.AddReservationAsync(ReservationStatus.PickedUp, TestDb.CustomerId);

        var result = await CreateService(t).CreateAsync(TestDb.CustomerId, reservationId, 4, "  Great bag  ");

        Assert.True(result.Succeeded);
        var review = await t.Db.Reviews.SingleAsync();
        Assert.Equal(t.StoreId, review.StoreId);
        Assert.Equal(4, review.Rating);
        Assert.Equal("Great bag", review.Comment); // trimmed
    }

    [Fact]
    public async Task Create_ReservationOfAnotherCustomer_Fails()
    {
        using var t = new TestDb();
        var reservationId = await t.AddReservationAsync(ReservationStatus.PickedUp, TestDb.CustomerId);

        var result = await CreateService(t).CreateAsync(TestDb.OtherCustomerId, reservationId, 5, null);

        Assert.False(result.Succeeded);
        Assert.Equal(0, await t.Db.Reviews.CountAsync());
    }

    [Theory]
    [InlineData(ReservationStatus.Reserved)]
    [InlineData(ReservationStatus.Cancelled)]
    [InlineData(ReservationStatus.NoShow)]
    public async Task Create_ReservationNotPickedUp_Fails(ReservationStatus status)
    {
        using var t = new TestDb();
        var reservationId = await t.AddReservationAsync(status, TestDb.CustomerId);

        var result = await CreateService(t).CreateAsync(TestDb.CustomerId, reservationId, 5, null);

        Assert.False(result.Succeeded);
        Assert.Equal(0, await t.Db.Reviews.CountAsync());
    }

    [Fact]
    public async Task Create_SecondReviewOnSameReservation_FailsWithCleanMessage()
    {
        using var t = new TestDb();
        var reservationId = await t.AddReservationAsync(ReservationStatus.PickedUp, TestDb.CustomerId);
        var service = CreateService(t);

        var first = await service.CreateAsync(TestDb.CustomerId, reservationId, 5, null);
        var second = await service.CreateAsync(TestDb.CustomerId, reservationId, 1, null);

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
        Assert.Equal("You have already reviewed this reservation.", second.Error);
        Assert.Equal(1, await t.Db.Reviews.CountAsync());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Create_RatingOutOfRange_Fails(int rating)
    {
        using var t = new TestDb();
        var reservationId = await t.AddReservationAsync(ReservationStatus.PickedUp, TestDb.CustomerId);

        var result = await CreateService(t).CreateAsync(TestDb.CustomerId, reservationId, rating, null);

        Assert.False(result.Succeeded);
        Assert.Equal(0, await t.Db.Reviews.CountAsync());
    }
}