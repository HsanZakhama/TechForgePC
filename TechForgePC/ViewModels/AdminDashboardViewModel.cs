using TechForgePC.Models;

namespace TechForgePC.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int LowStockCount { get; set; }

        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Order> RecentOrders { get; set; } = new();
        public List<PromoCode> PromoCodes { get; set; } = new();

        // Chart.js data
        public List<string> TopProductNames { get; set; } = new();
        public List<int> TopProductSales { get; set; } = new();
        public List<string> MonthLabels { get; set; } = new();
        public List<decimal> MonthlyRevenue { get; set; } = new();
    }
}
