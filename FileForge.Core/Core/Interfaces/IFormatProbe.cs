using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define un detector de formatos de archivo. extension es fallback
    /// </summary>
    public interface IFormatProbe
    {
        /// <summary>
        /// retorna el formato detectado en minusculas
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        string DetectFormat(string filePath);
    }
}
