using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Models;
using TechForgePC.ViewModels;

namespace TechForgePC.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string GetSessionId()
        {
            var sid = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sid))
            {
                sid = Guid.NewGuid().ToString("N");
                HttpContext.Session.SetString("CartSessionId", sid);
            }
            return sid;
        }

        public async Task<IActionResult> Index()
        {
            var sid = GetSessionId();
            var items = await _db.CartItems
                .Include(c => c.Product).ThenInclude(p => p!.Category)
                .Where(c => c.SessionId == sid)
                .ToListAsync();

            var vm = new CartViewModel { Items = items };

            // Promo code from session
            var promoCode = HttpContext.Session.GetString("PromoCode");
            if (!string.IsNullOrEmpty(promoCode))
            {
                var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Code == promoCode && p.IsActive);
                if (promo != null && vm.Subtotal >= promo.MinimumOrderAmount)
                {
                    vm.AppliedPromoCode = promo.Code;
                    vm.DiscountPercent = promo.DiscountPercent;
                }
            }

            // Smart Upsell: if user has CPU or Motherboard but no Cooling/Thermal Paste, suggest Cooling items
            bool hasCpuOrMobo = items.Any(i => i.Product?.Category?.Slug is "cpus" or "motherboards");
            bool hasCooling = items.Any(i => i.Product?.Category?.Slug == "cooling");
            if (hasCpuOrMobo && !hasCooling)
            {
                vm.UpsellSuggestions = await _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.Category != null && p.Category.Slug == "cooling" && p.StockQuantity > 0)
                    .Take(2)
                    .ToListAsync();
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var sid = GetSessionId();
            var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.SessionId == sid && c.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _db.CartItems.Add(new CartItem { SessionId = sid, ProductId = productId, Quantity = quantity });
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Component added to cart!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int delta)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item != null)
            {
                item.Quantity += delta;
                if (item.Quantity <= 0)
                    _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item != null)
            {
                _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ApplyPromo(string code)
        {
            var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Code == code.Trim().ToUpper() && p.IsActive);
            if (promo != null)
            {
                HttpContext.Session.SetString("PromoCode", promo.Code);
                TempData["Success"] = $"Promo code {promo.Code} applied ({promo.DiscountPercent}% off)!";
            }
            else
            {
                TempData["Error"] = "Invalid or expired promo code.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
