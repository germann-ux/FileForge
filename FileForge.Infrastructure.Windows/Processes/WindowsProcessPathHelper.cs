using ImageMagick;

namespace FileForge.Infrastructure.Windows.Processes;

internal static class WindowsProcessPathHelper
{
    public static string EnsureUniquePath(string path)
    {
        if (!File.Exists(path))
            return path;

        var directory = Path.GetDirectoryName(path)!;
        var name = Path.GetFileNameWithoutExtension(path);
        var extension = Path.GetExtension(path);

        for (var index = 1; ; index++)
        {
            var candidate = Path.Combine(directory, $"{name} ({index}){extension}");
            if (!File.Exists(candidate))
                return candidate;
        }
    }

    public static MagickColor ParseMagickColorOrDefault(string? hex, MagickColor fallback)
    {
        if (string.IsNullOrWhiteSpace(hex))
            return fallback;

        try
        {
            return new MagickColor(hex);
        }
        catch
        {
            return fallback;
        }
    }
}
