using System.ComponentModel.DataAnnotations;

namespace TechForgePC.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string IconClass { get; set; } = "bi-cpu";

        public int DisplayOrder { get; set; }

        // Navigation property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
