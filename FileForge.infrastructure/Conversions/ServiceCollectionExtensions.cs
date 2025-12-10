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

        // Orquestador general de conversiones
        services.AddSingleton<IConversionOrchestrator, ConversionOrchestrator>();
        return services;
    }
}
