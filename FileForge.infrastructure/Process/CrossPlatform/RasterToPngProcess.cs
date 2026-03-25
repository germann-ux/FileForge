using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Image = SixLabors.ImageSharp.Image;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Size = SixLabors.ImageSharp.Size;

namespace FileForge.infrastructure.Process.CrossPlatform;

public sealed class RasterToPngProcess : IConversionProcess<JpgToPngSettingsDTO>
{
    private readonly string _sourceFormat;
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public RasterToPngProcess(
        string sourceFormat,
        string processKey,
        ISettingsFactory settingsFactory,
        IPlatformDetector platformDetector)
    {
        _sourceFormat = ConversionCapability.NormalizeFormat(sourceFormat);
        ProcessKey = processKey;
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
    }

    public string ProcessKey { get; }

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        ConversionCapability.NormalizeFormat(sourceFormat) == _sourceFormat &&
        ConversionCapability.NormalizeFormat(targetFormat) == "png";

    public JpgToPngSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(JpgToPngSettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<JpgToPngSettingsDTO>(
            processKey: ProcessKey,
            platform: _platformDetector.Current,
            overrides: request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.png"));

            using var image = await Image.LoadAsync<Rgba32>(request.InputPath, ct);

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

            if (settings.ReducePalette)
                image.Mutate(x => x.Quantize());

            var encoder = new PngEncoder
            {
                CompressionLevel = (PngCompressionLevel)settings.CompressionLevel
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
