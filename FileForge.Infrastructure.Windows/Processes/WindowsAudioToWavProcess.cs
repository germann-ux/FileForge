using FFMpegCore;
using FFMpegCore.Enums;
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.VideoProcess;

namespace FileForge.Infrastructure.Windows.Processes;

public sealed class WindowsAudioToWavProcess : IConversionProcess<AudioToWavSettingsDTO>
{
    private readonly IConversionSettingsRegistry _settingsRegistry;
    private readonly IPlatformDetector _platformDetector;
    private readonly IFFmpegLocator _ffmpegLocator;

    public WindowsAudioToWavProcess(
        string processKey,
        IConversionSettingsRegistry settingsRegistry,
        IPlatformDetector platformDetector,
        IFFmpegLocator ffmpegLocator)
    {
        ProcessKey = processKey;
        _settingsRegistry = settingsRegistry;
        _platformDetector = platformDetector;
        _ffmpegLocator = ffmpegLocator;
    }

    public string ProcessKey { get; }

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Ffmpeg);

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsRegistry.GetFor<AudioToWavSettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var workDir = Path.GetDirectoryName(request.InputPath)!;
            if (!WindowsFfmpegProcessSupport.TryCreateOptions(_ffmpegLocator, workDir, out var ffOptions, out var error))
                return error!;

            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.wav"));

            await FFMpegArguments
                .FromFileInput(request.InputPath)
                .OutputToFile(outPath, false, options =>
                {
                    options
                        .DisableChannel(Channel.Video)
                        .WithAudioCodec("pcm_s16le")
                        .WithAudioSamplingRate(settings.SampleRateHz)
                        .ForceFormat("wav")
                        .WithCustomArgument($"-ac {settings.Channels}");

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
