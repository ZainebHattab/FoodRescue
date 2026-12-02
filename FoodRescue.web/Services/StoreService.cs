using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services
{
    public class StoreService : IStoreService
    {
        private readonly ApplicationDbContext _db;

        public StoreService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Store>> GetByOwnerAsync(string ownerId)
        {
            return await _db.Stores
                .AsNoTracking()
                .Where(s => s.OwnerId == ownerId)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<StoreFormViewModel?> GetForEditAsync(int storeId, string ownerId)
        {
            return await _db.Stores
                .AsNoTracking()
                .Where(s => s.Id == storeId && s.OwnerId == ownerId)
                .Select(s => new StoreFormViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    City = s.City,
                    Address = s.Address
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> CreateAsync(string ownerId, StoreFormViewModel model)
        {
            var store = new Store
            {
                Name = model.Name,
                Description = model.Description,
                City = model.City,
                Address = model.Address,
                OwnerId = ownerId,
                IsApproved = false
            };
            _db.Stores.Add(store);
            await _db.SaveChangesAsync();
            return store.Id;
        }

        public async Task<bool> UpdateAsync(string ownerId, StoreFormViewModel model)
        {
            var store = await _db.Stores
                .FirstOrDefaultAsync(s => s.Id == model.Id && s.OwnerId == ownerId);
            if (store == null) return false;

            store.Name = model.Name;
            store.Description = model.Description;
            store.City = model.City;
            store.Address = model.Address;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<Store>> GetPendingAsync()
        {
            return await _db.Stores
                .AsNoTracking()
                .Where(s => !s.IsApproved)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<bool> ApproveAsync(int storeId)
        {
            var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == storeId);
            if (store == null) return false;

            store.IsApproved = true;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}