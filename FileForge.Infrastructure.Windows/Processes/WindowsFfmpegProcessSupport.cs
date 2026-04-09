using FFMpegCore;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;

namespace FileForge.Infrastructure.Windows.Processes;

internal static class WindowsFfmpegProcessSupport
{
    public static bool TryCreateOptions(
        IFFmpegLocator ffmpegLocator,
        string workDir,
        out FFOptions options,
        out ConversionResult? error)
    {
        var binaryPath = ffmpegLocator.GetBinaryPath();
        if (Path.IsPathRooted(binaryPath) && !File.Exists(binaryPath))
        {
            options = new FFOptions();
            error = ConversionResult.Failure(ErrorCodes.AdapterFailure, $"FFmpeg no encontrado: {binaryPath}");
            return false;
        }

        var binaryFolder = Path.IsPathRooted(binaryPath)
            ? Path.GetDirectoryName(binaryPath) ?? string.Empty
            : string.Empty;

        options = new FFOptions
        {
            BinaryFolder = binaryFolder,
            TemporaryFilesFolder = workDir,
            WorkingDirectory = workDir
        };
        error = null;
        return true;
    }
}
