#if WINDOWS
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.DocumentsProcess;
using PdfiumViewer;
using System.Drawing.Imaging;

namespace FileForge.Process.WindowsExtended;

public sealed class WindowsPdfToImageProcess : IConversionProcess<PdfToImageSettingsDTO>
{
    private readonly string _targetFormat;
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;

    public WindowsPdfToImageProcess(
        string targetFormat,
        string processKey,
        ISettingsFactory settingsFactory,
        IPlatformDetector platformDetector)
    {
        _targetFormat = ConversionCapability.NormalizeFormat(targetFormat);
        ProcessKey = processKey;
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
    }

    public string ProcessKey { get; }

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Pdfium);

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        ConversionCapability.NormalizeFormat(sourceFormat) == "pdf" &&
        ConversionCapability.NormalizeFormat(targetFormat) == _targetFormat;

    public PdfToImageSettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(PdfToImageSettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<PdfToImageSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var producedPaths = new List<string>();

            using var document = PdfDocument.Load(request.InputPath);

            for (int pageIndex = 0; pageIndex < document.PageCount; pageIndex++)
            {
                ct.ThrowIfCancellationRequested();

                var pageSize = document.PageSizes[pageIndex];
                var width = Math.Max(1, (int)Math.Ceiling(pageSize.Width * settings.Dpi / 72f));
                var height = Math.Max(1, (int)Math.Ceiling(pageSize.Height * settings.Dpi / 72f));
                var outPath = WindowsProcessPathHelper.EnsureUniquePath(
                    Path.Combine(workDir, $"{fileNameNoExt}_page_{pageIndex + 1:D3}.{_targetFormat}"));

                using var image = document.Render(pageIndex, width, height, settings.Dpi, settings.Dpi, true);

                await Task.Run(() =>
                {
                    if (_targetFormat == "png")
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

            return new ConversionResult(
                true,
                producedPaths.FirstOrDefault(),
                null,
                $"Generadas {producedPaths.Count} páginas.",
                producedPaths);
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
