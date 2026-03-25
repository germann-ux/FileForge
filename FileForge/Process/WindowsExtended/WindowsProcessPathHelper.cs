#if WINDOWS
using ImageMagick;

namespace FileForge.Process.WindowsExtended;

internal static class WindowsProcessPathHelper
{
    public static string EnsureUniquePath(string path)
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
#endif
