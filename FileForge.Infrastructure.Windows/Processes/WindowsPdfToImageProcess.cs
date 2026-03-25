using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.DocumentsProcess;
using PdfiumViewer;
using System.Drawing.Imaging;

namespace FileForge.Infrastructure.Windows.Processes;

public sealed class WindowsPdfToImageProcess : IConversionProcess<PdfToImageSettingsDTO>
{
    private readonly IConversionSettingsRegistry _settingsRegistry;
    private readonly IPlatformDetector _platformDetector;

    public WindowsPdfToImageProcess(
        string processKey,
        IConversionSettingsRegistry settingsRegistry,
        IPlatformDetector platformDetector)
    {
        ProcessKey = processKey;
        _settingsRegistry = settingsRegistry;
        _platformDetector = platformDetector;
    }

    public string ProcessKey { get; }

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Pdfium);

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsRegistry.GetFor<PdfToImageSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var targetFormat = ConversionCapability.FromProcessKey(ProcessKey).TargetFormat;
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var producedPaths = new List<string>();

            using var document = PdfDocument.Load(request.InputPath);

            for (var pageIndex = 0; pageIndex < document.PageCount; pageIndex++)
            {
                ct.ThrowIfCancellationRequested();

                var pageSize = document.PageSizes[pageIndex];
                var width = Math.Max(1, (int)Math.Ceiling(pageSize.Width * settings.Dpi / 72f));
                var height = Math.Max(1, (int)Math.Ceiling(pageSize.Height * settings.Dpi / 72f));
                var outPath = WindowsProcessPathHelper.EnsureUniquePath(
                    Path.Combine(workDir, $"{fileNameNoExt}_page_{pageIndex + 1:D3}.{targetFormat}"));

                using var image = document.Render(pageIndex, width, height, settings.Dpi, settings.Dpi, true);

                await Task.Run(() =>
                {
                    if (targetFormat == "png")
                    {
                        image.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
                        return;
                    }

                    var encoder = ImageCodecInfo.GetImageEncoders().First(codec => codec.MimeType == "image/jpeg");
                    using var encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, settings.Quality);
                    image.Save(outPath, encoder, encoderParams);
                }, ct);

                producedPaths.Add(outPath);
            }

            return ConversionResult.Successful(
                producedPaths,
                $"Generadas {producedPaths.Count} páginas.");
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
