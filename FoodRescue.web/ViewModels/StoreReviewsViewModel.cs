namespace FoodRescue.web.ViewModels
{
    public class ReviewItemViewModel
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string AuthorFullName { get; set; } = "";

        // Computed: first name only, so we do not expose full names publicly
        public string AuthorDisplay
        {
            get
            {
                var first = (AuthorFullName ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                return string.IsNullOrEmpty(first) ? "Customer" : first;
            }
        }
    }

    public class StoreReviewsViewModel
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; } = "";
        public string City { get; set; } = "";
        public string Address { get; set; } = "";

        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public List<ReviewItemViewModel> Reviews { get; set; } = new();
    }
}