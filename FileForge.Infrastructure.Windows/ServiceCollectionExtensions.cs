using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;
using FileForge.Infrastructure.Windows.Processes;
using Microsoft.Extensions.DependencyInjection;

namespace FileForge.Infrastructure.Windows;

public static class ServiceCollectionExtensions
{
    private const string SyncfusionLicenseKey = "Ngo9BigBOggjHTQxAR8/V1JFaF5cXGRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXZed3VdQ2hdV0d1X0RWYEg=";

    public static IServiceCollection AddFileForgeWindowsExtensions(this IServiceCollection services)
    {
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(SyncfusionLicenseKey);

        services.AddSingleton<IConversionProcess, MagickPngToWebPProcess>();
        services.AddSingleton<IConversionProcess, MagickJpgToWebPProcess>();
        services.AddSingleton<IConversionProcess, MagickWebPToPngProcess>();
        services.AddSingleton<IConversionProcess, MagickWebPToJpgProcess>();
        services.AddSingleton<IConversionProcess, WindowsMovToMp4Process>();
        services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
            processKey: "video/mp4->audio/mp3",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
            processKey: "video/mov->audio/mp3",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
            processKey: "audio/wav->audio/mp3",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
            processKey: "audio/flac->audio/mp3",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsAudioToWavProcess(
            processKey: "audio/mp3->audio/wav",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsAudioToWavProcess(
            processKey: "audio/m4a->audio/wav",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>(),
            ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsPdfToImageProcess(
            processKey: "application/pdf->image/png",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new WindowsPdfToImageProcess(
            processKey: "application/pdf->image/jpeg",
            settingsRegistry: sp.GetRequiredService<IConversionSettingsRegistry>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));

        return services;
    }
}
