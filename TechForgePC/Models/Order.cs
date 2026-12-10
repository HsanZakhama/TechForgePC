using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechForgePC.Models
{
    public enum OrderStatus
    {
        Pending,
        Preparing,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string OrderNumber { get; set; } = string.Empty; // e.g., ORD-20261210-1234

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [Required, StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(120)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public bool IsPaid { get; set; } = false;
        public bool IncludeAssembly { get; set; } = false;

        [Column(TypeName = "decimal(18,2)")]
        public decimal AssemblyFee { get; set; } = 0m;

        [StringLength(40)]
        public string? PromoCodeUsed { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
