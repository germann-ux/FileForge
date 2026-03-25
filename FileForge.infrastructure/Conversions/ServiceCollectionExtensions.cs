using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;
using FileForge.infrastructure.Infrastructure.Services;
using FileForge.infrastructure.Process.CrossPlatform;
using Microsoft.Extensions.DependencyInjection;

namespace FileForge.infrastructure.Conversions; 

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFileForgeConversion(this IServiceCollection services)
    {
        // Fabrica de settings
        services.AddSingleton<ISettingsFactory, SettingsFactory>();

        // Detector de plataforma
        services.AddSingleton<IPlatformDetector, RuntimePlatformDetector>();

        // Procesos de conversion disponibles
        services.AddSingleton<IConversionProcess, PngToJpgProcess>();
        services.AddSingleton<IConversionProcess, JpgToPngProcess>();
        services.AddSingleton<IConversionProcess, PngToWebP>();
        services.AddSingleton<IConversionProcess, JpgToWebP>();
        services.AddSingleton<IConversionProcess, WebPToPng>();
        services.AddSingleton<IConversionProcess, WebPToJpg>();
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            sourceFormat: "bmp",
            processKey: "image/bmp->image/png",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            sourceFormat: "bmp",
            processKey: "image/bmp->image/jpeg",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            sourceFormat: "gif",
            processKey: "image/gif->image/png",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            sourceFormat: "gif",
            processKey: "image/gif->image/jpeg",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToPngProcess(
            sourceFormat: "tiff",
            processKey: "image/tiff->image/png",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));
        services.AddSingleton<IConversionProcess>(sp => new RasterToJpgProcess(
            sourceFormat: "tiff",
            processKey: "image/tiff->image/jpeg",
            settingsFactory: sp.GetRequiredService<ISettingsFactory>(),
            platformDetector: sp.GetRequiredService<IPlatformDetector>()));

        // Catalogo de capacidades derivado del runtime
        services.AddSingleton<IConversionCapabilityCatalog, ConversionCapabilityCatalog>();
        services.AddSingleton<IConversionProcessSelector, ConversionProcessSelector>();

        // Orquestador general de conversiones
        services.AddSingleton<IConversionOrchestrator, ConversionOrchestrator>();
        return services;
    }
}
