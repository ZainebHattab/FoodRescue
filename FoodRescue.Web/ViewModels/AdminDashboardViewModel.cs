namespace FoodRescue.web.ViewModels;

public class AdminDashboardViewModel
{
    // Cartes : utilisateurs
    public Dictionary<string, int> UsersByRole { get; set; } = new();
    public int TotalUsers { get; set; }

    // Cartes : magasins
    public int ApprovedStores { get; set; }
    public int PendingStores { get; set; }

    // Cartes : offres et réservations par statut (nom du statut -> nombre)
    public Dictionary<string, int> OffersByStatus { get; set; } = new();
    public Dictionary<string, int> ReservationsByStatus { get; set; } = new();

    // Carte : bags rescued (somme des Quantity des réservations PickedUp)
    public int BagsRescued { get; set; }

    // Carte : avis (null s'il n'y a aucun avis)
    public int ReviewCount { get; set; }
    public double? AverageRating { get; set; }

    // Tableaux
    public List<TopStoreRowViewModel> TopStores { get; set; } = new();
    public List<LatestReservationRowViewModel> LatestReservations { get; set; } = new();
}

public class TopStoreRowViewModel
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = "";
    public string City { get; set; } = "";
    public int BagsRescued { get; set; }
}

public class LatestReservationRowViewModel
{
    public int ReservationId { get; set; }
    public string OfferTitle { get; set; } = "";
    public string StoreName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public int Quantity { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
}