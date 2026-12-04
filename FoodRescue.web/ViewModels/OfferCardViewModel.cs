namespace FoodRescue.web.ViewModels
{
    public class OfferCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string StoreName { get; set; } = "";
        public string City { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime PickupStartUtc { get; set; }
        public DateTime PickupEndUtc { get; set; }
        public string? ImageUrl { get; set; }
    }
}