using FoodRescue.web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Data;

public static class CategorySeeder
{
    private static readonly string[] Names =
    {
        "Bakery",
        "Meals",
        "Groceries",
        "Fruit and vegetables"
    };

    public static async Task SeedAsync(ApplicationDbContext db)
    {
        var existing = await db.Categories
            .Select(c => c.Name)
            .ToListAsync();

        var missing = Names.Where(n => !existing.Contains(n));

        foreach (var name in missing)
        {
            db.Categories.Add(new Category { Name = name });
        }

        await db.SaveChangesAsync();
    }
}