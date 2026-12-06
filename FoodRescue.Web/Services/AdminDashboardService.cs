using FoodRescue.web.Data;
using FoodRescue.web.Models.Entities;
using FoodRescue.web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.web.Services;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetAsync();
}

public class AdminDashboardService : IAdminDashboardService
{
    private readonly ApplicationDbContext _db;

    public AdminDashboardService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardViewModel> GetAsync()
    {
        var vm = new AdminDashboardViewModel();

        // 1. Utilisateurs : total + par rôle (jointure UserRoles/Roles puis GROUP BY)
        vm.TotalUsers = await _db.Users.AsNoTracking().CountAsync();

        var roleRows = await (
            from ur in _db.UserRoles.AsNoTracking()
            join r in _db.Roles.AsNoTracking() on ur.RoleId equals r.Id
            group r by r.Name into g
            select new { Role = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var roleName in new[] { "Customer", "StoreOwner", "Admin" })
        {
            vm.UsersByRole[roleName] = roleRows
                .Where(x => x.Role == roleName)
                .Select(x => x.Count)
                .FirstOrDefault();
        }

        // 2. Magasins : approuvés / en attente (GROUP BY IsApproved)
        var storeRows = await _db.Stores.AsNoTracking()
            .GroupBy(s => s.IsApproved)
            .Select(g => new { IsApproved = g.Key, Count = g.Count() })
            .ToListAsync();

        vm.ApprovedStores = storeRows.Where(x => x.IsApproved).Select(x => x.Count).FirstOrDefault();
        vm.PendingStores = storeRows.Where(x => !x.IsApproved).Select(x => x.Count).FirstOrDefault();

        // 3. Offres par statut (GROUP BY Status), complété à 0
        var offerRows = await _db.Offers.AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var status in Enum.GetValues<OfferStatus>())
        {
            vm.OffersByStatus[status.ToString()] = offerRows
                .Where(x => x.Status == status)
                .Select(x => x.Count)
                .FirstOrDefault();
        }

        // 4. Réservations par statut (GROUP BY Status), complété à 0
        var reservationRows = await _db.Reservations.AsNoTracking()
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var status in Enum.GetValues<ReservationStatus>())
        {
            vm.ReservationsByStatus[status.ToString()] = reservationRows
                .Where(x => x.Status == status)
                .Select(x => x.Count)
                .FirstOrDefault();
        }

        // 5. Bags rescued : SUM(Quantity) des réservations PickedUp
        // (int?) : une somme sur 0 ligne donne null au lieu d'une exception
        vm.BagsRescued = await _db.Reservations.AsNoTracking()
            .Where(r => r.Status == ReservationStatus.PickedUp)
            .SumAsync(r => (int?)r.Quantity) ?? 0;

        // 6. Avis : nombre + moyenne globale (null s'il n'y a aucun avis)
        vm.ReviewCount = await _db.Reviews.AsNoTracking().CountAsync();
        vm.AverageRating = await _db.Reviews.AsNoTracking()
            .AverageAsync(r => (double?)r.Rating);

        // Tableau A : top 5 des magasins par bags récupérés
        vm.TopStores = await _db.Reservations.AsNoTracking()
            .Where(r => r.Status == ReservationStatus.PickedUp)
            .GroupBy(r => new { r.Offer.StoreId, r.Offer.Store.Name, r.Offer.Store.City })
            .Select(g => new TopStoreRowViewModel
            {
                StoreId = g.Key.StoreId,
                StoreName = g.Key.Name,
                City = g.Key.City,
                BagsRescued = g.Sum(r => r.Quantity)
            })
            .OrderByDescending(x => x.BagsRescued)
            .ThenBy(x => x.StoreName)
            .Take(5)
            .ToListAsync();

        // Tableau B : 10 dernières réservations
        var latest = await _db.Reservations.AsNoTracking()
            .OrderByDescending(r => r.CreatedAtUtc)
            .ThenByDescending(r => r.Id)
            .Take(10)
            .Select(r => new
            {
                r.Id,
                OfferTitle = r.Offer.Title,
                StoreName = r.Offer.Store.Name,
                FullName = r.Customer.FullName,
                Email = r.Customer.Email,
                r.Quantity,
                r.Status,
                r.CreatedAtUtc
            })
            .ToListAsync();

        // Le nom du client (FullName, sinon e-mail) et le texte du statut sont préparés en C#
        vm.LatestReservations = latest.Select(x => new LatestReservationRowViewModel
        {
            ReservationId = x.Id,
            OfferTitle = x.OfferTitle,
            StoreName = x.StoreName,
            CustomerName = !string.IsNullOrWhiteSpace(x.FullName) ? x.FullName : (x.Email ?? ""),
            Quantity = x.Quantity,
            Status = x.Status.ToString(),
            CreatedAtUtc = x.CreatedAtUtc
        }).ToList();

        return vm;
    }
}