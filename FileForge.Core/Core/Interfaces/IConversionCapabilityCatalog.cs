using FileForge.Core.Core.Capabilities;

namespace FileForge.Core.Core.Interfaces;

public interface IConversionCapabilityCatalog
{
    IReadOnlyList<ConversionCapability> GetAll();
    IReadOnlyList<ConversionCapability> GetForSource(string sourceFormat);
    IReadOnlyList<string> GetTargetFormatsFor(string sourceFormat);
}
