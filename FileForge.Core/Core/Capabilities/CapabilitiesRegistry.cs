using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// dios, odio programar xddd
namespace FileForge.Core.Core.Capabilities
{
    public static class CapabilitiesRegistry
    {
        // lista minima, por ahora
        private static readonly List<ConversionCapability> _capabilities =
        [
            new ConversionCapability(
            ProcessKey: "image/png->image/jpeg",
            Platforms: ["Android", "iOS", "Windows", "MacOS"],
            RequiresNative: false
        )
        ]; 

        public static IReadOnlyList<ConversionCapability> GetAll() => _capabilities;

        // busqueda rapida:
        public static ConversionCapability? 
            GetByProcessKey(string processKey) =>
            _capabilities.FirstOrDefault
            (c => c.ProcessKey.Equals
            (processKey, StringComparison.OrdinalIgnoreCase));
    }
}
