using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Hubs;
using TechForgePC.Models;
using TechForgePC.Services;
using TechForgePC.ViewModels;

namespace TechForgePC.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PdfInvoiceService _pdfService;
        private readonly IHubContext<StoreHub> _hub;

        public CheckoutController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            PdfInvoiceService pdfService,
            IHubContext<StoreHub> hub)
        {
            _db = db;
            _userManager = userManager;
            _pdfService = pdfService;
            _hub = hub;
        }

        private string GetSessionId() => HttpContext.Session.GetString("CartSessionId") ?? "";

        public async Task<IActionResult> Index()
        {
            var sid = GetSessionId();
            var items = await _db.CartItems.Include(c => c.Product).Where(c => c.SessionId == sid).ToListAsync();
            if (!items.Any()) return RedirectToAction("Index", "Cart");

            var vm = new CheckoutViewModel
            {
                CartItems = items,
                Subtotal = items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity)
            };

            var promoCode = HttpContext.Session.GetString("PromoCode");
            if (!string.IsNullOrEmpty(promoCode))
            {
                var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Code == promoCode && p.IsActive);
                if (promo != null && vm.Subtotal >= promo.MinimumOrderAmount)
                {
                    vm.PromoCode = promo.Code;
                    vm.DiscountAmount = Math.Round(vm.Subtotal * promo.DiscountPercent / 100m, 2);
                }
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    vm.CustomerName = user.FullName;
                    vm.CustomerEmail = user.Email ?? "";
                    vm.Phone = user.PhoneNumber ?? "";
                    vm.ShippingAddress = user.Address;
                    vm.City = user.City;
                    vm.PostalCode = user.PostalCode;
                }
            }

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel vm)
        {
            var sid = GetSessionId();
            var items = await _db.CartItems.Include(c => c.Product).Where(c => c.SessionId == sid).ToListAsync();
            if (!items.Any()) return RedirectToAction("Index", "Cart");

            if (!ModelState.IsValid)
            {
                vm.CartItems = items;
                vm.Subtotal = items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
                return View("Index", vm);
            }

            decimal subtotal = items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
            decimal discount = 0m;
            var promoCode = HttpContext.Session.GetString("PromoCode");
            if (!string.IsNullOrEmpty(promoCode))
            {
                var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Code == promoCode && p.IsActive);
                if (promo != null && subtotal >= promo.MinimumOrderAmount)
                    discount = Math.Round(subtotal * promo.DiscountPercent / 100m, 2);
            }

            decimal assemblyFee = vm.IncludeAssembly ? 50m : 0m;
            var order = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                UserId = _userManager.GetUserId(User),
                CustomerName = vm.CustomerName,
                CustomerEmail = vm.CustomerEmail,
                Phone = vm.Phone,
                ShippingAddress = vm.ShippingAddress,
                City = vm.City,
                PostalCode = vm.PostalCode,
                IncludeAssembly = vm.IncludeAssembly,
                AssemblyFee = assemblyFee,
                PromoCodeUsed = promoCode,
                DiscountAmount = discount,
                TotalAmount = Math.Max(0, subtotal - discount + assemblyFee),
                IsPaid = true,
                Status = OrderStatus.Pending
            };

            foreach (var item in items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product?.Price ?? 0
                });

                if (item.Product != null)
                {
                    item.Product.StockQuantity = Math.Max(0, item.Product.StockQuantity - item.Quantity);
                    item.Product.SalesCount += item.Quantity;
                    await _hub.Clients.All.SendAsync("ReceiveStockUpdate", item.Product.Id, item.Product.StockQuantity);
                    if (item.Product.StockQuantity <= 3)
                    {
                        await _hub.Clients.Group("Admins").SendAsync("ReceiveLowStockAlert", item.Product.Name, item.Product.StockQuantity);
                    }
                }
            }

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(items);
            HttpContext.Session.Remove("PromoCode");
            await _db.SaveChangesAsync();

            await _hub.Clients.Group("Admins").SendAsync("ReceiveNewOrder", order.OrderNumber, order.CustomerName, order.TotalAmount);

            return RedirectToAction(nameof(Confirmation), new { orderNumber = order.OrderNumber });
        }

        public async Task<IActionResult> Confirmation(string orderNumber)
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
            if (order == null) return NotFound();
            return View(order);
        }

        public async Task<IActionResult> DownloadInvoice(string orderNumber)
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
            if (order == null) return NotFound();

            var pdfBytes = _pdfService.GenerateInvoice(order);
            return File(pdfBytes, "application/pdf", $"TechForgePC-{order.OrderNumber}.pdf");
        }
    }
}
