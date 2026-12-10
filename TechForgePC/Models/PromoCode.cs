using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechForgePC.Models
{
    public class PromoCode
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string Code { get; set; } = string.Empty;

        [Range(1, 90)]
        public int DiscountPercent { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? ExpiryDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinimumOrderAmount { get; set; } = 0m;
    }
}
