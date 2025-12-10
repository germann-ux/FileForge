using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Capabilities
{
    public sealed record ConversionCapability
        (
            string ProcessKey, 
            IReadOnlyList<string> Platforms, 
            bool RequiresNative
        ); 
}
