using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using System.Globalization;
using Size = SixLabors.ImageSharp.Size;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Image = SixLabors.ImageSharp.Image;

namespace FileForge.infrastructure.Process.CrossPlatform;

/// <summary>
/// CROOSS PLATFORM: Proceso de conversión de JPG a PNG.
/// no nesesario el if por plataforma. 
/// </summary>
public sealed class JpgToPngProcess : IConversionProcess<JpgToPngSettingsDTO>
{
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public JpgToPngProcess(ISettingsFactory settingsFactory, IPlatformDetector detector)
    {
        _settingsFactory = settingsFactory;
        _platformDetector = detector;
    }

    public string ProcessKey => "image/jpeg->image/png";

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        (sourceFormat.Equals("jpg", StringComparison.OrdinalIgnoreCase) ||
         sourceFormat.Equals("jpeg", StringComparison.OrdinalIgnoreCase)) &&
         targetFormat.Equals("png", StringComparison.OrdinalIgnoreCase);

    public JpgToPngSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(JpgToPngSettingsDTO settings, PlatformId platform) => settings.Clamp();

    // CONTRATO NO GENÉRICO
    public async Task<ConversionResult> ConvertAsync(
        ConversionRequest request,
        CancellationToken ct = default)
    {
        var plataforma = _platformDetector.Current; 

        var settings = _settingsFactory.GetFor<JpgToPngSettingsDTO>(
            processKey: ProcessKey,
            platform: plataforma,
            overrides: request.Overrides
        );

        return await ConvertCoreAsync(request, settings, ct);
    }

    // Núcleo que usa TSettings
    private async Task<ConversionResult> ConvertCoreAsync(
        ConversionRequest request,
        JpgToPngSettingsDTO settings,
        CancellationToken ct)
    {
        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.png"));

            using var image = await Image.LoadAsync(request.InputPath, ct);

            if (settings.ResizeMaxPx is int max && max > 0)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(max, max),
                    Mode = ResizeMode.Max,
                    Sampler = KnownResamplers.Lanczos3
                }));
            }

            if (settings.StripMetadata)
            {
                image.Metadata.ExifProfile = null;
                image.Metadata.IccProfile = null;
                image.Metadata.XmpProfile = null;
            }

            var encoder = new PngEncoder
            {
                CompressionLevel = (PngCompressionLevel)settings.CompressionLevel,
                ColorType = settings.ReducePalette
                    ? PngColorType.Palette
                    : PngColorType.Rgb
            };

            await image.SaveAsPngAsync(outPath, encoder, ct);

            return new ConversionResult(true, outPath, null, "OK");
        }
        catch (OperationCanceledException)
        {
            return new(false, null, ErrorCodes.Unknown, "Operation canceled.");
        }
        catch (Exception ex)
        {
            return new(false, null, ErrorCodes.AdapterFailure, ex.Message);
        }
    }

    private static string EnsureUniquePath(string path)
    {
        if (!File.Exists(path)) return path;

        var dir = Path.GetDirectoryName(path)!;
        var name = Path.GetFileNameWithoutExtension(path);
        var ext = Path.GetExtension(path);

        for (int i = 1; ; i++)
        {
            var candidate = Path.Combine(dir, $"{name} ({i}){ext}");
            if (!File.Exists(candidate))
                return candidate;
        }
    }
}
