#if WINDOWS
using FFMpegCore;
using FFMpegCore.Enums;
using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.VideoProcess;

namespace FileForge.Process.WindowsExtended;

public sealed class WindowsFfmpegToMp3Process : IConversionProcess<AudioToMp3SettingsDTO>
{
    private readonly string _sourceFormat;
    private readonly ISettingsFactory _settingsFactory;
    private readonly IPlatformDetector _platformDetector;
    private readonly IFFmpegLocator _ffmpegLocator;

    public WindowsFfmpegToMp3Process(
        string sourceFormat,
        string processKey,
        ISettingsFactory settingsFactory,
        IPlatformDetector platformDetector,
        IFFmpegLocator ffmpegLocator)
    {
        _sourceFormat = ConversionCapability.NormalizeFormat(sourceFormat);
        ProcessKey = processKey;
        _settingsFactory = settingsFactory;
        _platformDetector = platformDetector;
        _ffmpegLocator = ffmpegLocator;
    }

    public string ProcessKey { get; }

    public ConversionExecutionDescriptor Execution =>
        ConversionExecutionDescriptor.WindowsExtended(ProcessKey, ConversionBackendKind.Ffmpeg);

    public bool CanHandle(string sourceFormat, string targetFormat) =>
        ConversionCapability.NormalizeFormat(sourceFormat) == _sourceFormat &&
        ConversionCapability.NormalizeFormat(targetFormat) == "mp3";

    public AudioToMp3SettingsDTO GetDefaults(PlatformId platform) => new();

    public void Validate(AudioToMp3SettingsDTO settings, PlatformId platform) => settings.Clamp();

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default)
    {
        var settings = _settingsFactory.GetFor<AudioToMp3SettingsDTO>(ProcessKey, _platformDetector.Current, request.Overrides);

        try
        {
            var binaryPath = _ffmpegLocator.GetBinaryPath();
            if (Path.IsPathRooted(binaryPath) && !File.Exists(binaryPath))
                return new(false, null, ErrorCodes.AdapterFailure, $"FFmpeg no encontrado: {binaryPath}");

            var workDir = Path.GetDirectoryName(request.InputPath)!;
            var fileNameNoExt = Path.GetFileNameWithoutExtension(request.InputPath);
            var outPath = WindowsProcessPathHelper.EnsureUniquePath(Path.Combine(workDir, $"{fileNameNoExt}.mp3"));

            var binaryFolder = Path.IsPathRooted(binaryPath)
                ? Path.GetDirectoryName(binaryPath) ?? string.Empty
                : string.Empty;

            var ffOptions = new FFOptions
            {
                BinaryFolder = binaryFolder,
                TemporaryFilesFolder = workDir,
                WorkingDirectory = workDir
            };

            await FFMpegArguments
                .FromFileInput(request.InputPath)
                .OutputToFile(outPath, false, options => options
                    .DisableChannel(Channel.Video)
                    .WithAudioCodec(AudioCodec.LibMp3Lame)
                    .WithAudioBitrate(settings.BitrateKbps)
                    .ForceFormat("mp3"))
                .ProcessAsynchronously(false, ffOptions);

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
