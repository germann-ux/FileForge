using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.infrastructure.Conversions;
using FileForge.infrastructure.Process.CrossPlatform;

namespace FileForge.Tests;

public class ConversionCapabilityCatalogTests
{
    [Fact]
    public void Catalogo_Deriva_Targets_Desde_Procesos_Registrados()
    {
        var processes = new IConversionProcess[]
        {
            new PngToJpgProcess(new SettingsFactory(), new TestPlatformDetector(PlatformId.Windows)),
            new PngToWebP(new SettingsFactory(), new TestPlatformDetector(PlatformId.Windows)),
            new JpgToPngProcess(new SettingsFactory(), new TestPlatformDetector(PlatformId.Windows))
        };

        var catalog = new ConversionCapabilityCatalog(processes, new TestPlatformDetector(PlatformId.Windows));

        var pngTargets = catalog.GetTargetFormatsFor("png");
        var jpgTargets = catalog.GetTargetFormatsFor("jpg");

        Assert.Equal(["jpg", "webp"], pngTargets);
        Assert.Equal(["png"], jpgTargets);
    }

    [Fact]
    public void Catalogo_Deduplica_Backends_Para_Un_Mismo_ProcessKey()
    {
        var processKey = "image/png->image/webp";
        var processes = new IConversionProcess[]
        {
            new FakeProcess(
                processKey,
                ConversionExecutionDescriptor.Universal(processKey)),
            new FakeProcess(
                processKey,
                ConversionExecutionDescriptor.WindowsExtended(processKey, ConversionBackendKind.Magick))
        };

        var catalog = new ConversionCapabilityCatalog(processes, new TestPlatformDetector(PlatformId.Windows));

        var pngCapabilities = catalog.GetForSource("png");

        Assert.Single(pngCapabilities);
        Assert.Equal(processKey, pngCapabilities[0].ProcessKey);
    }

    private sealed class FakeProcess : IConversionProcess
    {
        public FakeProcess(string processKey, ConversionExecutionDescriptor execution)
        {
            ProcessKey = processKey;
            Execution = execution;
        }

        public string ProcessKey { get; }

        public ConversionExecutionDescriptor Execution { get; }

        public bool CanHandle(string sourceFormat, string targetFormat) =>
            ConversionCapability.FromProcessKey(ProcessKey).Matches(sourceFormat, targetFormat);

        public Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default) =>
            Task.FromResult(new ConversionResult(true, request.InputPath));
    }
}
