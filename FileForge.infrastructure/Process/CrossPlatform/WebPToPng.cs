using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Size = SixLabors.ImageSharp.Size;
using Color = SixLabors.ImageSharp.Color;
using Image = SixLabors.ImageSharp.Image;

namespace FileForge.infrastructure.Process.CrossPlatform
{
    public sealed class WebPToPng : IConversionProcess<WebPToPngSettingsDTO>
    {
        private readonly ISettingsFactory _settingsFactory;
        private readonly IPlatformDetector _platformDetector;

        public WebPToPng(ISettingsFactory settingsFactory, IPlatformDetector platformDetector)
        {
            _settingsFactory = settingsFactory;
            _platformDetector = platformDetector;
        }

        public string ProcessKey => "image/webp->image/png";

        public bool CanHandle(string sourceFormat, string targetFormat) =>
            sourceFormat.Equals("webp", StringComparison.OrdinalIgnoreCase) &&
            targetFormat.Equals("png", StringComparison.OrdinalIgnoreCase);

        public WebPToPngSettingsDTO GetDefaults(PlatformId platform) => new();

        public void Validate(WebPToPngSettingsDTO settings, PlatformId platform) => settings.Clamp();

        public async Task<ConversionResult> ConvertAsync(
            ConversionRequest request,
            CancellationToken ct = default)
        {
            var platform = _platformDetector.Current;

            var settings = _settingsFactory.GetFor<WebPToPngSettingsDTO>(
                processKey: ProcessKey,
                platform: platform,
                overrides: request.Overrides
            );

            return await ConvertCoreAsync(request, settings, ct);
        }

        private async Task<ConversionResult> ConvertCoreAsync(
            ConversionRequest request,
            WebPToPngSettingsDTO settings,
            CancellationToken ct)
        {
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

                if (!settings.PreserveAlpha)
                {
                    // Componer sobre blanco para quitar transparencia
                    using var flattened = new Image<Rgba32>(image.Width, image.Height, Color.White.ToPixel<Rgba32>());
                    flattened.Mutate(ctx => ctx.DrawImage(image, 1f));

                    var encoderNoAlpha = new PngEncoder
                    {
                        CompressionLevel = (PngCompressionLevel)settings.CompressionLevel,
                        ColorType = PngColorType.Rgb
                    };

                    await flattened.SaveAsPngAsync(outPath, encoderNoAlpha, ct);
                }
                else
                {
                    var encoder = new PngEncoder
                    {
                        CompressionLevel = (PngCompressionLevel)settings.CompressionLevel,
                        ColorType = PngColorType.Rgb
                    };

                    await image.SaveAsPngAsync(outPath, encoder, ct);
                }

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
}
