namespace FoodRescue.web.ViewModels
{
    public class OfferDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string CategoryName { get; set; } = "";
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime PickupStartUtc { get; set; }
        public DateTime PickupEndUtc { get; set; }
        public string? ImageUrl { get; set; }

        public int StoreId { get; set; }
        public string StoreName { get; set; } = "";
        public string? StoreDescription { get; set; }
        public string City { get; set; } = "";
        public string Address { get; set; } = "";

        // Store rating: null means "no review yet" (never shown as 0 stars)
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // Computed, never stored (see the guide's design decision)
        public bool IsSoldOut => QuantityAvailable <= 0;
        public bool IsExpired => PickupEndUtc < DateTime.UtcNow;
        public bool CanReserve => !IsSoldOut && !IsExpired;
    }
}