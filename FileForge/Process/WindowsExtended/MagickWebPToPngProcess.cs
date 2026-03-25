#if WINDOWS
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using ImageMagick;

namespace FileForge.Process.WindowsExtended;

public sealed class MagickWebPToPngProcess : IConversionProcess<WebPToPngSettingsDTO>
{
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public MagickWebPToPngProcess(ISettingsFactory settingsFactory, IPlatformDetector platformDetector)
    {
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
    }

    public string ProcessKey => "image/webp->image/png";

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Magick);

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        ConversionCapability.NormalizeFormat(sourceFormat) == "webp" &&
        ConversionCapability.NormalizeFormat(targetFormat) == "png";

    public WebPToPngSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(WebPToPngSettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<WebPToPngSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.png"));

            using var image = new MagickImage(request.InputPath);

            if (settings.ResizeMaxPx is int max && max > 0)
            {
                var longest = Math.Max(image.Width, image.Height);
                if (longest > max)
                {
                    double scale = (double)max / longest;
                    image.Resize((uint)Math.Round(image.Width * scale), (uint)Math.Round(image.Height * scale));
                }
            }

            if (settings.StripMetadata)
                image.Strip();

            image.Format = MagickFormat.Png;
            image.Settings.Compression = (CompressionMethod)settings.CompressionLevel;

            if (!settings.PreserveAlpha)
            {
                image.BackgroundColor = MagickColors.White;
                image.Alpha(AlphaOption.Remove);
            }

            if (settings.ReducePalette)
            {
                        image.Quantize(new QuantizeSettings
                        {
                            Colors = 256
                        });
            }

            await Task.Run(() => image.Write(outPath), ct);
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
}
#endif
