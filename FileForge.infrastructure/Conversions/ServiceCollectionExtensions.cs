using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.DocumentsProcess;
using FileForge.Core.Core.Settings.ImagesProcess;
using FileForge.Core.Core.Settings.VideoProcess;
using FileForge.infrastructure.Infrastructure.Services;
using FileForge.infrastructure.Process.CrossPlatform;
using Microsoft.Extensions.DependencyInjection;

namespace FileForge.infrastructure.Conversions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFileForgeCoreConversions(this IServiceCollection services)
    {
        RegisterSettings(services);
        services.AddSingleton<IConversionSettingsRegistry, ConversionSettingsRegistry>();

        services.AddSingleton<IPlatformDetector, RuntimePlatformDetector>();

        services.AddSingleton<IConversionProcess, PngToJpgProcess>();
        services.AddSingleton<IConversionProcess, JpgToPngProcess>();
        services.AddSingleton<IConversionProcess, PngToWebP>();
        services.AddSingleton<IConversionProcess, JpgToWebP>();
        services.AddSingleton<IConversionProcess, WebPToPng>();
        services.AddSingleton<IConversionProcess, WebPToJpg>();
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            processKey: "image/bmp->image/png",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            processKey: "image/bmp->image/jpeg",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            processKey: "image/gif->image/png",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            processKey: "image/gif->image/jpeg",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            processKey: "image/tiff->image/png",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            processKey: "image/tiff->image/jpeg",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));

        services.AddSingleton<IConversionCapabilityCatalog, ConversionCapabilityCatalog>();
        services.AddSingleton<IConversionProcessSelector, ConversionProcessSelector>();
        services.AddSingleton<IConversionOrchestrator, ConversionOrchestrator>();
        return services;
    }

    public static IServiceCollection AddFileForgeConversion(this IServiceCollection services) =>
        services.AddFileForgeCoreConversions();

    private static void RegisterSettings(IServiceCollection services)
    {
        services.AddSingleton(ConversionSettingsDescriptor.Create<PngToJpgSettingsDTO>(
            "image/png->image/jpeg",
            static _ => new PngToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<JpgToPngSettingsDTO>(
            "image/jpeg->image/png",
            static _ => new JpgToPngSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<PngToWebPSettingsDTO>(
            "image/png->image/webp",
            static _ => new PngToWebPSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<JpgToWebPSettingsDTO>(
            "image/jpeg->image/webp",
            static _ => new JpgToWebPSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<WebPToPngSettingsDTO>(
            "image/webp->image/png",
            static _ => new WebPToPngSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<WebPToJpgSettingsDTO>(
            "image/webp->image/jpeg",
            static _ => new WebPToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp()));

        RegisterRasterSettings(services, "bmp");
        RegisterRasterSettings(services, "gif");
        RegisterRasterSettings(services, "tiff");

        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToMp3SettingsDTO>(
            "video/mp4->audio/mp3",
            static _ => new AudioToMp3SettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToMp3SettingsDTO>(
            "video/mov->audio/mp3",
            static _ => new AudioToMp3SettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToMp3SettingsDTO>(
            "audio/wav->audio/mp3",
            static _ => new AudioToMp3SettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToMp3SettingsDTO>(
            "audio/flac->audio/mp3",
            static _ => new AudioToMp3SettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToWavSettingsDTO>(
            "audio/mp3->audio/wav",
            static _ => new AudioToWavSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<AudioToWavSettingsDTO>(
            "audio/m4a->audio/wav",
            static _ => new AudioToWavSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<VideoToMp4SettingsDTO>(
            "video/mov->video/mp4",
            static _ => new VideoToMp4SettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<PdfToImageSettingsDTO>(
            "application/pdf->image/png",
            static _ => new PdfToImageSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<PdfToImageSettingsDTO>(
            "application/pdf->image/jpeg",
            static _ => new PdfToImageSettingsDTO(),
            static (settings, _) => settings.Clamp()));
    }

    private static void RegisterRasterSettings(IServiceCollection services, string sourceFormat)
    {
        services.AddSingleton(ConversionSettingsDescriptor.Create<JpgToPngSettingsDTO>(
            $"image/{sourceFormat}->image/png",
            static _ => new JpgToPngSettingsDTO(),
            static (settings, _) => settings.Clamp()));
        services.AddSingleton(ConversionSettingsDescriptor.Create<PngToJpgSettingsDTO>(
            $"image/{sourceFormat}->image/jpeg",
            static _ => new PngToJpgSettingsDTO(),
            static (settings, _) => settings.Clamp()));
    }
}
