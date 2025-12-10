using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using ResizeMode = SixLabors.ImageSharp.Processing.ResizeMode;
using Size = SixLabors.ImageSharp.Size;
using Image = SixLabors.ImageSharp.Image;

#if WINDOWS
using ImageMagick;
#endif

namespace FileForge.infrastructure.Process.CrossPlatform
{
    public sealed class JpgToWebP : IConversionProcess<JpgToWebPSettingsDTO>
    {
        private readonly ISettingsFactory _settingsFactory;
        private readonly IPlatformDetector _platformDetector;

        public JpgToWebP(ISettingsFactory settingsFactory, IPlatformDetector platformDetector)
        {
            _settingsFactory = settingsFactory;
            _platformDetector = platformDetector;
        }

        public string ProcessKey => "image/jpeg->image/webp";

        public bool CanHandle(string sourceFormat, string targetFormat) =>
            (sourceFormat.Equals("jpg", StringComparison.OrdinalIgnoreCase) ||
             sourceFormat.Equals("jpeg", StringComparison.OrdinalIgnoreCase)) &&
             targetFormat.Equals("webp", StringComparison.OrdinalIgnoreCase);

        public JpgToWebPSettingsDTO GetDefaults(PlatformId platform) => new();

        public void Validate(JpgToWebPSettingsDTO settings, PlatformId platform) => settings.Clamp();

        public async Task<ConversionResult> ConvertAsync(
            ConversionRequest request,
            CancellationToken ct = default)
        {
            var platform = _platformDetector.Current;

            var settings = _settingsFactory.GetFor<JpgToWebPSettingsDTO>(
                processKey: ProcessKey,
                platform: platform,
                overrides: request.Overrides
            );

            return await ConvertCoreAsync(request, settings, ct);
        }

        private async Task<ConversionResult> ConvertCoreAsync(
            ConversionRequest request,
            JpgToWebPSettingsDTO settings,
            CancellationToken ct)
        {
            try
            {
                var workDir = Path.GetDirectoryName(request.InputPath)!;
                var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
                var outPath = EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.webp"));

#if WINDOWS
                // ============================
                // DESKTOP: Magick.NET
                // ============================
                using (var image = new MagickImage(request.InputPath))
                {
                    // Resize opcional
                    if (settings.ResizeMaxPx is int max && max > 0)
                    {
                        var longest = Math.Max(image.Width, image.Height);
                        if (longest > max)
                        {
                            double scale = (double)max / longest;
                            int newWidth = (int)Math.Round(image.Width * scale);
                            int newHeight = (int)Math.Round(image.Height * scale);
                            image.Resize(newWidth, newHeight);
                        }
                    }

                    if (settings.StripMetadata)
                        image.Strip();

                    image.Format = MagickFormat.WebP;

                    if (settings.Lossless)
                    {
                        image.Settings.SetDefine(MagickFormat.WebP, "lossless", "true");
                    }
                    else
                    {
                        image.Quality = settings.Quality;
                    }

                    // method 0–6 (velocidad/calidad)
                    image.Settings.SetDefine(MagickFormat.WebP, "method", settings.Method.ToString());

                    await Task.Run(() => image.Write(outPath), ct);
                }
#else
                // ============================
                // CROSS-PLATFORM: ImageSharp
                // ============================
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

                var encoder = new WebpEncoder
                {
                    FileFormat = settings.Lossless
                        ? WebpFileFormatType.Lossless
                        : WebpFileFormatType.Lossy,
                    Quality = settings.Quality,
                    Method = (WebpEncodingMethod)settings.Method
                };

                await image.SaveAsWebpAsync(outPath, encoder, ct);
#endif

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
