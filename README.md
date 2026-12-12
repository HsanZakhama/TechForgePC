# TechForge PC — PC Hardware & Components E-Commerce

**ISIMG — 2 FIGL | Module: Les modèles de développement .NET**

TechForge PC is a full-stack **PC Hardware & Components E-Commerce Web Application** built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core (SQLite)**, **ASP.NET Core Identity**, **SignalR**, and **QuestPDF**.

---

## Key Features

### Baseline E-Commerce
- **Product Catalog (`/Products`):** Paginated hardware catalog with multi-criteria filtering (category, brand, price range, socket, DDR4/DDR5 memory type, sort order), detailed spec tables, and verified-buyer-only reviews.
- **Shopping Cart (`/Cart`):** Add, increment/decrement, remove items, apply promo codes (`FIGL10`, `GAMER15`, `ISIMG20`), and smart cooling/thermal paste upsells.
- **Checkout & Ordering (`/Checkout`):** Shipping validation, unique order numbers (`ORD-YYYYMMDD-XXXX`), optional PC Assembly & Stress-Test (`+50 TND`), and downloadable **PDF Invoices with QR codes** (QuestPDF + QRCoder).
- **User Accounts (`/Account`):** Registration, login, role-based authorization (`Admin` / `Customer`), profile editing, and order history.

### PC Engineering & Real-Time Features
- **Interactive PC Builder (`/PCBuilder`):** Step-by-step configurator (`CPU → Motherboard → RAM → GPU → Storage → PSU → Case`) with real-time `CompatibilityService` validation (Socket, DDR4/DDR5, Form Factor, PSU +20% headroom), Bottleneck & FPS Estimator, and shareable builds (`/Build/Details/{shareCode}`).
- **Real-Time SignalR (`StoreHub`):** Live stock badges, admin alerts for new orders and low stock (`Admins` group), and private customer navbar notification bell (`user-{userId}` group) for order status updates (`Pending → Preparing → Shipped → Delivered → Cancelled`).
- **Background Worker (`UnpaidOrderCleanupService`):** Automatically cancels unpaid orders older than 24 hours and restores reserved stock.
- **Admin Dashboard (`/Admin`):** Protected by `[Authorize(Roles = "Admin")]` with **Chart.js** analytics, full product CRUD (create, modal edit, inline stock updates, delete), promo code creation, and order status management (restoring stock on cancellation).
- **UI/UX:** Persistent Dark Mode / "Cyber Gamer" theme toggle and Side-by-Side Spec Comparison Drawer (up to 3 parts).

---

## Getting Started

### Option 1: Visual Studio (Recommended)
1. Open [TechForgePC.slnx](TechForgePC.slnx) in **Visual Studio 2022 / 2026**.
2. Set `TechForgePC` as the **Startup Project**.
3. Press **F5** to build and launch. The SQLite database (`TechForgePC.db`) is created and seeded automatically on first run.

### Option 2: .NET CLI
```powershell
dotnet run --project TechForgePC/TechForgePC.csproj
```

### Running Tests
```powershell
dotnet test TechForgePC.Tests/TechForgePC.Tests.csproj
```

---

## Demo Accounts
- **Admin:** `admin@techforge.tn` / `Admin@123!`
- **Customer:** `student@isimg.tn` / `Student@123!`

---

## Project Structure

```text
projet c#/
├── TechForgePC.slnx               # Visual Studio Solution
├── DOCUMENTATION_FIGL2.md         # UML Class Diagram, ERD & Presentation Outline
├── TechForgePC/                   # Main ASP.NET Core MVC Application
│   ├── Controllers/               # Home, Products, Cart, Checkout, PCBuilder, Account, Admin
│   ├── Data/                      # ApplicationDbContext & DbInitializer (SQLite seeding)
│   ├── Hubs/                      # SignalR StoreHub (live stock & order status)
│   ├── Models/                    # EF Core entities (Product, Order, SavedBuild, etc.)
│   ├── Services/                  # CompatibilityService, PdfInvoiceService, UnpaidOrderCleanupService
│   ├── ViewModels/                # Strongly-typed view models
│   ├── Views/                     # Razor views & shared _Layout
│   └── wwwroot/                   # CSS (Light/Cyber Gamer theme) & static assets
└── TechForgePC.Tests/             # xUnit + Moq + EF Core InMemory test suite
```

---

## Academic Deliverables
- [DOCUMENTATION_FIGL2.md](DOCUMENTATION_FIGL2.md) — UML Class Diagram, Database Schema (ERD), PowerPoint Outline, and Database Setup Guide.
