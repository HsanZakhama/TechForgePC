using System.ComponentModel.DataAnnotations;
using TechForgePC.Models;

namespace TechForgePC.ViewModels
{
    public class CheckoutViewModel
    {
        [Required, StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        public bool IncludeAssembly { get; set; } = false;
        public string? PromoCode { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AssemblyFee => IncludeAssembly ? 50m : 0m;
        public decimal Total => Math.Max(0, Subtotal - DiscountAmount + AssemblyFee);
        public List<CartItem> CartItems { get; set; } = new();
    }
}
