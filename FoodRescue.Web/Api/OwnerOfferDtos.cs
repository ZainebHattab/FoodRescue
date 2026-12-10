namespace FoodRescue.web.Api
{
    public class OwnerOfferDto
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; } = "";
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int QuantityAvailable { get; set; }

        // Tunisia local time (UTC+1), same convention as the web form and the future POST/PUT.
        public DateTime PickupStartLocal { get; set; }
        public DateTime PickupEndLocal { get; set; }

        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "";
        public bool IsSoldOut { get; set; }
        public bool IsExpired { get; set; }
    }
}