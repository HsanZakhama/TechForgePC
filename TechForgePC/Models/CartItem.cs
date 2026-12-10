namespace TechForgePC.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string SessionId { get; set; } = string.Empty;

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; } = 1;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
