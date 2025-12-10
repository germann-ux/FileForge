using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.infrastructure.Infrastructure.Services
{
    public sealed class RuntimePlatformDetector : IPlatformDetector
    {
        public PlatformId Current
        {
            get
            {
            #if ANDROID
            return PlatformId.Android;
            #elif IOS
            return PlatformId.iOS;
            #elif MACCATALYST
            return PlatformId.MacOS;
            #elif WINDOWS
            return PlatformId.Windows;
            #else
                // Aquí entran plataformas NO MAUI (Linux, consola, server, etc.)
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    return PlatformId.Windows;

                if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    return PlatformId.MacOS;

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    return PlatformId.Linux;

                // Si no se pudo detectar, fallback neutro
                return PlatformId.Unknown;
            #endif
            }
        }
    }

}
