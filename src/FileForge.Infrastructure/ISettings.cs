using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Infrastructure
{
    public interface ISettings
    {
        int JpegQuality { get; }
        int Mp3BitrateKbps { get; }
        int Mp4Crf { get; }
    }
}
