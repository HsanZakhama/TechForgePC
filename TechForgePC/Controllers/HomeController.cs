using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TechForgePC.Data;
using TechForgePC.Models;

namespace TechForgePC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            var featured = await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Specification)
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.SalesCount)
                .Take(8)
                .ToListAsync();
            return View(featured);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
