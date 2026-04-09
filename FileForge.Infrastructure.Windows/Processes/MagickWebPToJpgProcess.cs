using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using ImageMagick;

namespace FileForge.Infrastructure.Windows.Processes;

public sealed class MagickWebPToJpgProcess : IConversionProcess<WebPToJpgSettingsDTO>
{
    private readonly IConversionSettingsRegistry _settingsRegistry;
    private readonly IPlatformDetector _platformDetector;

    public MagickWebPToJpgProcess(IConversionSettingsRegistry settingsRegistry, IPlatformDetector platformDetector)
    {
        _settingsRegistry = settingsRegistry;
        _platformDetector = platformDetector;
    }

    public string ProcessKey => "image/webp->image/jpeg";

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Magick);

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsRegistry.GetFor<WebPToJpgSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.jpg"));

            using var image = new MagickImage(request.InputPath);

            if (settings.ResizeMaxPx is int max && max > 0)
            {
                var longest = Math.Max(image.Width, image.Height);
                if (longest > max)
                {
                    var scale = (double)max / longest;
                    image.Resize((uint)Math.Round(image.Width * scale), (uint)Math.Round(image.Height * scale));
                }
            }

            image.BackgroundColor = WindowsProcessPathHelper.ParseMagickColorOrDefault(settings.BackgroundColorHex, MagickColors.White);
            image.Alpha(AlphaOption.Remove);

            if (settings.StripMetadata)
                image.Strip();

            image.Format = MagickFormat.Jpeg;
            image.Quality = (uint)settings.Quality;

            switch (settings.Subsampling)
            {
                case JpegSubsampling.Subsampling444:
                    image.Settings.SetDefine(MagickFormat.Jpeg, "sampling-factor", "4:4:4");
                    break;
                case JpegSubsampling.Subsampling422:
                    image.Settings.SetDefine(MagickFormat.Jpeg, "sampling-factor", "4:2:2");
                    break;
                default:
                    image.Settings.SetDefine(MagickFormat.Jpeg, "sampling-factor", "4:2:0");
                    break;
            }

            await Task.Run(() => image.Write(outPath), ct);
            return ConversionResult.Successful(outPath, "OK");
        }
        catch (OperationCanceledException)
        {
            return ConversionResult.Failure(ErrorCodes.Unknown, "Operation canceled.");
        }
        catch (Exception ex)
        {
            return ConversionResult.Failure(ErrorCodes.AdapterFailure, ex.Message);
        }
    }
}
