using System.ComponentModel.DataAnnotations;

namespace TechForgePC.Models
{
    public class SavedBuild
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "Custom PC Build";

        [Required, StringLength(20)]
        public string ShareCode { get; set; } = string.Empty;

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int TotalWattage { get; set; }
        public double EstimatedBottleneckPercent { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SavedBuildItem> Items { get; set; } = new List<SavedBuildItem>();
    }
}
