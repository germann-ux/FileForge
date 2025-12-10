using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Storage;
using FileForge.Core.Core.Interfaces;
using FileForge.infrastructure.Conversions;
using FileForge.infrastructure.Infrastructure.Services;
using FileForge.Core.Core.Settings;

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