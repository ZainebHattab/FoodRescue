using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FoodRescue.web.ViewModels
{
    public class OfferFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a store.")]
        [Display(Name = "Store")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(120, MinimumLength = 3)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Original price must be greater than 0.")]
        [Display(Name = "Original price")]
        public decimal OriginalPrice { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Discounted price must be greater than 0.")]
        [Display(Name = "Discounted price")]
        public decimal DiscountedPrice { get; set; }

        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
        [Display(Name = "Quantity available")]
        public int QuantityAvailable { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Pickup start")]
        public DateTime PickupStart { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Pickup end")]
        public DateTime PickupEnd { get; set; }

        // Optional picture uploaded by the owner (jpg, png, webp, max 2 MB).
        [Display(Name = "Picture")]
        public IFormFile? ImageFile { get; set; }

        // Current picture path, shown on the Edit page only. Filled by the server.
        public string? ExistingImageUrl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DiscountedPrice >= OriginalPrice)
            {
                yield return new ValidationResult(
                    "Discounted price must be lower than the original price.",
                    new[] { nameof(DiscountedPrice) });
            }

            if (PickupEnd <= PickupStart)
            {
                yield return new ValidationResult(
                    "Pickup end must be after pickup start.",
                    new[] { nameof(PickupEnd) });
            }
        }
    }
}