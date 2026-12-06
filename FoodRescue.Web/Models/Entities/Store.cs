using System.ComponentModel.DataAnnotations;
using FoodRescue.web.Data;

namespace FoodRescue.web.Models.Entities;

public class Store
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, StringLength(80)]
    public string City { get; set; } = "";

    [Required, StringLength(200)]
    public string Address { get; set; } = "";

    public bool IsApproved { get; set; }

    [Required]
    public string OwnerId { get; set; } = "";
    public ApplicationUser Owner { get; set; } = null!;

    public List<Offer> Offers { get; set; } = new();
}