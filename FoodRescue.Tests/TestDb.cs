using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.Tests;

// A throwaway SQLite in-memory database with the real ApplicationDbContext.
// One instance = one empty database, deleted when disposed.
public sealed class TestDb : IDisposable
{
    public const string CustomerId = "customer-1";
    public const string OtherCustomerId = "customer-2";
    public const string OwnerId = "owner-1";

    private readonly SqliteConnection _connection;

    public ApplicationDbContext Db { get; }
    public int StoreId { get; private set; }
    public int OfferId { get; private set; }

    public TestDb()
    {
        // The in-memory database lives only as long as this connection stays open.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new ApplicationDbContext(options);
        Db.Database.EnsureCreated(); // builds the schema from the model (no migrations)

        Seed();
    }

    private void Seed()
    {
        Db.Users.AddRange(
            new ApplicationUser { Id = CustomerId, UserName = "customer1@test.local", Email = "customer1@test.local", FullName = "Sara Ben Ali" },
            new ApplicationUser { Id = OtherCustomerId, UserName = "customer2@test.local", Email = "customer2@test.local", FullName = "Ali Trabelsi" },
            new ApplicationUser { Id = OwnerId, UserName = "owner1@test.local", Email = "owner1@test.local", FullName = "Owner One" });

        var category = new Category { Name = "Bakery" };
        var store = new Store
        {
            Name = "Test Bakery",
            City = "Tunis",
            Address = "1 Test Street",
            IsApproved = true,
            OwnerId = OwnerId
        };
        Db.Categories.Add(category);
        Db.Stores.Add(store);
        Db.SaveChanges();

        var offer = new Offer
        {
            StoreId = store.Id,
            CategoryId = category.Id,
            Title = "Test bag",
            OriginalPrice = 10m,
            DiscountedPrice = 4m,
            QuantityAvailable = 5,
            PickupStartUtc = DateTime.UtcNow.AddHours(-2),
            PickupEndUtc = DateTime.UtcNow.AddHours(-1),
            Status = OfferStatus.Published
        };
        Db.Offers.Add(offer);
        Db.SaveChanges();

        StoreId = store.Id;
        OfferId = offer.Id;
    }

    // Adds one reservation on the seeded offer and returns its id.
    public async Task<int> AddReservationAsync(ReservationStatus status, string customerId)
    {
        var reservation = new Reservation
        {
            OfferId = OfferId,
            CustomerId = customerId,
            Quantity = 1,
            PickupCode = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            Status = status,
            CreatedAtUtc = DateTime.UtcNow
        };
        Db.Reservations.Add(reservation);
        await Db.SaveChangesAsync();
        return reservation.Id;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}