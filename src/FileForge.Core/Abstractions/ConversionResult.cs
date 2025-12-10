using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Core.Abstractions
{
    public record ConversionResult(
        bool Success,
        string? OutputPath = null,
        string? ErrorCode = null, 
        string? Message = null
        ); 
}
