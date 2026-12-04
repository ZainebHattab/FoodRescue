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

    // Computed, never stored: used by the cancel flow in Step 6.
    public bool CanCancel => Status == ReservationStatus.Reserved && PickupStartUtc > DateTime.UtcNow;
}