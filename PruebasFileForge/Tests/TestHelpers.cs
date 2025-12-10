using FileForge.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Tests
{
    public static class TestHelpers
    {
        // Convención de nombres para archivos Stub JSON de configuración:
        //  - Cada proceso se guarda como "<processKey>.stub.json"
        //  - El processKey se normaliza así:
        //      "image/png->image/jpeg"   →   "image_png__image_jpeg.stub.json"
        //    Reglas de normalización:
        //      "/"   →   "_"
        //      "->"  →   "__"
        //
        // Ejemplo:
        //   ProcessKey: "audio/wav->audio/mp3"
        //   Archivo:    "audio_wav__audio_mp3.stub.json"
        //
        // Ubicación estándar:  Tests/Configs/

        private static string NormalizeProcessKey(string processKey)
        {
            // "image/png->image/jpeg" → "image_png__image_jpeg"
            return processKey.Replace("/", "_").Replace("->", "__");
        }

        public static Func<string, PlatformId, string?> StubResolver(string baseDir)
            => (processKey, platform) =>
            {
                var fileName = $"{NormalizeProcessKey(processKey)}.stub.json";
                return Path.Combine(baseDir, "Tests", "Configs", fileName);
            };
    }
}
