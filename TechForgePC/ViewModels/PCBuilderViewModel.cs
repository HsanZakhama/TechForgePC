using TechForgePC.Models;
using TechForgePC.Services;

namespace TechForgePC.ViewModels
{
    public class PCBuilderViewModel
    {
        public List<Product> CPUs { get; set; } = new();
        public List<Product> Motherboards { get; set; } = new();
        public List<Product> RAMs { get; set; } = new();
        public List<Product> GPUs { get; set; } = new();
        public List<Product> Storages { get; set; } = new();
        public List<Product> PSUs { get; set; } = new();
        public List<Product> Cases { get; set; } = new();

        public int? SelectedCpuId { get; set; }
        public int? SelectedMotherboardId { get; set; }
        public int? SelectedRamId { get; set; }
        public int? SelectedGpuId { get; set; }
        public int? SelectedStorageId { get; set; }
        public int? SelectedPsuId { get; set; }
        public int? SelectedCaseId { get; set; }

        public CompatibilityResult? Compatibility { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
