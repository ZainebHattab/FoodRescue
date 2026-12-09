using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.Api
{
    public class ReserveRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please provide a valid offer id.")]
        public int OfferId { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; } = 1;
    }

    public class ConfirmPickupRequestDto
    {
        [Required(ErrorMessage = "Pickup code is required.")]
        public string PickupCode { get; set; } = "";
    }
}