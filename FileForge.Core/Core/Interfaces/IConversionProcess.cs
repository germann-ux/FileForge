using FileForge.Core.Core.Capabilities;
using FileForge.Core.Core.Models;

namespace FileForge.Core.Core.Interfaces;

public interface IConversionProcess
{
    ConversionCapability Capability => ConversionCapability.FromProcessKey(ProcessKey);
    ConversionExecutionDescriptor Execution => ConversionExecutionDescriptor.Universal(
        processKey: ProcessKey,
        backend: ConversionBackendKind.ImageSharp,
        platforms: Capability.Platforms,
        requiresNative: Capability.RequiresNative);
    string ProcessKey { get; }
    Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default);
}
