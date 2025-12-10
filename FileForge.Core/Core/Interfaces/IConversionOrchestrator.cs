using FileForge.Core.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    public interface IConversionOrchestrator
    {
        Task<ConversionResult> RunAsync(
            ConversionRequest request,
            CancellationToken cancellationToken = default
            ); 
    }
}
