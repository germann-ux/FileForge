using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Models
{
    public sealed record ConversionRequest(
    string InputPath,
    string? TargetFormat = null,
    IReadOnlyDictionary<string, string>? Overrides = null
);
}
