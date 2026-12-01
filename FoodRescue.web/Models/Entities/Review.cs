using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.Models.Entities;

public class Review
{
    public int Id { get; set; }

    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;

    public int StoreId { get; set; }
    public Store Store { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}