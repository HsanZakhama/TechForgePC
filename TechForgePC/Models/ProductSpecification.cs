using System.ComponentModel.DataAnnotations;

namespace TechForgePC.Models
{
    public class ProductSpecification
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // PC Compatibility & Engineering Specs
        [StringLength(40)]
        public string? Socket { get; set; } // e.g., AM5, LGA1700, LGA1851

        [StringLength(20)]
        public string? MemoryType { get; set; } // e.g., DDR4, DDR5

        [StringLength(30)]
        public string? FormFactor { get; set; } // e.g., ATX, Micro-ATX, Mini-ITX

        public int WattageTDP { get; set; } = 0; // CPU/GPU TDP or PSU Max Wattage

        [Range(0, 100)]
        public int PerformanceScore { get; set; } = 50; // 1-100 for bottleneck & FPS estimator

        // Extended Hardware Specs for Comparison Drawer & Spec Table
        [StringLength(40)]
        public string? CoresThreads { get; set; } // e.g., "16C / 32T"

        [StringLength(40)]
        public string? ClockSpeed { get; set; } // e.g., "4.2 - 5.7 GHz"

        [StringLength(40)]
        public string? MemoryCapacity { get; set; } // e.g., "32 GB (2x16GB)" or "16 GB GDDR6X"

        [StringLength(40)]
        public string? Interface { get; set; } // e.g., "PCIe 4.0 x4", "PCIe 5.0"

        [StringLength(60)]
        public string? SupportedFormFactors { get; set; } // For Cases: "ATX, Micro-ATX, Mini-ITX"

        [StringLength(40)]
        public string? EfficiencyRating { get; set; } // For PSUs: "80+ Gold"
    }
}
