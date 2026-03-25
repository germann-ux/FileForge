#if WINDOWS
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using ImageMagick;

namespace FileForge.Process.WindowsExtended;

public sealed class MagickJpgToWebPProcess : IConversionProcess<JpgToWebPSettingsDTO>
{
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public MagickJpgToWebPProcess(ISettingsFactory settingsFactory, IPlatformDetector platformDetector)
    {
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
    }

    public string ProcessKey => "image/jpeg->image/webp";

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Magick);

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        ConversionCapability.NormalizeFormat(sourceFormat) == "jpg" &&
        ConversionCapability.NormalizeFormat(targetFormat) == "webp";

    public JpgToWebPSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(JpgToWebPSettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<JpgToWebPSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.webp"));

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

            image.Format = MagickFormat.WebP;

            if (settings.Lossless)
                image.Settings.SetDefine(MagickFormat.WebP, "lossless", "true");
            else
                image.Quality = (uint)settings.Quality;

            image.Settings.SetDefine(MagickFormat.WebP, "method", settings.Method.ToString());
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
