using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define los ajustes de conversion Por defecto, mapeables desde JSON.
    /// </summary>
    public interface ISettings
    {
        byte JpegQuality { get; }      // 1..100 (p.ej. 90)
        int Mp3BitrateKbps { get; }   // 96..320 (p.ej. 192)
        int Mp4Crf { get; }           // 18..28 (p.ej. 20-23)
        bool OverwriteExisting { get; } // True=Reemplazar, False=Renombrar
    }
}
