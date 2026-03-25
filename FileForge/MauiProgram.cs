using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Storage;
using FileForge.Core.Core.Interfaces;
using FileForge.Services;
using FileForge.infrastructure.Conversions;
using FileForge.infrastructure.Infrastructure.Services;
using FileForge.Core.Core.Settings;
using FileForge.Process.WindowsExtended;

namespace FileForge;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        }).UseMauiCommunityToolkit();

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton(FileSaver.Default);

        try
        {
            // Servicios de infraestructura
            builder.Services.AddSingleton<ISettings>(_ => JsonSettings.Load());
            builder.Services.AddSingleton<IFileStore, FileStore>();
            builder.Services.AddSingleton<IFormatProbe, FormatProbe>();
            builder.Services.AddSingleton<IFFmpegLocator, FfmpegLocator>();
            // orquestador
            builder.Services.AddFileForgeConversion();

            // Processes v1.0 (por ahora, solo uno para probar)
            builder.Services.AddSingleton<IFileDialogService, FileDialogService>();

            #if WINDOWS
            builder.Services.AddSingleton<IConversionProcess, MagickPngToWebPProcess>();
            builder.Services.AddSingleton<IConversionProcess, MagickJpgToWebPProcess>();
            builder.Services.AddSingleton<IConversionProcess, MagickWebPToPngProcess>();
            builder.Services.AddSingleton<IConversionProcess, MagickWebPToJpgProcess>();
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
                sourceFormat: "mp4",
                processKey: "video/mp4->audio/mp3",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>(),
                ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
                sourceFormat: "mov",
                processKey: "video/mov->audio/mp3",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>(),
                ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
                sourceFormat: "wav",
                processKey: "audio/wav->audio/mp3",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>(),
                ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsFfmpegToMp3Process(
                sourceFormat: "flac",
                processKey: "audio/flac->audio/mp3",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>(),
                ffmpegLocator: sp.GetRequiredService<IFFmpegLocator>()));
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsPdfToImageProcess(
                targetFormat: "png",
                processKey: "application/pdf->image/png",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>()));
            builder.Services.AddSingleton<IConversionProcess>(sp => new WindowsPdfToImageProcess(
                targetFormat: "jpg",
                processKey: "application/pdf->image/jpeg",
                settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
                platformDetector: sp.GetRequiredService<IPlatformDetector>()));
            #endif
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"============= ERROR: {ex.Message}");
            Console.WriteLine();
        }
        
        // Procesos de conversion en desktop:
        #if WINDOWS
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JFaF5cXGRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXZed3VdQ2hdV0d1X0RWYEg=");
        #endif
        // Procesos de conversion en movil:
        #if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
        #endif
        return builder.Build();
    }
}

/*
 *  // Procesos de conversion en desktop:
        #if WINDOWS         
            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JFaF5cXGRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXZed3VdQ2hdV0d1X0RWYEg=");
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("llave secreta");
        #endif
        // Procesos de conversion en movil:
        #if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
        #endif
 */
