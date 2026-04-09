using FFMpegCore;
using FFMpegCore.Enums;
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.VideoProcess;

namespace FileForge.Infrastructure.Windows.Processes;

public sealed class WindowsMovToMp4Process : IConversionProcess<VideoToMp4SettingsDTO>
{
    private readonly IConversionSettingsRegistry _settingsRegistry;
    private readonly IPlatformDetector _platformDetector;
    private readonly IFFmpegLocator _ffmpegLocator;

    public WindowsMovToMp4Process(
        IConversionSettingsRegistry settingsRegistry,
        IPlatformDetector platformDetector,
        IFFmpegLocator ffmpegLocator)
    {
        _settingsRegistry = settingsRegistry;
        _platformDetector = platformDetector;
        _ffmpegLocator = ffmpegLocator;
    }

    public string ProcessKey => "video/mov->video/mp4";

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Ffmpeg);

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsRegistry.GetFor<VideoToMp4SettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            if (!WindowsFfmpegProcessSupport.TryCreateOptions(_ffmpegLocator, workDir, out var ffOptions, out var error))
                return error!;

            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.mp4"));

            await FFMpegArguments
                .FromFileInput(request.InputPath)
                .OutputToFile(outPath, false, options =>
                {
                    options
                        .WithVideoCodec(VideoCodec.LibX264)
                        .WithConstantRateFactor(settings.Crf)
                        .WithAudioCodec(AudioCodec.Aac)
                        .WithAudioBitrate(settings.AudioBitrateKbps)
                        .ForceFormat("mp4");

                    if (settings.FastStart)
                        options.WithFastStart();

                    if (settings.StripMetadata)
                        options.WithCustomArgument("-map_metadata -1");
                })
                .ProcessAsynchronously(false, ffOptions);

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
