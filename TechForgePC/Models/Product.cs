using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechForgePC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(160)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Brand { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        public int StockQuantity { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; } = "/images/placeholder-part.svg";

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public double AverageRating { get; set; } = 4.5;
        public int ReviewCount { get; set; } = 0;
        public int SalesCount { get; set; } = 0;
        public bool IsFeatured { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductSpecification? Specification { get; set; }
        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<SavedBuildItem> SavedBuildItems { get; set; } = new List<SavedBuildItem>();
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
