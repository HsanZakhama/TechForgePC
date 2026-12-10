using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Models;
using TechForgePC.ViewModels;

namespace TechForgePC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(
            string? search, int? categoryId, string? brand,
            decimal? minPrice, decimal? maxPrice,
            string? socket, string? memoryType,
            string sortBy = "popular", int page = 1)
        {
            const int pageSize = 8;

            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Specification)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Brand.Contains(search) || p.Description.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(p => p.Brand == brand);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (!string.IsNullOrWhiteSpace(socket))
                query = query.Where(p => p.Specification != null && p.Specification.Socket == socket);

            if (!string.IsNullOrWhiteSpace(memoryType))
                query = query.Where(p => p.Specification != null && p.Specification.MemoryType == memoryType);

            query = sortBy switch
            {
                "price_asc" => query.OrderBy(p => (double)p.Price),
                "price_desc" => query.OrderByDescending(p => (double)p.Price),
                "rating" => query.OrderByDescending(p => p.AverageRating),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.SalesCount)
            };

            int totalItems = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);

            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var vm = new CatalogViewModel
            {
                Products = products,
                Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(),
                Brands = await _db.Products.Select(p => p.Brand).Distinct().OrderBy(b => b).ToListAsync(),
                Sockets = await _db.ProductSpecifications.Where(s => s.Socket != null).Select(s => s.Socket!).Distinct().ToListAsync(),
                MemoryTypes = await _db.ProductSpecifications.Where(s => s.MemoryType != null).Select(s => s.MemoryType!).Distinct().ToListAsync(),
                Search = search,
                CategoryId = categoryId,
                Brand = brand,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Socket = socket,
                MemoryType = memoryType,
                SortBy = sortBy,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Specification)
                .Include(p => p.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var userEmail = User.Identity?.Name;
            bool canReview = false;
            if (!string.IsNullOrEmpty(userId))
            {
                canReview = await _db.Orders.AnyAsync(o =>
                    (o.UserId == userId || (userEmail != null && o.CustomerEmail == userEmail)) &&
                    o.Status != OrderStatus.Cancelled &&
                    o.OrderItems.Any(oi => oi.ProductId == id));
            }
            ViewBag.CanReview = canReview;

            return View(product);
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var userEmail = User.Identity?.Name;
            bool hasPurchased = await _db.Orders.AnyAsync(o =>
                (o.UserId == userId || (userEmail != null && o.CustomerEmail == userEmail)) &&
                o.Status != OrderStatus.Cancelled &&
                o.OrderItems.Any(oi => oi.ProductId == productId));

            if (!hasPurchased)
            {
                TempData["Error"] = "You can only review products you have purchased.";
                return RedirectToAction(nameof(Details), new { id = productId });
            }

            var review = new ProductReview
            {
                ProductId = productId,
                UserId = userId,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment
            };
            _db.ProductReviews.Add(review);

            var product = await _db.Products.Include(p => p.Reviews).FirstOrDefaultAsync(p => p.Id == productId);
            if (product != null)
            {
                product.ReviewCount = product.Reviews.Count + 1;
                product.AverageRating = Math.Round((product.Reviews.Sum(r => r.Rating) + rating) / (double)product.ReviewCount, 1);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = productId });
        }

        [HttpGet]
        public async Task<IActionResult> CompareJson([FromQuery] int[] ids)
        {
            var products = await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Specification)
                .Where(p => ids.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Brand,
                    p.Price,
                    p.ImageUrl,
                    Category = p.Category != null ? p.Category.Name : "",
                    Socket = p.Specification != null ? p.Specification.Socket : "-",
                    MemoryType = p.Specification != null ? p.Specification.MemoryType : "-",
                    WattageTDP = p.Specification != null ? p.Specification.WattageTDP : 0,
                    PerformanceScore = p.Specification != null ? p.Specification.PerformanceScore : 0,
                    MemoryCapacity = p.Specification != null ? p.Specification.MemoryCapacity : "-",
                    ClockSpeed = p.Specification != null ? p.Specification.ClockSpeed : "-"
                })
                .ToListAsync();

            return Json(products);
        }
    }
}
