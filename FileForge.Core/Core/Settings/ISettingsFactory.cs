using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings
{
    public enum PlatformId { Android, iOS, MacOS, Windows, Linux, Unknown }

    public interface ISettingsFactory
    {
        // Carga defaults + (stub JSON) + overrides (opcional), valida y devuelve TSettings
        TSettings GetFor<TSettings>(
            string processKey,
            PlatformId platform,
            IReadOnlyDictionary<string, string>? overrides = null
        );

        // Stubs por ahora (para futura UI de preferencias)
        void Save<TSettings>(string processKey, TSettings settings);
        void Reset(string processKey);
    }
}
