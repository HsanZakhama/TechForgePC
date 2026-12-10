using TechForgePC.Models;
using TechForgePC.Services;
using Xunit;

namespace TechForgePC.Tests
{
    public class CompatibilityServiceTests
    {
        private readonly CompatibilityService _service = new();

        private static Product MakePart(string name, string? socket = null, string? memoryType = null, string? formFactor = null, string? supportedForms = null, int tdp = 0, int score = 80)
        {
            return new Product
            {
                Name = name,
                Specification = new ProductSpecification
                {
                    Socket = socket,
                    MemoryType = memoryType,
                    FormFactor = formFactor,
                    SupportedFormFactors = supportedForms,
                    WattageTDP = tdp,
                    PerformanceScore = score
                }
            };
        }

        [Fact]
        public void EvaluateBuild_ValidBuild_ReturnsCompatible()
        {
            var cpu = MakePart("Ryzen 7 7800X3D", socket: "AM5", tdp: 120, score: 95);
            var mobo = MakePart("MSI B650", socket: "AM5", memoryType: "DDR5", formFactor: "ATX", tdp: 35);
            var ram = MakePart("Corsair DDR5", memoryType: "DDR5", tdp: 10);
            var gpu = MakePart("RTX 4070 Super", tdp: 220, score: 85);
            var storage = MakePart("Samsung 990 Pro", tdp: 8);
            var psu = MakePart("Corsair RM850x", tdp: 850);
            var pcCase = MakePart("NZXT H5 Flow", supportedForms: "ATX, Micro-ATX, Mini-ITX");

            var result = _service.EvaluateBuild(cpu, mobo, ram, gpu, storage, psu, pcCase);

            Assert.True(result.IsCompatible);
            Assert.Empty(result.Errors);
            Assert.Equal(423, result.TotalWattage);
            Assert.True(result.RecommendedPsuWattage <= 850);
        }

        [Fact]
        public void EvaluateBuild_SocketMismatch_ReturnsError()
        {
            var cpu = MakePart("Ryzen 7 7800X3D", socket: "AM5", tdp: 120);
            var mobo = MakePart("ASUS Z790", socket: "LGA1700", memoryType: "DDR5", formFactor: "ATX", tdp: 45);

            var result = _service.EvaluateBuild(cpu, mobo, null, null, null, null, null);

            Assert.False(result.IsCompatible);
            Assert.Contains(result.Errors, e => e.Contains("Socket mismatch"));
        }

        [Fact]
        public void EvaluateBuild_MemoryMismatch_ReturnsError()
        {
            var mobo = MakePart("Gigabyte B760M", socket: "LGA1700", memoryType: "DDR4", formFactor: "Micro-ATX");
            var ram = MakePart("Corsair DDR5", memoryType: "DDR5");

            var result = _service.EvaluateBuild(null, mobo, ram, null, null, null, null);

            Assert.False(result.IsCompatible);
            Assert.Contains(result.Errors, e => e.Contains("Memory mismatch"));
        }

        [Fact]
        public void EvaluateBuild_FormFactorConflict_ReturnsError()
        {
            var mobo = MakePart("MSI B650 ATX", formFactor: "ATX");
            var pcCase = MakePart("Mini-ITX Case", supportedForms: "Mini-ITX");

            var result = _service.EvaluateBuild(null, mobo, null, null, null, null, pcCase);

            Assert.False(result.IsCompatible);
            Assert.Contains(result.Errors, e => e.Contains("Form factor mismatch"));
        }

        [Fact]
        public void EvaluateBuild_UnderpoweredPsu_ReturnsError()
        {
            var cpu = MakePart("Core i9-14900K", tdp: 253);
            var gpu = MakePart("RTX 4080 Super", tdp: 320);
            var psu = MakePart("500W PSU", tdp: 500);

            var result = _service.EvaluateBuild(cpu, null, null, gpu, null, psu, null);

            Assert.False(result.IsCompatible);
            Assert.Contains(result.Errors, e => e.Contains("Insufficient PSU wattage"));
        }

        [Theory]
        [InlineData(1, 100)]
        [InlineData(50, 50)]
        [InlineData(100, 100)]
        public void EvaluateBuild_BottleneckBoundaries_NoExceptions(int cpuScore, int gpuScore)
        {
            var cpu = MakePart("CPU", score: cpuScore);
            var gpu = MakePart("GPU", score: gpuScore);

            var result = _service.EvaluateBuild(cpu, null, null, gpu, null, null, null);

            Assert.InRange(result.BottleneckPercent, 0, 45.0);
            Assert.NotEqual("N/A", result.Estimated1080pFps);
            Assert.NotEqual("N/A", result.Estimated1440pFps);
        }
    }
}
