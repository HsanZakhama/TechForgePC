using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Models;
using TechForgePC.Services;
using TechForgePC.ViewModels;

namespace TechForgePC.Controllers
{
    public class PCBuilderController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly CompatibilityService _compat;
        private readonly UserManager<ApplicationUser> _userManager;

        public PCBuilderController(ApplicationDbContext db, CompatibilityService compat, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _compat = compat;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Specification)
                .ToListAsync();

            var vm = new PCBuilderViewModel
            {
                CPUs = products.Where(p => p.Category?.Slug == "cpus").ToList(),
                Motherboards = products.Where(p => p.Category?.Slug == "motherboards").ToList(),
                RAMs = products.Where(p => p.Category?.Slug == "ram").ToList(),
                GPUs = products.Where(p => p.Category?.Slug == "gpus").ToList(),
                Storages = products.Where(p => p.Category?.Slug == "storage").ToList(),
                PSUs = products.Where(p => p.Category?.Slug == "psus").ToList(),
                Cases = products.Where(p => p.Category?.Slug == "cases").ToList()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Evaluate(int? cpuId, int? moboId, int? ramId, int? gpuId, int? storageId, int? psuId, int? caseId)
        {
            var ids = new[] { cpuId, moboId, ramId, gpuId, storageId, psuId, caseId }.Where(x => x.HasValue).Select(x => x!.Value).ToList();
            var parts = await _db.Products.Include(p => p.Specification).Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

            Product? Get(int? id) => id.HasValue && parts.TryGetValue(id.Value, out var p) ? p : null;

            var result = _compat.EvaluateBuild(Get(cpuId), Get(moboId), Get(ramId), Get(gpuId), Get(storageId), Get(psuId), Get(caseId));
            decimal total = ids.Where(id => parts.ContainsKey(id)).Sum(id => parts[id].Price);

            return Json(new { result, totalPrice = total });
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> SaveBuild(string? buildName, int? cpuId, int? moboId, int? ramId, int? gpuId, int? storageId, int? psuId, int? caseId)
        {
            var slots = new Dictionary<string, int?>
            {
                ["CPU"] = cpuId,
                ["Motherboard"] = moboId,
                ["RAM"] = ramId,
                ["GPU"] = gpuId,
                ["Storage"] = storageId,
                ["PSU"] = psuId,
                ["Case"] = caseId
            };

            var ids = slots.Values.Where(v => v.HasValue).Select(v => v!.Value).ToList();
            if (ids.Count == 0)
            {
                TempData["Error"] = "Please select at least one component before saving your build.";
                return RedirectToAction(nameof(Index));
            }

            var parts = await _db.Products.Include(p => p.Specification).Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
            Product? Get(int? id) => id.HasValue && parts.TryGetValue(id.Value, out var p) ? p : null;

            var eval = _compat.EvaluateBuild(Get(cpuId), Get(moboId), Get(ramId), Get(gpuId), Get(storageId), Get(psuId), Get(caseId));

            var build = new SavedBuild
            {
                Name = string.IsNullOrWhiteSpace(buildName) ? "Custom Gaming Rig" : buildName,
                ShareCode = Guid.NewGuid().ToString("N")[..8].ToUpper(),
                UserId = _userManager.GetUserId(User),
                TotalWattage = eval.TotalWattage,
                EstimatedBottleneckPercent = eval.BottleneckPercent
            };

            foreach (var kv in slots.Where(kv => kv.Value.HasValue))
            {
                build.Items.Add(new SavedBuildItem { ProductId = kv.Value!.Value, SlotType = kv.Key });
            }

            _db.SavedBuilds.Add(build);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Details), "PCBuilder", new { shareCode = build.ShareCode });
        }

        [HttpGet("/Build/Details/{shareCode}")]
        public async Task<IActionResult> Details(string shareCode)
        {
            var build = await _db.SavedBuilds
                .Include(b => b.User)
                .Include(b => b.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Specification)
                .FirstOrDefaultAsync(b => b.ShareCode == shareCode);

            if (build == null) return NotFound();
            return View(build);
        }

        [HttpPost]
        public async Task<IActionResult> AddBuildToCart(int[] productIds)
        {
            var sid = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sid))
            {
                sid = Guid.NewGuid().ToString("N");
                HttpContext.Session.SetString("CartSessionId", sid);
            }

            foreach (var pid in productIds.Distinct())
            {
                var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.SessionId == sid && c.ProductId == pid);
                if (existing != null) existing.Quantity += 1;
                else _db.CartItems.Add(new CartItem { SessionId = sid, ProductId = pid, Quantity = 1 });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Entire PC build added to your cart!";
            return RedirectToAction("Index", "Cart");
        }
    }
}