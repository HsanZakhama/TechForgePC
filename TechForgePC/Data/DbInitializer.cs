using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Models;

namespace TechForgePC.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.EnsureCreatedAsync();

            // 1. Seed Roles
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Admin & Customer
            if (await userManager.FindByEmailAsync("admin@techforge.tn") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@techforge.tn",
                    Email = "admin@techforge.tn",
                    EmailConfirmed = true,
                    FullName = "TechForge Admin",
                    Address = "Route de Tunis Km 10",
                    City = "Gabes",
                    PostalCode = "6000",
                    PhoneNumber = "+216 75 000 001"
                };
                var res = await userManager.CreateAsync(admin, "Admin@123!");
                if (res.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (await userManager.FindByEmailAsync("student@isimg.tn") == null)
            {
                var student = new ApplicationUser
                {
                    UserName = "student@isimg.tn",
                    Email = "student@isimg.tn",
                    EmailConfirmed = true,
                    FullName = "Yassine FIGL2",
                    Address = "Campus Universitaire ISIMG",
                    City = "Gabes",
                    PostalCode = "6002",
                    PhoneNumber = "+216 55 123 456"
                };
                var res = await userManager.CreateAsync(student, "Student@123!");
                if (res.Succeeded) await userManager.AddToRoleAsync(student, "Customer");
            }

            // 3. Seed Promo Codes
            if (!await context.PromoCodes.AnyAsync())
            {
                context.PromoCodes.AddRange(
                    new PromoCode { Code = "FIGL10", DiscountPercent = 10, IsActive = true, MinimumOrderAmount = 100m, ExpiryDate = DateTime.UtcNow.AddYears(1) },
                    new PromoCode { Code = "GAMER15", DiscountPercent = 15, IsActive = true, MinimumOrderAmount = 1000m, ExpiryDate = DateTime.UtcNow.AddYears(1) },
                    new PromoCode { Code = "ISIMG20", DiscountPercent = 20, IsActive = true, MinimumOrderAmount = 2500m, ExpiryDate = DateTime.UtcNow.AddMonths(6) }
                );
                await context.SaveChangesAsync();
            }

            // 4. Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "CPUs", Slug = "cpus", Description = "Desktop processors from AMD & Intel", IconClass = "bi-cpu", DisplayOrder = 1 },
                    new Category { Name = "GPUs", Slug = "gpus", Description = "High-performance graphics cards", IconClass = "bi-gpu-card", DisplayOrder = 2 },
                    new Category { Name = "Motherboards", Slug = "motherboards", Description = "AM5, LGA1700 & B760/B650/X670 boards", IconClass = "bi-motherboard", DisplayOrder = 3 },
                    new Category { Name = "RAM", Slug = "ram", Description = "DDR4 & DDR5 high-speed memory kits", IconClass = "bi-memory", DisplayOrder = 4 },
                    new Category { Name = "Storage", Slug = "storage", Description = "PCIe 4.0/5.0 NVMe M.2 SSDs", IconClass = "bi-nvme", DisplayOrder = 5 },
                    new Category { Name = "PSUs", Slug = "psus", Description = "80+ Gold & Platinum modular power supplies", IconClass = "bi-lightning-charge", DisplayOrder = 6 },
                    new Category { Name = "Cases", Slug = "cases", Description = "Airflow & tempered glass PC chassis", IconClass = "bi-pc-display", DisplayOrder = 7 },
                    new Category { Name = "Cooling", Slug = "cooling", Description = "AIO liquid coolers, air towers & thermal paste", IconClass = "bi-fan", DisplayOrder = 8 }
                );
                await context.SaveChangesAsync();
            }

            // 5. Seed Products & Specifications
            if (!await context.Products.AnyAsync())
            {
                var cats = await context.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id);

                var products = new List<Product>
                {
                    // CPUs
                    new Product
                    {
                        Name = "AMD Ryzen 7 7800X3D", Brand = "AMD", CategoryId = cats["cpus"],
                        Price = 1499.00m, OldPrice = 1650.00m, StockQuantity = 8, IsFeatured = true, SalesCount = 42, AverageRating = 4.9, ReviewCount = 18,
                        Description = "The ultimate 8-core, 16-thread gaming processor with 96MB L3 3D V-Cache technology for unmatched 1080p and 1440p frame rates.",
                        ImageUrl = "https://images.unsplash.com/photo-1591799264318-7e6ef8ddb7ea?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "AM5", MemoryType = "DDR5", WattageTDP = 120, PerformanceScore = 95, CoresThreads = "8C / 16T", ClockSpeed = "4.2 - 5.0 GHz", Interface = "PCIe 5.0" }
                    },
                    new Product
                    {
                        Name = "AMD Ryzen 5 7600X", Brand = "AMD", CategoryId = cats["cpus"],
                        Price = 799.00m, StockQuantity = 15, IsFeatured = false, SalesCount = 35, AverageRating = 4.7, ReviewCount = 12,
                        Description = "6-core, 12-thread Zen 4 processor delivering exceptional single-core speed for mid-range gaming rigs.",
                        ImageUrl = "https://images.unsplash.com/photo-1591799264318-7e6ef8ddb7ea?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "AM5", MemoryType = "DDR5", WattageTDP = 105, PerformanceScore = 78, CoresThreads = "6C / 12T", ClockSpeed = "4.7 - 5.3 GHz", Interface = "PCIe 5.0" }
                    },
                    new Product
                    {
                        Name = "Intel Core i9-14900K", Brand = "Intel", CategoryId = cats["cpus"],
                        Price = 1990.00m, OldPrice = 2150.00m, StockQuantity = 3, IsFeatured = true, SalesCount = 19, AverageRating = 4.8, ReviewCount = 9,
                        Description = "Flagship 24-core (8P+16E) hybrid architecture processor built for extreme gaming, rendering, and AI workloads.",
                        ImageUrl = "https://images.unsplash.com/photo-1555617981-dac3880eac6e?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "LGA1700", MemoryType = "DDR5", WattageTDP = 253, PerformanceScore = 98, CoresThreads = "24C / 32T", ClockSpeed = "3.2 - 6.0 GHz", Interface = "PCIe 5.0" }
                    },
                    new Product
                    {
                        Name = "Intel Core i5-14600K", Brand = "Intel", CategoryId = cats["cpus"],
                        Price = 1050.00m, StockQuantity = 12, IsFeatured = false, SalesCount = 27, AverageRating = 4.7, ReviewCount = 14,
                        Description = "14-core (6P+8E) sweet-spot processor supporting both DDR4 and DDR5 platforms.",
                        ImageUrl = "https://images.unsplash.com/photo-1555617981-dac3880eac6e?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "LGA1700", MemoryType = "DDR5", WattageTDP = 181, PerformanceScore = 84, CoresThreads = "14C / 20T", ClockSpeed = "3.5 - 5.3 GHz", Interface = "PCIe 5.0" }
                    },

                    // GPUs
                    new Product
                    {
                        Name = "NVIDIA GeForce RTX 4080 Super 16GB", Brand = "NVIDIA", CategoryId = cats["gpus"],
                        Price = 3890.00m, OldPrice = 4200.00m, StockQuantity = 2, IsFeatured = true, SalesCount = 16, AverageRating = 4.9, ReviewCount = 11,
                        Description = "Ada Lovelace powerhouse with DLSS 3.5 Frame Generation and 16GB GDDR6X for maxed-out 1440p and 4K ray tracing.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 320, PerformanceScore = 96, MemoryCapacity = "16 GB GDDR6X", ClockSpeed = "2550 MHz Boost", Interface = "PCIe 4.0 x16" }
                    },
                    new Product
                    {
                        Name = "NVIDIA GeForce RTX 4070 Super 12GB", Brand = "NVIDIA", CategoryId = cats["gpus"],
                        Price = 2290.00m, StockQuantity = 7, IsFeatured = true, SalesCount = 31, AverageRating = 4.8, ReviewCount = 20,
                        Description = "The 1440p sweet spot with 7168 CUDA cores, ultra-low power draw, and full DLSS 3 support.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 220, PerformanceScore = 85, MemoryCapacity = "12 GB GDDR6X", ClockSpeed = "2475 MHz Boost", Interface = "PCIe 4.0 x16" }
                    },
                    new Product
                    {
                        Name = "AMD Radeon RX 7800 XT 16GB", Brand = "AMD", CategoryId = cats["gpus"],
                        Price = 1890.00m, StockQuantity = 9, IsFeatured = false, SalesCount = 22, AverageRating = 4.6, ReviewCount = 10,
                        Description = "16GB GDDR6 VRAM monster delivering unbeatable rasterization value for 1440p ultra gaming.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 263, PerformanceScore = 82, MemoryCapacity = "16 GB GDDR6", ClockSpeed = "2430 MHz Boost", Interface = "PCIe 4.0 x16" }
                    },

                    // Motherboards
                    new Product
                    {
                        Name = "MSI MAG B650 TOMAHAWK WIFI", Brand = "MSI", CategoryId = cats["motherboards"],
                        Price = 749.00m, StockQuantity = 10, IsFeatured = true, SalesCount = 29, AverageRating = 4.8, ReviewCount = 15,
                        Description = "14+2+1 Duet Rail Power System, Wi-Fi 6E, 2.5G LAN, and triple M.2 slots for AM5 Ryzen 7000/9000 CPUs.",
                        ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "AM5", MemoryType = "DDR5", FormFactor = "ATX", WattageTDP = 35, PerformanceScore = 85, Interface = "PCIe 4.0 / M.2" }
                    },
                    new Product
                    {
                        Name = "ASUS ROG STRIX Z790-F GAMING WIFI", Brand = "ASUS", CategoryId = cats["motherboards"],
                        Price = 1290.00m, StockQuantity = 4, IsFeatured = false, SalesCount = 14, AverageRating = 4.9, ReviewCount = 7,
                        Description = "Premium LGA1700 ATX motherboard with 16+1 power stages, PCIe 5.0 x16 SafeSlot, and AI Overclocking.",
                        ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "LGA1700", MemoryType = "DDR5", FormFactor = "ATX", WattageTDP = 45, PerformanceScore = 92, Interface = "PCIe 5.0" }
                    },
                    new Product
                    {
                        Name = "Gigabyte B760M DS3H DDR4", Brand = "Gigabyte", CategoryId = cats["motherboards"],
                        Price = 420.00m, StockQuantity = 14, IsFeatured = false, SalesCount = 25, AverageRating = 4.5, ReviewCount = 11,
                        Description = "Compact Micro-ATX LGA1700 board with DDR4 support for budget-friendly Intel 13th/14th Gen builds.",
                        ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=600&q=80",
                        Specification = new ProductSpecification { Socket = "LGA1700", MemoryType = "DDR4", FormFactor = "Micro-ATX", WattageTDP = 30, PerformanceScore = 70, Interface = "PCIe 4.0" }
                    },

                    // RAM
                    new Product
                    {
                        Name = "Corsair Vengeance 32GB (2x16GB) DDR5-6000 CL30", Brand = "Corsair", CategoryId = cats["ram"],
                        Price = 449.00m, StockQuantity = 18, IsFeatured = true, SalesCount = 45, AverageRating = 4.9, ReviewCount = 22,
                        Description = "AMD EXPO & Intel XMP 3.0 ready low-latency DDR5 kit, ideal for Ryzen 7000 and Intel 14th Gen.",
                        ImageUrl = "https://images.unsplash.com/photo-1562976540-1502c2145186?w=600&q=80",
                        Specification = new ProductSpecification { MemoryType = "DDR5", WattageTDP = 10, PerformanceScore = 90, MemoryCapacity = "32 GB (2x16GB)", ClockSpeed = "6000 MT/s CL30" }
                    },
                    new Product
                    {
                        Name = "G.Skill Ripjaws V 16GB (2x8GB) DDR4-3200", Brand = "G.Skill", CategoryId = cats["ram"],
                        Price = 169.00m, StockQuantity = 25, IsFeatured = false, SalesCount = 38, AverageRating = 4.6, ReviewCount = 16,
                        Description = "Reliable, high-compatibility DDR4 dual-channel memory kit for value gaming builds.",
                        ImageUrl = "https://images.unsplash.com/photo-1562976540-1502c2145186?w=600&q=80",
                        Specification = new ProductSpecification { MemoryType = "DDR4", WattageTDP = 8, PerformanceScore = 72, MemoryCapacity = "16 GB (2x8GB)", ClockSpeed = "3200 MT/s CL16" }
                    },

                    // Storage
                    new Product
                    {
                        Name = "Samsung 990 PRO 1TB NVMe M.2 SSD", Brand = "Samsung", CategoryId = cats["storage"],
                        Price = 349.00m, StockQuantity = 20, IsFeatured = true, SalesCount = 50, AverageRating = 4.9, ReviewCount = 30,
                        Description = "Blazing-fast PCIe 4.0 NVMe SSD reaching 7,450 MB/s sequential read speeds.",
                        ImageUrl = "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 8, PerformanceScore = 95, MemoryCapacity = "1 TB", Interface = "PCIe 4.0 x4 NVMe" }
                    },
                    new Product
                    {
                        Name = "WD Black SN850X 2TB NVMe M.2 SSD", Brand = "Western Digital", CategoryId = cats["storage"],
                        Price = 599.00m, StockQuantity = 11, IsFeatured = false, SalesCount = 24, AverageRating = 4.8, ReviewCount = 13,
                        Description = "2TB high-capacity PCIe Gen4 SSD engineered for massive game libraries and rapid load times.",
                        ImageUrl = "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 9, PerformanceScore = 94, MemoryCapacity = "2 TB", Interface = "PCIe 4.0 x4 NVMe" }
                    },

                    // PSUs
                    new Product
                    {
                        Name = "Corsair RM850x 850W 80+ Gold Modular", Brand = "Corsair", CategoryId = cats["psus"],
                        Price = 499.00m, StockQuantity = 12, IsFeatured = false, SalesCount = 28, AverageRating = 4.9, ReviewCount = 19,
                        Description = "Fully modular ATX 3.0 power supply with Japanese 105°C capacitors and Zero RPM fan mode.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372634-32705e3bf49c?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 850, FormFactor = "ATX", PerformanceScore = 90, EfficiencyRating = "80+ Gold" }
                    },
                    new Product
                    {
                        Name = "MSI MAG A650BN 650W 80+ Bronze", Brand = "MSI", CategoryId = cats["psus"],
                        Price = 229.00m, StockQuantity = 18, IsFeatured = false, SalesCount = 33, AverageRating = 4.6, ReviewCount = 14,
                        Description = "Dependable 650W power supply with DC-to-DC circuit design for mid-range gaming systems.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372634-32705e3bf49c?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 650, FormFactor = "ATX", PerformanceScore = 75, EfficiencyRating = "80+ Bronze" }
                    },

                    // Cases
                    new Product
                    {
                        Name = "NZXT H5 Flow RGB Mid-Tower", Brand = "NZXT", CategoryId = cats["cases"],
                        Price = 379.00m, StockQuantity = 9, IsFeatured = false, SalesCount = 21, AverageRating = 4.8, ReviewCount = 11,
                        Description = "Perforated front panel, dedicated angled GPU fan, and tempered glass side panel.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372583-49330a15584d?w=600&q=80",
                        Specification = new ProductSpecification { FormFactor = "ATX", SupportedFormFactors = "ATX, Micro-ATX, Mini-ITX", PerformanceScore = 85 }
                    },
                    new Product
                    {
                        Name = "Cooler Master MasterBox Q300L", Brand = "Cooler Master", CategoryId = cats["cases"],
                        Price = 189.00m, StockQuantity = 14, IsFeatured = false, SalesCount = 19, AverageRating = 4.4, ReviewCount = 8,
                        Description = "Compact Micro-ATX & Mini-ITX chassis with magnetic dust filters and flexible I/O.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372583-49330a15584d?w=600&q=80",
                        Specification = new ProductSpecification { FormFactor = "Micro-ATX", SupportedFormFactors = "Micro-ATX, Mini-ITX", PerformanceScore = 70 }
                    },

                    // Cooling & Thermal Paste (for Smart Upsell!)
                    new Product
                    {
                        Name = "Thermalright Peerless Assassin 120 SE", Brand = "Thermalright", CategoryId = cats["cooling"],
                        Price = 159.00m, StockQuantity = 22, IsFeatured = false, SalesCount = 40, AverageRating = 4.9, ReviewCount = 25,
                        Description = "Dual-tower 6-heatpipe air cooler rivaling 240mm AIOs in thermal performance.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 10, PerformanceScore = 88, Socket = "AM5 / LGA1700" }
                    },
                    new Product
                    {
                        Name = "Arctic MX-6 Thermal Paste (4g)", Brand = "Arctic", CategoryId = cats["cooling"],
                        Price = 35.00m, StockQuantity = 50, IsFeatured = false, SalesCount = 65, AverageRating = 4.9, ReviewCount = 40,
                        Description = "Ultimate performance carbon-based thermal compound for CPUs and GPUs.",
                        ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600&q=80",
                        Specification = new ProductSpecification { WattageTDP = 0, PerformanceScore = 95 }
                    }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
