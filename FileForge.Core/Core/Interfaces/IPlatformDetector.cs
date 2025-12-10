using FileForge.Core.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    public interface IPlatformDetector
    {
        PlatformId Current { get; }
    }
}
