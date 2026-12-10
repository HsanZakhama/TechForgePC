using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechForgePC.Models;

namespace TechForgePC.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<SavedBuild> SavedBuilds => Set<SavedBuild>();
        public DbSet<SavedBuildItem> SavedBuildItems => Set<SavedBuildItem>();
        public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
        public DbSet<PromoCode> PromoCodes => Set<PromoCode>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            builder.Entity<Product>()
                .HasOne(p => p.Specification)
                .WithOne(s => s.Product)
                .HasForeignKey<ProductSpecification>(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            builder.Entity<SavedBuild>()
                .HasIndex(b => b.ShareCode)
                .IsUnique();

            builder.Entity<PromoCode>()
                .HasIndex(p => p.Code)
                .IsUnique();
        }
    }
}
