using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;

namespace FileForge.infrastructure.Conversions;

public sealed class ConversionProcessSelector : IConversionProcessSelector
{
    private readonly IReadOnlyList<IConversionProcess> _processes;
    private readonly PlatformId _currentPlatform;

    public ConversionProcessSelector(
        IEnumerable<IConversionProcess> processes,
        IPlatformDetector platformDetector)
    {
        _processes = processes.ToArray();
        _currentPlatform = platformDetector.Current;
    }

    public IConversionProcess? Select(string sourceFormat, string targetFormat)
    {
        var normalizedSource = ConversionCapability.NormalizeFormat(sourceFormat);
        var normalizedTarget = ConversionCapability.NormalizeFormat(targetFormat);

        return _processes
            .Where(p => p.Execution.Supports(_currentPlatform))
            .Where(p => p.Capability.Matches(normalizedSource, normalizedTarget))
            .OrderByDescending(p =>
                p.Execution.Profile == ConversionProfile.WindowsExtended &&
                _currentPlatform == PlatformId.Windows)
            .ThenByDescending(p => p.Execution.Priority)
            .FirstOrDefault();
    }
}
