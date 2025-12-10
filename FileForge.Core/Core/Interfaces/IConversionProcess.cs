// FileForge.Core.Interfaces
using FileForge.Core.Core.Models;

namespace FileForge.Core.Core.Interfaces
{
    public interface IConversionProcess
    {
        string ProcessKey { get; }
        bool CanHandle(string sourceFormat, string targetFormat);

        // Sin settings aquí: cada proceso los obtiene internamente
        Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default);
    }
}
