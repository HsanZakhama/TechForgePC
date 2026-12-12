using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Hubs;
using TechForgePC.Models;
using TechForgePC.ViewModels;

namespace TechForgePC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<StoreHub> _hub;

        public AdminController(ApplicationDbContext db, IHubContext<StoreHub> hub)
        {
            _db = db;
            _hub = hub;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.Include(p => p.Category).Include(p => p.Specification).ToListAsync();
            var orders = await _db.Orders.Include(o => o.OrderItems).OrderByDescending(o => o.CreatedAt).ToListAsync();

            var topProducts = products.OrderByDescending(p => p.SalesCount).Take(5).ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalProducts = products.Count,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount),
                LowStockCount = products.Count(p => p.StockQuantity <= 3),
                Products = products,
                Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(),
                RecentOrders = orders.Take(20).ToList(),
                PromoCodes = await _db.PromoCodes.ToListAsync(),
                TopProductNames = topProducts.Select(p => p.Name).ToList(),
                TopProductSales = topProducts.Select(p => p.SalesCount).ToList(),
                MonthLabels = new List<string> { "Aug", "Sep", "Oct", "Nov", "Dec" },
                MonthlyRevenue = new List<decimal> { 12400, 18900, 22300, 27500, orders.Sum(o => o.TotalAmount) + 15000 }
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = await _db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == orderId);
            if (order != null)
            {
                if (order.Status != OrderStatus.Cancelled && status == OrderStatus.Cancelled)
                {
                    foreach (var item in order.OrderItems)
                    {
                        var product = await _db.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += item.Quantity;
                            await _hub.Clients.All.SendAsync("ReceiveStockUpdate", product.Id, product.StockQuantity);
                        }
                    }
                }

                order.Status = status;
                await _db.SaveChangesAsync();

                if (!string.IsNullOrEmpty(order.UserId))
                {
                    await _hub.Clients.Group($"user-{order.UserId}").SendAsync("ReceiveOrderStatusUpdate", order.OrderNumber, status.ToString());
                }

                TempData["Success"] = $"Order {order.OrderNumber} updated to {status}.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(string name, string brand, int categoryId, decimal price, int stockQuantity, string description, string? socket, string? memoryType, int wattageTdp, int performanceScore)
        {
            var product = new Product
            {
                Name = name,
                Brand = brand,
                CategoryId = categoryId,
                Price = price,
                StockQuantity = stockQuantity,
                Description = description,
                Specification = new ProductSpecification
                {
                    Socket = socket,
                    MemoryType = memoryType,
                    WattageTDP = wattageTdp,
                    PerformanceScore = performanceScore
                }
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Product '{name}' created.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(
            int id,
            string name,
            string brand,
            int categoryId,
            decimal price,
            int stockQuantity,
            string? description,
            string? socket,
            string? memoryType,
            int wattageTdp,
            int performanceScore)
        {
            var product = await _db.Products
                .Include(p => p.Specification)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            product.Name = name;
            product.Brand = brand;
            product.CategoryId = categoryId;
            product.Price = price;
            product.StockQuantity = Math.Max(0, stockQuantity);
            product.Description = description ?? "";

            if (product.Specification == null)
            {
                product.Specification = new ProductSpecification();
            }

            product.Specification.Socket = socket;
            product.Specification.MemoryType = memoryType;
            product.Specification.WattageTDP = wattageTdp;
            product.Specification.PerformanceScore = performanceScore;

            await _db.SaveChangesAsync();
            await _hub.Clients.All.SendAsync("ReceiveStockUpdate", product.Id, product.StockQuantity);

            TempData["Success"] = $"Product '{product.Name}' updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int productId, int stockQuantity)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product != null)
            {
                product.StockQuantity = Math.Max(0, stockQuantity);
                await _db.SaveChangesAsync();
                await _hub.Clients.All.SendAsync("ReceiveStockUpdate", product.Id, product.StockQuantity);
                TempData["Success"] = $"Stock for '{product.Name}' updated to {product.StockQuantity}.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Product deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CreatePromoCode(string code, int discountPercent, decimal minOrder)
        {
            _db.PromoCodes.Add(new PromoCode
            {
                Code = code.Trim().ToUpper(),
                DiscountPercent = discountPercent,
                MinimumOrderAmount = minOrder,
                IsActive = true,
                ExpiryDate = DateTime.UtcNow.AddMonths(6)
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Promo code {code.ToUpper()} created.";
            return RedirectToAction(nameof(Index));
        }
    }
}
