using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodRescue.web.ViewModels
{
    public class OfferBrowseViewModel
    {
        // Filters (they come from the query string)
        public string? City { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MaxPrice { get; set; }
        public int Page { get; set; } = 1;

        // Paging
        public int PageSize { get; set; } = 9;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;

        // Results and dropdown data
        public List<OfferCardViewModel> Items { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
        public List<string> Cities { get; set; } = new();
    }
}