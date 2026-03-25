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

namespace FileForge.infrastructure.Process.CrossPlatform
{
    public sealed class JpgToWebP : IConversionProcess<JpgToWebPSettingsDTO>
    {
        private readonly IConversionSettingsRegistry _settingsRegistry;
        private readonly IPlatformDetector _platformDetector;

        public JpgToWebP(IConversionSettingsRegistry settingsRegistry, IPlatformDetector platformDetector)
        {
            _settingsRegistry = settingsRegistry;
            _platformDetector = platformDetector;
        }

        public string ProcessKey => "image/jpeg->image/webp";

        public async Task<ConversionResult> ConvertAsync(
            ConversionRequest request,
            CancellationToken ct = default)
        {
            var platform = _platformDetector.Current;

            var settings = _settingsRegistry.GetFor<JpgToWebPSettingsDTO>(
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
