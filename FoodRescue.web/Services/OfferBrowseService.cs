using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services
{
    public interface IOfferBrowseService
    {
        Task<OfferBrowseViewModel> SearchAsync(string? city, int? categoryId, decimal? maxPrice, int page);
        Task<OfferDetailsViewModel?> GetDetailsAsync(int id);
    }

    public class OfferBrowseService : IOfferBrowseService
    {
        private readonly ApplicationDbContext _db;

        public OfferBrowseService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<OfferBrowseViewModel> SearchAsync(string? city, int? categoryId, decimal? maxPrice, int page)
        {
            if (page < 1) page = 1;

            var q = _db.Offers.AsNoTracking()
                .Where(o => o.Status == OfferStatus.Published
                         && o.QuantityAvailable > 0
                         && o.PickupEndUtc > DateTime.UtcNow
                         && o.Store.IsApproved);

            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(o => o.Store.City == city);

            if (categoryId.HasValue)
                q = q.Where(o => o.CategoryId == categoryId.Value);

            if (maxPrice.HasValue)
                q = q.Where(o => o.DiscountedPrice <= maxPrice.Value);

            var vm = new OfferBrowseViewModel
            {
                City = city,
                CategoryId = categoryId,
                MaxPrice = maxPrice,
                Page = page
            };

            vm.TotalCount = await q.CountAsync();

            vm.Items = await q
                .OrderBy(o => o.PickupEndUtc)
                .Skip((page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .Select(o => new OfferCardViewModel
                {
                    Id = o.Id,
                    Title = o.Title,
                    StoreName = o.Store.Name,
                    City = o.Store.City,
                    CategoryName = o.Category.Name,
                    OriginalPrice = o.OriginalPrice,
                    DiscountedPrice = o.DiscountedPrice,
                    QuantityAvailable = o.QuantityAvailable,
                    PickupStartUtc = o.PickupStartUtc,
                    PickupEndUtc = o.PickupEndUtc,
                    ImageUrl = o.ImageUrl
                })
                .ToListAsync();

            vm.Categories = await _db.Categories.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            vm.Cities = await _db.Stores.AsNoTracking()
                .Where(s => s.IsApproved)
                .Select(s => s.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return vm;
        }

        public async Task<OfferDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _db.Offers.AsNoTracking()
                .Where(o => o.Id == id
                         && o.Status == OfferStatus.Published
                         && o.Store.IsApproved)
                .Select(o => new OfferDetailsViewModel
                {
                    Id = o.Id,
                    Title = o.Title,
                    Description = o.Description,
                    CategoryName = o.Category.Name,
                    OriginalPrice = o.OriginalPrice,
                    DiscountedPrice = o.DiscountedPrice,
                    QuantityAvailable = o.QuantityAvailable,
                    PickupStartUtc = o.PickupStartUtc,
                    PickupEndUtc = o.PickupEndUtc,
                    ImageUrl = o.ImageUrl,
                    StoreId = o.StoreId,
                    StoreName = o.Store.Name,
                    StoreDescription = o.Store.Description,
                    City = o.Store.City,
                    Address = o.Store.Address,
                    AverageRating = _db.Reviews
                        .Where(r => r.StoreId == o.StoreId)
                        .Average(r => (double?)r.Rating),
                    ReviewCount = _db.Reviews
                        .Count(r => r.StoreId == o.StoreId)
                })
                .FirstOrDefaultAsync();
        }
    }
}