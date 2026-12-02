using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.ViewModels
{
    public class StoreFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Store name is required.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Store name")]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(80)]
        public string City { get; set; } = "";

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200)]
        public string Address { get; set; } = "";
    }
}