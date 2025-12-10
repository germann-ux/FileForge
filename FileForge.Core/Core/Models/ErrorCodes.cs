using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Models
{
    /// <summary>
    /// Clase estatica que define codigos de error estandarizados.
    /// </summary>
    public static class ErrorCodes
    {
        public const string UnsupportedFormat = "UnsupportedFormat";
        public const string CorruptFile = "CorruptFile";
        public const string AdapterFailure = "AdapterFailure";   // Magick/FFmpeg/Syncfusion falló
        public const string OutOfSpace = "OutOfSpace";
        public const string PermissionDenied = "PermissionDenied";
        public const string Unknown = "Unknown";
        public const string UnsupportedPlatform = "UnsupportedPlatform"; 
    }
}
