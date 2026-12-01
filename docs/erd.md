# FoodRescue: entity-relationship diagram

```mermaid
erDiagram
    ApplicationUser ||--o{ Store : owns
    ApplicationUser ||--o{ Reservation : makes
    Store ||--o{ Offer : publishes
    Category ||--o{ Offer : classifies
    Offer ||--o{ Reservation : receives
    Reservation ||--o| Review : "may have"
    Store ||--o{ Review : "is rated by"

    ApplicationUser {
        string Id PK
        string FullName
        string City
    }
    Store {
        int Id PK
        string OwnerId FK
        string Name
        string City
        string Address
        bool IsApproved
    }
    Category {
        int Id PK
        string Name
    }
    Offer {
        int Id PK
        int StoreId FK
        int CategoryId FK
        string Title
        decimal OriginalPrice
        decimal DiscountedPrice
        int QuantityAvailable
        datetime PickupStartUtc
        datetime PickupEndUtc
        int Status
    }
    Reservation {
        int Id PK
        int OfferId FK
        string CustomerId FK
        int Quantity
        string PickupCode
        int Status
        datetime CreatedAtUtc
    }
    Review {
        int Id PK
        int ReservationId FK
        int StoreId FK
        int Rating
        string Comment
        datetime CreatedAtUtc
    }
```