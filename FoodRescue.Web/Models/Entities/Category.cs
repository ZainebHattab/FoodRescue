using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.Models.Entities;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    public List<Offer> Offers { get; set; } = new();
}