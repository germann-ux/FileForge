using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    /// <summary>
    /// Abstraccion para localizar la ruta del ejecutable ffmpeg.
    /// </summary>
    public interface IFFmpegLocator
    {
        string GetBinaryPath();
    }
}
