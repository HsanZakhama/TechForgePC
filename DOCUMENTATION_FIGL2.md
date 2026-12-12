# TechForge PC — Academic Deliverables (ISIMG 2 FIGL)

This document contains the **UML Class Diagram**, **Database Schema (ERD)**, **PowerPoint Presentation Outline**, and **Database Setup Guide** required for the *Projet ASP.NET Core MVC* defense.

---

## 1. UML Class Diagram (Diagramme de Classe)

```mermaid
classDiagram
    class ApplicationUser {
        +string Id
        +string FullName
        +string Email
        +string Address
        +string City
        +string PostalCode
        +DateTime CreatedAt
    }

    class Category {
        +int Id
        +string Name
        +string Slug
        +string Description
        +string IconClass
        +int DisplayOrder
    }

    class Product {
        +int Id
        +string Name
        +string Brand
        +string Description
        +decimal Price
        +decimal? OldPrice
        +int StockQuantity
        +string ImageUrl
        +double AverageRating
        +int SalesCount
        +bool IsFeatured
    }

    class ProductSpecification {
        +int Id
        +string? Socket
        +string? MemoryType
        +string? FormFactor
        +int WattageTDP
        +int PerformanceScore
        +string? CoresThreads
        +string? ClockSpeed
        +string? MemoryCapacity
        +string? SupportedFormFactors
    }

    class CartItem {
        +int Id
        +string SessionId
        +int Quantity
        +DateTime AddedAt
    }

    class Order {
        +int Id
        +string OrderNumber
        +string CustomerName
        +string CustomerEmail
        +string ShippingAddress
        +OrderStatus Status
        +bool IsPaid
        +bool IncludeAssembly
        +decimal AssemblyFee
        +decimal DiscountAmount
        +decimal TotalAmount
        +DateTime CreatedAt
    }

    class OrderItem {
        +int Id
        +int Quantity
        +decimal UnitPrice
    }

    class SavedBuild {
        +int Id
        +string Name
        +string ShareCode
        +int TotalWattage
        +double EstimatedBottleneckPercent
        +DateTime CreatedAt
    }

    class SavedBuildItem {
        +int Id
        +string SlotType
    }

    class ProductReview {
        +int Id
        +int Rating
        +string Comment
        +DateTime CreatedAt
    }

    class PromoCode {
        +int Id
        +string Code
        +int DiscountPercent
        +bool IsActive
        +decimal MinimumOrderAmount
        +DateTime? ExpiryDate
    }

    Category "1" --> "0..*" Product : contains
    Product "1" --> "1" ProductSpecification : has
    Product "1" --> "0..*" ProductReview : receives
    ApplicationUser "1" --> "0..*" ProductReview : writes
    ApplicationUser "1" --> "0..*" Order : places
    Order "1" --> "1..*" OrderItem : includes
    Product "1" --> "0..*" OrderItem : ordered in
    ApplicationUser "1" --> "0..*" SavedBuild : creates
    SavedBuild "1" --> "1..*" SavedBuildItem : contains
    Product "1" --> "0..*" SavedBuildItem : used in
    Product "1" --> "0..*" CartItem : added to
```

---

## 2. Database Schema / ERD (Schéma de la Base de Données)

```mermaid
erDiagram
    AspNetUsers ||--o{ Orders : places
    AspNetUsers ||--o{ SavedBuilds : owns
    AspNetUsers ||--o{ ProductReviews : writes
    AspNetUsers ||--o{ WishlistItems : saves

    Categories ||--o{ Products : classifies
    Products ||--|| ProductSpecifications : has_specs
    Products ||--o{ OrderItems : referenced_in
    Products ||--o{ CartItems : in_cart
    Products ||--o{ SavedBuildItems : in_build
    Products ||--o{ ProductReviews : reviewed_by

    Orders ||--|{ OrderItems : contains
    SavedBuilds ||--|{ SavedBuildItems : contains

    Categories {
        int Id PK
        string Name
        string Slug UK
    }
    Products {
        int Id PK
        int CategoryId FK
        string Name
        string Brand
        decimal Price
        int StockQuantity
    }
    ProductSpecifications {
        int Id PK
        int ProductId FK
        string Socket
        string MemoryType
        string FormFactor
        int WattageTDP
        int PerformanceScore
    }
    Orders {
        int Id PK
        string OrderNumber UK
        string UserId FK
        decimal TotalAmount
        int Status
        bool IncludeAssembly
    }
    OrderItems {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
```

---

## 3. PowerPoint Presentation Outline (Plan de Présentation)

1. **Title Slide:** TechForge PC — E-Commerce & PC Builder (ISIMG 2 FIGL, ASP.NET Core MVC)
2. **Project Objectives:** Baseline E-Commerce requirements + PC Hardware domain features.
3. **Architecture & Tech Stack:** ASP.NET Core MVC, Entity Framework Core, ASP.NET Core Identity, SignalR, QuestPDF, Chart.js.
4. **Database & UML:** Show the Class Diagram & ERD above.
5. **Live Demo / Screenshots:**
   - Catalog with multi-criteria filtering & pagination
   - Interactive PC Builder (compatibility engine + bottleneck/FPS estimator)
   - Smart Cart (upsell + `FIGL10` promo code) & Checkout (`+50 TND` assembly + QuestPDF QR invoice)
   - Admin Dashboard (Chart.js analytics + SignalR live order status updates)
6. **Conclusion & Future Work.**
