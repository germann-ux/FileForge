using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Globalization;
using Color = SixLabors.ImageSharp.Color;
using Image = SixLabors.ImageSharp.Image;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Size = SixLabors.ImageSharp.Size;

namespace FileForge.infrastructure.Process.CrossPlatform; 

/// <summary>
/// CROOSS PLATFORM: Proceso de conversión de PNG a JPG.
/// no nesesario el if por plataforma.
/// </summary>
public sealed class PngToJpgProcess : IConversionProcess<PngToJpgSettingsDTO>
{
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;
    public PngToJpgProcess(ISettingsFactory settingsFactory, IPlatformDetector platformDetector)
    {
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
    }

    public string ProcessKey => "image/png->image/jpeg";

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        sourceFormat.Equals("png", StringComparison.OrdinalIgnoreCase) &&
       (targetFormat.Equals("jpg", StringComparison.OrdinalIgnoreCase) ||
        targetFormat.Equals("jpeg", StringComparison.OrdinalIgnoreCase));

    public PngToJpgSettingsDTO GetDefaults(PlatformId platform) => new();
    public void Validate(PngToJpgSettingsDTO settings, PlatformId platform) => settings.Clamp();

    // --- CONTRATO NO GENÉRICO ---
    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var plataforma = _platformDetector.Current; 
        // 1) Obtener settings (defaults → stub → overrides → clamp)
        var settings = _settingsFactory.GetFor<PngToJpgSettingsDTO>(
            processKey: ProcessKey,
            platform: plataforma,            // o el que toque
            overrides: request.Overrides             // si pasas overrides desde el orquestador
        );

        // 2) Ejecutar usando los settings ya validados
        return await ConvertCoreAsync(request, settings, ct);
    }

    // --- Núcleo que usa TSettings (útil también para tests directos) ---
    private async Task<ConversionResult> ConvertCoreAsync(
        ConversionRequest request,
        PngToJpgSettingsDTO settings,
        CancellationToken ct)
    {
        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.jpg"));

            using var image = await Image.LoadAsync(request.InputPath, ct);

            if (settings.ResizeMaxPx is int max && max > 0)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(max, max),
                    Sampler = KnownResamplers.Lanczos3
                }));
            }

            var bgColor = TryParseHexToColor(settings.BackgroundColorHex, out var c) ? c : Color.White;
            image.Mutate(x => x.BackgroundColor(bgColor));

            if (settings.StripMetadata)
            {
                image.Metadata.ExifProfile = null;
                image.Metadata.IccProfile = null;
                image.Metadata.XmpProfile = null;
            }

            var encoder = new JpegEncoder { Quality = settings.Quality };
            await image.SaveAsJpegAsync(outPath, encoder, ct);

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
            if (!File.Exists(candidate)) return candidate;
        }
    }

    private static bool TryParseHexToColor(string hex, out Color color)
    {
        color = Color.White;
        if (string.IsNullOrWhiteSpace(hex)) return false;
        hex = hex.Trim();
        if (hex[0] == '#') hex = hex[1..];

        Span<byte> rgba = stackalloc byte[4] { 255, 255, 255, 255 };
        bool Read2(string s, int idx, out byte b)
            => byte.TryParse(s.AsSpan(idx, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);

        switch (hex.Length)
        {
            case 3:
                if (!Read2(string.Concat(hex[0], hex[0]), 0, out rgba[0])) return false;
                if (!Read2(string.Concat(hex[1], hex[1]), 0, out rgba[1])) return false;
                if (!Read2(string.Concat(hex[2], hex[2]), 0, out rgba[2])) return false;
                break;
            case 6:
                if (!Read2(hex, 0, out rgba[0])) return false;
                if (!Read2(hex, 2, out rgba[1])) return false;
                if (!Read2(hex, 4, out rgba[2])) return false;
                break;
            case 8:
                if (!Read2(hex, 2, out rgba[0])) return false;
                if (!Read2(hex, 4, out rgba[1])) return false;
                if (!Read2(hex, 6, out rgba[2])) return false;
                break;
            default: return false;
        }

        color = new Color(new Rgba32(rgba[0], rgba[1], rgba[2]));
        return true;
    }
}
