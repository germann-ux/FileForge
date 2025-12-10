using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Interfaces
{
    /// <summary>
    /// Interfaz que sirve como abstraccion de IO para aislar carpetas de trabajo y operaciones de archivo.
    /// </summary>
    public interface IFileStore
    {
        Task<IJobScope> CreateJobScopeAsync(
            string InputPath,
            string TargetFormat,
            CancellationToken cancellationToken = default
            ); 
    }
}
