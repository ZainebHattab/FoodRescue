using FoodRescue.web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Data;

public static class DemoOfferSeeder
{
    // StartHours and EndHours are offsets from "now" (when the seeder first runs).
    private record DemoOffer(
        string StoreName, string Category, string Title, string Description,
        decimal OriginalPrice, decimal DiscountedPrice, int Quantity,
        double StartHours, double EndHours, OfferStatus Status, string ImageUrl);

    private static readonly DemoOffer[] Offers =
    {
        // Boulangerie El Medina (approved)
        new("Boulangerie El Medina", "Bakery", "Panier viennoiseries du soir",
            "Croissants, pains au chocolat et chaussons non vendus aujourd'hui.",
            12.00m, 4.50m, 6, 3, 8, OfferStatus.Published, "/images/demo/bakery-1.jpg"),
        new("Boulangerie El Medina", "Bakery", "Baguettes et pain complet",
            "Lot de 3 baguettes et d'un pain complet.",
            6.00m, 2.50m, 8, 24, 30, OfferStatus.Published, "/images/demo/bakery-2.jpg"),
        new("Boulangerie El Medina", "Bakery", "Assortiment de pâtisseries",
            "Makroud, baklawa et gâteaux du jour. Déjà tout réservé !",
            15.00m, 6.00m, 0, 2, 6, OfferStatus.Published, "/images/demo/bakery-1.jpg"),   // sold out
        new("Boulangerie El Medina", "Bakery", "Croissants d'hier",
            "Offre de la veille, la fenêtre de retrait est terminée.",
            8.00m, 3.00m, 4, -8, -2, OfferStatus.Published, "/images/demo/bakery-2.jpg"),   // expired

        // Primeur du Lac (approved)
        new("Primeur du Lac", "Fruit and vegetables", "Cagette de légumes de saison",
            "Tomates, courgettes, carottes et poivrons, 3 kg environ.",
            10.00m, 4.00m, 10, 4, 10, OfferStatus.Published, "/images/demo/vegetables.jpg"),
        new("Primeur du Lac", "Fruit and vegetables", "Panier de fruits mûrs",
            "Oranges, pommes et bananes très mûres, idéal pour jus et compotes.",
            12.00m, 5.00m, 5, 28, 34, OfferStatus.Published, "/images/demo/fruits.jpg"),
        new("Primeur du Lac", "Groceries", "Lot d'épicerie",
            "Pâtes, conserves et huile d'olive, emballages abîmés.",
            18.00m, 7.00m, 3, 50, 56, OfferStatus.Published, "/images/demo/groceries.jpg"),
        new("Primeur du Lac", "Fruit and vegetables", "Cagette de tomates",
            "Brouillon: offre pas encore publiée.",
            7.00m, 3.00m, 6, 26, 30, OfferStatus.Draft, "/images/demo/vegetables.jpg"),
        new("Primeur du Lac", "Fruit and vegetables", "Panier de bananes",
            "Offre annulée par le magasin.",
            5.00m, 2.00m, 4, 5, 9, OfferStatus.Cancelled, "/images/demo/fruits.jpg"),

        // Café Les Jasmins (pending store: its offers stay Draft)
        new("Café Les Jasmins", "Meals", "Plat du jour et sandwich",
            "Brouillon: le magasin attend l'approbation de l'admin.",
            14.00m, 6.00m, 5, 6, 10, OfferStatus.Draft, "/images/demo/meals.jpg"),
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILogger<ApplicationUser>>();
        var now = DateTime.UtcNow;

        foreach (var o in Offers)
        {
            var store = await db.Set<Store>().FirstOrDefaultAsync(s => s.Name == o.StoreName);
            var category = await db.Set<Category>().FirstOrDefaultAsync(c => c.Name == o.Category);
            if (store is null || category is null)
            {
                logger.LogWarning("Demo offer {Title} skipped: store or category not found.", o.Title);
                continue;
            }

            // Idempotent: the same title in the same store is never created twice.
            var existing = await db.Set<Offer>()
                .FirstOrDefaultAsync(x => x.StoreId == store.Id && x.Title == o.Title);
            if (existing is not null)
            {
                // Offers seeded before the pictures existed get their picture now.
                if (string.IsNullOrWhiteSpace(existing.ImageUrl))
                    existing.ImageUrl = o.ImageUrl;
                continue;
            }

            db.Set<Offer>().Add(new Offer
            {
                StoreId = store.Id,
                CategoryId = category.Id,
                Title = o.Title,
                Description = o.Description,
                OriginalPrice = o.OriginalPrice,
                DiscountedPrice = o.DiscountedPrice,
                QuantityAvailable = o.Quantity,
                PickupStartUtc = now.AddHours(o.StartHours),
                PickupEndUtc = now.AddHours(o.EndHours),
                Status = o.Status,
                ImageUrl = o.ImageUrl
            });
        }

        await db.SaveChangesAsync();
    }
}