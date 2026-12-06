using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;

namespace FoodRescue.web.Services
{
    public interface IOfferService
    {
        // Lists and dropdown data
        Task<List<Offer>> GetByOwnerAsync(string ownerId);
        Task<List<Category>> GetCategoriesAsync();

        // Edit form
        Task<OfferFormViewModel?> GetForEditAsync(int offerId, string ownerId);

        // Create / update (the store must belong to the owner)
        Task<(bool Success, string? Error)> CreateAsync(string ownerId, OfferFormViewModel model);
        Task<(bool Success, string? Error)> UpdateAsync(string ownerId, OfferFormViewModel model);

        // Status changes
        Task<(bool Success, string? Error)> PublishAsync(int offerId, string ownerId);
        Task<bool> CancelAsync(int offerId, string ownerId);
    }
}