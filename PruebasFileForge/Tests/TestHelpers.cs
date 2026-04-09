using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using FileForge.Core.Core.Settings.DocumentsProcess;
using FileForge.Core.Core.Settings.VideoProcess;

namespace FileForge.Tests;

public static class TestHelpers
{
    private static string NormalizeProcessKey(string processKey) =>
        processKey.Replace("/", "_").Replace("->", "__");

    public static Func<string, PlatformId, string?> StubResolver(string baseDir) =>
        (processKey, _) =>
        {
            var fileName = $"{NormalizeProcessKey(processKey)}.stub.json";
            return Path.Combine(baseDir, "Tests", "Configs", fileName);
        };

    public static IConversionSettingsRegistry CreateSettingsRegistry(string baseDir) =>
        new ConversionSettingsRegistry(DefaultDescriptors(), StubResolver(baseDir));

    public static IConversionSettingsRegistry CreateSettingsRegistry() =>
        new ConversionSettingsRegistry(DefaultDescriptors());

    private static IEnumerable<ConversionSettingsDescriptor> DefaultDescriptors()
    {
        yield return ConversionSettingsDescriptor.Create<PngToJpgSettingsDTO>(
            "image/png->image/jpeg",
            static _ => new PngToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<JpgToPngSettingsDTO>(
            "image/jpeg->image/png",
            static _ => new JpgToPngSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<PngToWebPSettingsDTO>(
            "image/png->image/webp",
            static _ => new PngToWebPSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<JpgToWebPSettingsDTO>(
            "image/jpeg->image/webp",
            static _ => new JpgToWebPSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<WebPToPngSettingsDTO>(
            "image/webp->image/png",
            static _ => new WebPToPngSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<WebPToJpgSettingsDTO>(
            "image/webp->image/jpeg",
            static _ => new WebPToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<JpgToPngSettingsDTO>(
            "image/bmp->image/png",
            static _ => new JpgToPngSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<PngToJpgSettingsDTO>(
            "image/bmp->image/jpeg",
            static _ => new PngToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<AudioToMp3SettingsDTO>(
            "video/mp4->audio/mp3",
            static _ => new AudioToMp3SettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<AudioToWavSettingsDTO>(
            "audio/mp3->audio/wav",
            static _ => new AudioToWavSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<AudioToWavSettingsDTO>(
            "audio/m4a->audio/wav",
            static _ => new AudioToWavSettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<VideoToMp4SettingsDTO>(
            "video/mov->video/mp4",
            static _ => new VideoToMp4SettingsDTO(),
            static (settings, _) => settings.Clamp());
        yield return ConversionSettingsDescriptor.Create<PdfToImageSettingsDTO>(
            "application/pdf->image/png",
            static _ => new PdfToImageSettingsDTO(),
            static (settings, _) => settings.Clamp());
    }
}

public sealed class TestPlatformDetector : IPlatformDetector
{
    public TestPlatformDetector(PlatformId current = PlatformId.Windows)
    {
        Current = current;
    }

    public PlatformId Current { get; }
}
