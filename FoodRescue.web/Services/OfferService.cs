using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services
{
    public class OfferService : IOfferService
    {
        private readonly ApplicationDbContext _db;
        private readonly IImageService _images;

        // Tunisia is UTC+1 all year (no daylight saving time).
        private static readonly TimeSpan TunisOffset = TimeSpan.FromHours(1);

        private static DateTime ToUtc(DateTime local) =>
            DateTime.SpecifyKind(local - TunisOffset, DateTimeKind.Utc);

        private static DateTime ToLocal(DateTime utc) =>
            DateTime.SpecifyKind(utc + TunisOffset, DateTimeKind.Unspecified);

        public OfferService(ApplicationDbContext db, IImageService images)
        {
            _db = db;
            _images = images;
        }

        public async Task<List<Offer>> GetByOwnerAsync(string ownerId)
        {
            return await _db.Offers
                .AsNoTracking()
                .Include(o => o.Store)
                .Include(o => o.Category)
                .Where(o => o.Store.OwnerId == ownerId)
                .OrderByDescending(o => o.PickupEndUtc)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<OfferFormViewModel?> GetForEditAsync(int offerId, string ownerId)
        {
            var o = await _db.Offers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == offerId && x.Store.OwnerId == ownerId);
            if (o == null) return null;

            return new OfferFormViewModel
            {
                Id = o.Id,
                StoreId = o.StoreId,
                CategoryId = o.CategoryId,
                Title = o.Title,
                Description = o.Description,
                OriginalPrice = o.OriginalPrice,
                DiscountedPrice = o.DiscountedPrice,
                QuantityAvailable = o.QuantityAvailable,
                PickupStart = ToLocal(o.PickupStartUtc),
                PickupEnd = ToLocal(o.PickupEndUtc),
                ExistingImageUrl = o.ImageUrl
            };
        }

        public async Task<(bool Success, string? Error)> CreateAsync(string ownerId, OfferFormViewModel model)
        {
            var storeIsOwners = await _db.Stores
                .AnyAsync(s => s.Id == model.StoreId && s.OwnerId == ownerId);
            if (!storeIsOwners) return (false, "This store does not belong to you.");

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId);
            if (!categoryExists) return (false, "Unknown category.");

            string? imageUrl = null;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var (ok, error, url) = await _images.SaveAsync(model.ImageFile);
                if (!ok) return (false, error);
                imageUrl = url;
            }

            var offer = new Offer
            {
                StoreId = model.StoreId,
                CategoryId = model.CategoryId,
                Title = model.Title,
                Description = model.Description,
                OriginalPrice = model.OriginalPrice,
                DiscountedPrice = model.DiscountedPrice,
                QuantityAvailable = model.QuantityAvailable,
                PickupStartUtc = ToUtc(model.PickupStart),
                PickupEndUtc = ToUtc(model.PickupEnd),
                ImageUrl = imageUrl,
                Status = OfferStatus.Draft
            };
            _db.Offers.Add(offer);
            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(string ownerId, OfferFormViewModel model)
        {
            var offer = await _db.Offers
                .FirstOrDefaultAsync(o => o.Id == model.Id && o.Store.OwnerId == ownerId);
            if (offer == null) return (false, "Offer not found.");
            if (offer.Status == OfferStatus.Cancelled)
                return (false, "A cancelled offer cannot be edited.");

            var storeIsOwners = await _db.Stores
                .AnyAsync(s => s.Id == model.StoreId && s.OwnerId == ownerId);
            if (!storeIsOwners) return (false, "This store does not belong to you.");

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId);
            if (!categoryExists) return (false, "Unknown category.");

            string? oldImageUrl = null;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var (ok, error, url) = await _images.SaveAsync(model.ImageFile);
                if (!ok) return (false, error);
                oldImageUrl = offer.ImageUrl;
                offer.ImageUrl = url;
            }

            offer.StoreId = model.StoreId;
            offer.CategoryId = model.CategoryId;
            offer.Title = model.Title;
            offer.Description = model.Description;
            offer.OriginalPrice = model.OriginalPrice;
            offer.DiscountedPrice = model.DiscountedPrice;
            offer.QuantityAvailable = model.QuantityAvailable;
            offer.PickupStartUtc = ToUtc(model.PickupStart);
            offer.PickupEndUtc = ToUtc(model.PickupEnd);

            await _db.SaveChangesAsync();

            // Delete the replaced picture only after the database save succeeded.
            _images.Delete(oldImageUrl);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> PublishAsync(int offerId, string ownerId)
        {
            var offer = await _db.Offers
                .Include(o => o.Store)
                .FirstOrDefaultAsync(o => o.Id == offerId && o.Store.OwnerId == ownerId);
            if (offer == null) return (false, "Offer not found.");

            if (!offer.Store.IsApproved)
                return (false, "Your store must be approved by an admin before you can publish offers.");
            if (offer.Status == OfferStatus.Cancelled)
                return (false, "A cancelled offer cannot be published.");
            if (offer.PickupEndUtc <= DateTime.UtcNow)
                return (false, "The pickup window is already over.");

            offer.Status = OfferStatus.Published;
            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<bool> CancelAsync(int offerId, string ownerId)
        {
            var offer = await _db.Offers
                .FirstOrDefaultAsync(o => o.Id == offerId && o.Store.OwnerId == ownerId);
            if (offer == null) return false;

            offer.Status = OfferStatus.Cancelled;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}