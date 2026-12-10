using TechForgePC.Models;

namespace TechForgePC.ViewModels
{
    public class CatalogViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        public List<string> Sockets { get; set; } = new();
        public List<string> MemoryTypes { get; set; } = new();

        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string? Brand { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Socket { get; set; }
        public string? MemoryType { get; set; }
        public string SortBy { get; set; } = "popular";

        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; }
    }
}
