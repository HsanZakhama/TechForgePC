using TechForgePC.Models;

namespace TechForgePC.Services
{
    public class CompatibilityResult
    {
        public bool IsCompatible => Errors.Count == 0;
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public int TotalWattage { get; set; }
        public int RecommendedPsuWattage => (int)Math.Ceiling(TotalWattage * 1.20);
        public double BottleneckPercent { get; set; }
        public string BottleneckSummary { get; set; } = "Select CPU & GPU to estimate";
        public string Estimated1080pFps { get; set; } = "N/A";
        public string Estimated1440pFps { get; set; } = "N/A";
    }

    public class CompatibilityService
    {
        public CompatibilityResult EvaluateBuild(
            Product? cpu,
            Product? motherboard,
            Product? ram,
            Product? gpu,
            Product? storage,
            Product? psu,
            Product? pcCase)
        {
            var result = new CompatibilityResult();

            // 1. CPU <-> Motherboard Socket
            if (cpu?.Specification != null && motherboard?.Specification != null)
            {
                if (!string.Equals(cpu.Specification.Socket, motherboard.Specification.Socket, StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add($"Socket mismatch: {cpu.Name} ({cpu.Specification.Socket}) is not compatible with {motherboard.Name} ({motherboard.Specification.Socket}).");
                }
            }

            // 2. RAM <-> Motherboard MemoryType
            if (ram?.Specification != null && motherboard?.Specification != null)
            {
                if (!string.Equals(ram.Specification.MemoryType, motherboard.Specification.MemoryType, StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add($"Memory mismatch: {ram.Name} ({ram.Specification.MemoryType}) does not fit {motherboard.Name} ({motherboard.Specification.MemoryType}).");
                }
            }

            // 3. Motherboard <-> Case FormFactor
            if (motherboard?.Specification != null && pcCase?.Specification != null)
            {
                var moboForm = motherboard.Specification.FormFactor ?? "";
                var supported = pcCase.Specification.SupportedFormFactors ?? "";
                if (!string.IsNullOrWhiteSpace(moboForm) && !supported.Contains(moboForm, StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add($"Form factor mismatch: {motherboard.Name} ({moboForm}) does not fit inside {pcCase.Name} (Supports: {supported}).");
                }
            }

            // 4. Wattage & PSU Headroom (20%)
            int totalTdp = (cpu?.Specification?.WattageTDP ?? 0)
                         + (motherboard?.Specification?.WattageTDP ?? 0)
                         + (ram?.Specification?.WattageTDP ?? 0)
                         + (gpu?.Specification?.WattageTDP ?? 0)
                         + (storage?.Specification?.WattageTDP ?? 0)
                         + 30; // Fans & peripherals baseline

            result.TotalWattage = totalTdp;
            int requiredWithHeadroom = (int)Math.Ceiling(totalTdp * 1.20);

            if (psu?.Specification != null)
            {
                int psuWattage = psu.Specification.WattageTDP;
                if (psuWattage < requiredWithHeadroom)
                {
                    result.Errors.Add($"Insufficient PSU wattage: Build requires {requiredWithHeadroom}W (including 20% safety headroom), but {psu.Name} is only {psuWattage}W.");
                }
            }
            else if (totalTdp > 30)
            {
                result.Warnings.Add($"Estimated draw is {totalTdp}W. Select at least a {requiredWithHeadroom}W PSU.");
            }

            // 5. Bottleneck & FPS Estimator
            if (cpu?.Specification != null && gpu?.Specification != null)
            {
                int cpuScore = cpu.Specification.PerformanceScore;
                int gpuScore = gpu.Specification.PerformanceScore;
                double diff = Math.Abs(cpuScore - gpuScore);
                result.BottleneckPercent = Math.Round(Math.Min(45.0, diff * 0.85), 1);

                if (result.BottleneckPercent <= 8)
                    result.BottleneckSummary = $"Balanced Pairing ({result.BottleneckPercent}% bottleneck)";
                else if (cpuScore < gpuScore)
                    result.BottleneckSummary = $"CPU Bottleneck (~{result.BottleneckPercent}%) — GPU may wait on CPU at 1080p";
                else
                    result.BottleneckSummary = $"GPU Bottleneck (~{result.BottleneckPercent}%) — Ideal for 1440p/4K gaming";

                double combined = (cpuScore * 0.35) + (gpuScore * 0.65);
                result.Estimated1080pFps = combined >= 90 ? "160 - 240+ FPS (Ultra)" : combined >= 78 ? "110 - 155 FPS (Ultra)" : "75 - 110 FPS (High)";
                result.Estimated1440pFps = combined >= 90 ? "115 - 165 FPS (Ultra)" : combined >= 78 ? "80 - 115 FPS (High/Ultra)" : "55 - 80 FPS (Medium/High)";
            }

            return result;
        }
    }
}
