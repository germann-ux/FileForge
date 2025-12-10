using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Core.Abstractions
{
    public interface IConversionOrchestrator
    {
        Task<ConversionResult> RunAsync(ConversionRequest request, CancellationToken cancellationToken = default);
    }
}
