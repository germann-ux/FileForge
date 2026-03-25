using FileForge.Core.Core.Settings;

namespace FileForge.Core.Core.Capabilities;

public sealed record ConversionExecutionDescriptor(
    string ProcessKey,
    ConversionProfile Profile,
    ConversionBackendKind Backend,
    IReadOnlyList<PlatformId> Platforms,
    bool RequiresNative,
    int Priority)
{
    public bool Supports(PlatformId platform) => Platforms.Contains(platform);

    public static ConversionExecutionDescriptor Universal(
        string processKey,
        ConversionBackendKind backend = ConversionBackendKind.ImageSharp,
        IReadOnlyList<PlatformId>? platforms = null,
        bool requiresNative = false,
        int priority = 0) =>
        new(
            processKey,
            ConversionProfile.Universal,
            backend,
            platforms ?? DefaultPlatforms(),
            requiresNative,
            priority);

    public static ConversionExecutionDescriptor WindowsExtended(
        string processKey,
        ConversionBackendKind backend,
        bool requiresNative = true,
        int priority = 100) =>
        new(
            processKey,
            ConversionProfile.WindowsExtended,
            backend,
            [PlatformId.Windows],
            requiresNative,
            priority);

    private static IReadOnlyList<PlatformId> DefaultPlatforms() =>
        [PlatformId.Android, PlatformId.iOS, PlatformId.MacOS, PlatformId.Windows, PlatformId.Linux];
}
