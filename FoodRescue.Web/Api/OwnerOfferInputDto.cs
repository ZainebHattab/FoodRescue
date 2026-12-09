namespace FoodRescue.web.Api
{
    // Body for POST and PUT. Validation rules live in OfferFormViewModel,
    // so the web form and the API enforce exactly the same rules.
    public class OwnerOfferInputDto
    {
        public int StoreId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int QuantityAvailable { get; set; }

        // Tunisia local time (UTC+1), same as the web form.
        public DateTime PickupStartLocal { get; set; }
        public DateTime PickupEndLocal { get; set; }

        // Plain text path or URL (no upload through the API).
        public string? ImageUrl { get; set; }
    }
}