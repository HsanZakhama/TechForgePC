using System.ComponentModel.DataAnnotations;

namespace TechForgePC.Models
{
    public class SavedBuildItem
    {
        public int Id { get; set; }

        public int SavedBuildId { get; set; }
        public SavedBuild? SavedBuild { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required, StringLength(40)]
        public string SlotType { get; set; } = string.Empty; // CPU, Motherboard, RAM, GPU, Storage, PSU, Case, Cooling
    }
}
