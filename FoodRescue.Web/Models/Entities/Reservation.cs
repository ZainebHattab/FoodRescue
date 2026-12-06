using System.ComponentModel.DataAnnotations;
using FoodRescue.web.Data;

namespace FoodRescue.web.Models.Entities;

public class Reservation
{
    public int Id { get; set; }

    public int OfferId { get; set; }
    public Offer Offer { get; set; } = null!;

    [Required]
    public string CustomerId { get; set; } = "";
    public ApplicationUser Customer { get; set; } = null!;

    public int Quantity { get; set; }

    [Required, StringLength(12)]
    public string PickupCode { get; set; } = "";

    public ReservationStatus Status { get; set; } = ReservationStatus.Reserved;

    public DateTime CreatedAtUtc { get; set; }

    public Review? Review { get; set; }
}