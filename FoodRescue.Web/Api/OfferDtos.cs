namespace FoodRescue.web.Api
{
    public class PagedResultDto<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public List<T> Items { get; set; } = new();
    }

    public class OfferSummaryDto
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

    public class OfferDetailsDto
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

        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public bool IsSoldOut { get; set; }
        public bool IsExpired { get; set; }
        public bool CanReserve { get; set; }
    }
}