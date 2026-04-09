using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Interfaces;

namespace FileForge.infrastructure.Conversions;

public sealed class ConversionCapabilityCatalog : IConversionCapabilityCatalog
{
    private readonly IReadOnlyList<ConversionCapability> _capabilities;

    public ConversionCapabilityCatalog(
        IEnumerable<IConversionProcess> processes,
        IPlatformDetector platformDetector)
    {
        _capabilities = processes
            .Where(p => p.Execution.Supports(platformDetector.Current))
            .Select(p => p.Capability)
            .DistinctBy(c => $"{c.SourceFormat}->{c.TargetFormat}")
            .OrderBy(c => c.SourceFormat)
            .ThenBy(c => c.TargetFormat)
            .ToArray();
    }

    public IReadOnlyList<ConversionCapability> GetAll() => _capabilities;

    public IReadOnlyList<ConversionCapability> GetForSource(string sourceFormat)
    {
        var normalized = ConversionCapability.NormalizeFormat(sourceFormat);

        return _capabilities
            .Where(c => c.SourceFormat == normalized)
            .ToArray();
    }

    public IReadOnlyList<string> GetTargetFormatsFor(string sourceFormat) =>
        GetForSource(sourceFormat)
            .Select(c => c.TargetFormat)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(format => format)
            .ToArray();
}
