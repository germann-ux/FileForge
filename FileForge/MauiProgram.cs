using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Storage;
using FileForge.Core.Core.Interfaces;
using FileForge.Services;
using FileForge.infrastructure.Conversions;
using FileForge.infrastructure.Infrastructure.Services;
using FileForge.Core.Core.Settings;
#if WINDOWS
using FileForge.Infrastructure.Windows;
#endif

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
            builder.Services.AddFileForgeCoreConversions();

            builder.Services.AddSingleton<IFileDialogService, FileDialogService>();

            #if WINDOWS
            builder.Services.AddFileForgeWindowsExtensions();
            #endif
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"============= ERROR: {ex.Message}");
            Console.WriteLine();
        }
        
        #if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
        #endif
        return builder.Build();
    }
}
