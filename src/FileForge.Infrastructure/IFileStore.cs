using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Infrastructure
{
    public interface IFileStore
    {
        Task<IJobScope> CreateJobScopeAsync(string inputPath, string targetFormat, CancellationToken cancellationToken = default);
    }
}
