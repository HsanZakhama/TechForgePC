using TechForgePC.Models;

namespace TechForgePC.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Subtotal => Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
        public string? AppliedPromoCode { get; set; }
        public int DiscountPercent { get; set; }
        public decimal DiscountAmount => Math.Round(Subtotal * DiscountPercent / 100m, 2);
        public decimal Total => Math.Max(0, Subtotal - DiscountAmount);
        public List<Product> UpsellSuggestions { get; set; } = new();
    }
}
