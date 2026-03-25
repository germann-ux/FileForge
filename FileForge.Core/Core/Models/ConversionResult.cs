using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Models
{
    public sealed record ConversionResult(
        bool Success,
        string? OutputPath,
        string? ErrorCode = null,
        string? Message = null,
        IReadOnlyList<string>? OutputPaths = null
        ); 
}
