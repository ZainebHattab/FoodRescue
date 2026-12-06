using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.ViewModels;

public class ReviewFormViewModel
{
    // Posted by the form (hidden field + radio buttons + textarea)
    public int ReservationId { get; set; }

    [Range(1, 5, ErrorMessage = "Please choose a rating between 1 and 5 stars.")]
    [Display(Name = "Rating")]
    public int Rating { get; set; }

    [StringLength(1000, ErrorMessage = "The comment cannot be longer than 1000 characters.")]
    [Display(Name = "Comment (optional)")]
    public string? Comment { get; set; }

    // Display only: filled by the controller, never trusted when posted back
    public string OfferTitle { get; set; } = "";
    public string StoreName { get; set; } = "";
}