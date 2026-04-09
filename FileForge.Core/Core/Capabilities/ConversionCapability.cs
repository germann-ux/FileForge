using FileForge.Core.Core.Formats;
using FileForge.Core.Core.Settings;

namespace FileForge.Core.Core.Capabilities;

public sealed record ConversionCapability(
    string ProcessKey,
    string SourceFormat,
    string TargetFormat,
    IReadOnlyList<PlatformId> Platforms,
    bool RequiresNative)
{
    public string SourceLabel => ToDisplayFormat(SourceFormat);
    public string TargetLabel => ToDisplayFormat(TargetFormat);

    public bool Supports(PlatformId platform) =>
        Platforms.Contains(platform);

    public bool Matches(string sourceFormat, string targetFormat) =>
        FileFormat.Matches(sourceFormat, SourceFormat) &&
        FileFormat.Matches(targetFormat, TargetFormat);

    public static ConversionCapability Image(
        string sourceFormat,
        string targetFormat,
        IReadOnlyList<PlatformId>? platforms = null,
        bool requiresNative = false)
    {
        var normalizedSource = NormalizeFormat(sourceFormat);
        var normalizedTarget = NormalizeFormat(targetFormat);

        return new(
            ProcessKey: $"image/{normalizedSource}->image/{normalizedTarget}",
            SourceFormat: normalizedSource,
            TargetFormat: normalizedTarget,
            Platforms: platforms ?? DefaultPlatforms(),
            RequiresNative: requiresNative);
    }

    public static ConversionCapability FromProcessKey(
        string processKey,
        IReadOnlyList<PlatformId>? platforms = null,
        bool requiresNative = false)
    {
        var parts = processKey.Split("->", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
            throw new ArgumentException($"ProcessKey invalido: {processKey}", nameof(processKey));

        return new(
            ProcessKey: processKey,
            SourceFormat: NormalizeFormat(parts[0]),
            TargetFormat: NormalizeFormat(parts[1]),
            Platforms: platforms ?? DefaultPlatforms(),
            RequiresNative: requiresNative);
    }

    public static string NormalizeFormat(string format) =>
        FileFormat.Normalize(format);

    private static string ToDisplayFormat(string format) =>
        FileFormat.ToDisplay(format);

    private static IReadOnlyList<PlatformId> DefaultPlatforms() =>
        [PlatformId.Android, PlatformId.iOS, PlatformId.MacOS, PlatformId.Windows, PlatformId.Linux];
}
