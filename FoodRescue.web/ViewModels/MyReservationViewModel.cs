using FoodRescue.web.Models.Entities;

namespace FoodRescue.web.ViewModels;

public class MyReservationViewModel
{
    public int Id { get; set; }
    public int OfferId { get; set; }
    public string OfferTitle { get; set; } = "";
    public string StoreName { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string PickupCode { get; set; } = "";
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime PickupStartUtc { get; set; }
    public DateTime PickupEndUtc { get; set; }

    // Filled from the database (does a Review row exist for this reservation?)
    public bool HasReview { get; set; }

    // Computed, never stored: used by the cancel flow.
    public bool CanCancel => Status == ReservationStatus.Reserved && PickupStartUtc > DateTime.UtcNow;

    // Computed, never stored: the "Leave a review" button appears only when this is true.
    public bool CanReview => Status == ReservationStatus.PickedUp && !HasReview;
}