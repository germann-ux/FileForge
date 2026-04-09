namespace FileForge.Core.Core.Formats;

public static class FileFormat
{
    public static string Normalize(string format)
    {
        if (string.IsNullOrWhiteSpace(format))
            return string.Empty;

        return format.Trim().ToLowerInvariant() switch
        {
            "jpeg" => "jpg",
            var value when value.StartsWith("audio/") => Normalize(value["audio/".Length..]),
            var value when value.StartsWith("image/") => Normalize(value["image/".Length..]),
            var value when value.StartsWith("video/") => Normalize(value["video/".Length..]),
            var value when value.StartsWith("application/") => Normalize(value["application/".Length..]),
            _ => format.Trim().ToLowerInvariant()
        };
    }

    public static string ToDisplay(string format) =>
        Normalize(format).ToUpperInvariant();

    public static bool Matches(string left, string right) =>
        Normalize(left) == Normalize(right);
}
