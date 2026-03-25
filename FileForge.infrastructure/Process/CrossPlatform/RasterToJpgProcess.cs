using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Color = SixLabors.ImageSharp.Color;
using Image = SixLabors.ImageSharp.Image;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Size = SixLabors.ImageSharp.Size;

namespace FileForge.infrastructure.Process.CrossPlatform;

public sealed class RasterToJpgProcess : IConversionProcess<PngToJpgSettingsDTO>
{
    private readonly string _sourceFormat;
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public RasterToJpgProcess(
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
        ConversionCapability.NormalizeFormat(targetFormat) == "jpg";

    public PngToJpgSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(PngToJpgSettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<PngToJpgSettingsDTO>(
            processKey: ProcessKey,
            platform: _platformDetector.Current,
            overrides: request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.jpg"));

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

            using var background = new Image<Rgba32>(image.Width, image.Height, ResolveBackground(settings.BackgroundColorHex));
            background.Mutate(ctx => ctx.DrawImage(image, 1f));

            if (settings.StripMetadata)
            {
                background.Metadata.ExifProfile = null;
                background.Metadata.IccProfile = null;
                background.Metadata.XmpProfile = null;
            }

            var encoder = new JpegEncoder
            {
                Quality = settings.Quality
            };

            await background.SaveAsJpegAsync(outPath, encoder, ct);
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

    private static Rgba32 ResolveBackground(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            return Color.White.ToPixel<Rgba32>();

        try
        {
            return Color.ParseHex(hex).ToPixel<Rgba32>();
        }
        catch
        {
            return Color.White.ToPixel<Rgba32>();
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
