using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define un ambito de trabajo para un job de conversion.
    /// </summary>
    public interface IJobScope : IAsyncDisposable, IDisposable
    {
        string WorkDir { get; }                   // Carpeta temporal aislada
        string InputPath { get; }                 // Copia o enlace al input dentro de WorkDir
        string SuggestOutputPath(string extensionOrName); // Sugerir ruta (en WorkDir) para escribir salida
        string FinalizeOutput(string producedPath);       // Mueve/renombra a carpeta destino definida por la app
        IReadOnlyList<string> FinalizeOutputs(IEnumerable<string> producedPaths);
    }
}
