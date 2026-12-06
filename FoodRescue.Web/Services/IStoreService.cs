using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;

namespace FoodRescue.web.Services
{
    public interface IStoreService
    {
        // Owner side
        Task<List<Store>> GetByOwnerAsync(string ownerId);
        Task<StoreFormViewModel?> GetForEditAsync(int storeId, string ownerId);
        Task<int> CreateAsync(string ownerId, StoreFormViewModel model);
        Task<bool> UpdateAsync(string ownerId, StoreFormViewModel model);

        // Admin side
        Task<List<Store>> GetPendingAsync();
        Task<bool> ApproveAsync(int storeId);
    }
}