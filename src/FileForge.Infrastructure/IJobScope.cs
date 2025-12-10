using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Infrastructure
{
    public interface IJobScope : IDisposable
    {
        string InputPath { get; }
        string WorkDir { get; }
        string FinalizeOutput(string tempOutputPath);
    }
}
