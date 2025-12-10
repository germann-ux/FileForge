using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using System.Runtime.InteropServices;

namespace FileForge.infrastructure.Infrastructure.Services; 

public sealed class FfmpegLocator : IFFmpegLocator
{
    public string GetBinaryPath()
    {
        // 1) Variable de entorno explícita
        var env = Environment.GetEnvironmentVariable("FFMPEG_PATH");
        if (!string.IsNullOrWhiteSpace(env) && File.Exists(env))
            return env;

        // 2) En PATH del sistema
        var exe = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "ffmpeg.exe" : "ffmpeg";
        var which = FindOnPath(exe);
        if (which is not null) return which;

        // 3) En una carpeta local por RID (ej. FileForge/Resources/Tools/win-x64/ffmpeg.exe)
        var rid = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "win-x64"
                : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "osx-arm64"
                : "linux-x64";
          
        var local = Path.Combine(AppContext.BaseDirectory, "Resources", "Tools", rid, exe);
        if (File.Exists(local)) return local;

        // 4) Último recurso: nombre a secas (dejar que el wrapper lo resuelva/fracase con mensaje)
        return exe;
    }

    private static string? FindOnPath(string exeName)
    {
        var paths = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        foreach (var p in paths)
        {
            var candidate = Path.Combine(p, exeName);
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }
}
