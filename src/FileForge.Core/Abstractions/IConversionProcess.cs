using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Core.Abstractions
{
    public interface IConversionProcess
    {
        bool CanHandle(string sourceFormat, string targetFormat); 
        Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default);
    }
}
