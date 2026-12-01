using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Models.Entities;

public class Offer
{
    public int Id { get; set; }

    public int StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Precision(18, 2)]
    public decimal OriginalPrice { get; set; }

    [Precision(18, 2)]
    public decimal DiscountedPrice { get; set; }

    public int QuantityAvailable { get; set; }

    public DateTime PickupStartUtc { get; set; }
    public DateTime PickupEndUtc { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public OfferStatus Status { get; set; } = OfferStatus.Draft;

    public List<Reservation> Reservations { get; set; } = new();
}