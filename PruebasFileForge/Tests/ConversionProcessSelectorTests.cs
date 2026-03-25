using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.infrastructure.Conversions;

namespace FileForge.Tests;

public class ConversionProcessSelectorTests
{
    [Fact]
    public void Selector_Prefiere_WindowsExtended_Sobre_Universal()
    {
        var selector = new ConversionProcessSelector(
            [
                new FakeProcess(
                    "image/png->image/webp",
                    ConversionExecutionDescriptor.Universal("image/png->image/webp")),
                new FakeProcess(
                    "image/png->image/webp",
                    ConversionExecutionDescriptor.WindowsExtended("image/png->image/webp", ConversionBackendKind.Magick))
            ],
            new TestPlatformDetector(PlatformId.Windows));

        var selected = selector.Select("png", "webp");

        Assert.NotNull(selected);
        Assert.Equal(ConversionProfile.WindowsExtended, selected!.Execution.Profile);
        Assert.Equal(ConversionBackendKind.Magick, selected.Execution.Backend);
    }

    [Fact]
    public void Selector_Hace_Fallback_A_Universal_Si_No_Hay_Extended()
    {
        var universal = new FakeProcess(
            "image/png->image/webp",
            ConversionExecutionDescriptor.Universal("image/png->image/webp"));

        var selector = new ConversionProcessSelector(
            [universal],
            new TestPlatformDetector(PlatformId.Windows));

        var selected = selector.Select("png", "webp");

        Assert.Same(universal, selected);
    }

    [Fact]
    public void Selector_Ignora_Procesos_No_Compatibles_Con_La_Plataforma()
    {
        var selector = new ConversionProcessSelector(
            [
                new FakeProcess(
                    "video/mp4->audio/mp3",
                    ConversionExecutionDescriptor.WindowsExtended("video/mp4->audio/mp3", ConversionBackendKind.Ffmpeg))
            ],
            new TestPlatformDetector(PlatformId.Android));

        var selected = selector.Select("mp4", "mp3");

        Assert.Null(selected);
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
