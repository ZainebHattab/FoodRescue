using FoodRescue.web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Data;

public static class DemoDataSeeder
{
    // Fixed demo accounts. Emails are not secret; the shared password comes from configuration.
    public static readonly (string Email, string FullName, string City, string Role)[] DemoUsers =
    {
        ("owner1@foodrescue.local",    "Salma Ben Ali",   "Tunis",  "StoreOwner"),
        ("owner2@foodrescue.local",    "Karim Trabelsi",  "Ariana", "StoreOwner"),
        ("customer1@foodrescue.local", "Yasmine Gharbi",  "Tunis",  "Customer"),
        ("customer2@foodrescue.local", "Mehdi Jlassi",    "Ariana", "Customer"),
    };

    // Demo stores: owner email, name, description, city, address, approved or pending.
    private static readonly (string OwnerEmail, string Name, string Description, string City, string Address, bool Approved)[] DemoStores =
    {
        ("owner1@foodrescue.local", "Boulangerie El Medina",
            "Boulangerie artisanale: pain, viennoiseries et pâtisseries du jour.",
            "Tunis", "12 Rue de la Kasbah", true),
        ("owner1@foodrescue.local", "Primeur du Lac",
            "Fruits et légumes frais, invendus du soir à prix réduit.",
            "Tunis", "5 Avenue des Berges du Lac", true),
        ("owner2@foodrescue.local", "Café Les Jasmins",
            "Café-restaurant: plats cuisinés et sandwichs de la journée.",
            "Ariana", "21 Avenue de la République", false),
    };

    public static async Task SeedUsersAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILogger<ApplicationUser>>();

        var password = config["Seed:DemoPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:DemoPassword is missing; demo accounts were not created.");
            return;
        }

        foreach (var (email, fullName, city, role) in DemoUsers)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
                continue; // already there: running the seeder twice changes nothing

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                City = city
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
            else
                logger.LogError("Demo user {Email} creation failed: {Errors}", email,
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    public static async Task SeedStoresAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = services.GetRequiredService<ILogger<ApplicationUser>>();

        foreach (var s in DemoStores)
        {
            var owner = await userManager.FindByEmailAsync(s.OwnerEmail);
            if (owner is null)
            {
                logger.LogWarning("Demo owner {Email} not found; store {Store} skipped.", s.OwnerEmail, s.Name);
                continue;
            }

            // Idempotent: a store with the same name and owner is never created twice.
            var exists = await db.Set<Store>()
                .AnyAsync(x => x.Name == s.Name && x.OwnerId == owner.Id);
            if (exists)
                continue;

            db.Set<Store>().Add(new Store
            {
                Name = s.Name,
                Description = s.Description,
                City = s.City,
                Address = s.Address,
                IsApproved = s.Approved,
                OwnerId = owner.Id
            });
        }

        await db.SaveChangesAsync();
    }
}