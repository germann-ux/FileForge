// FileForge.Core.Interfaces
using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Models; 

namespace FileForge.Core.Core.Interfaces
{
    public interface IConversionProcess<TSettings> : IConversionProcess
    {
        TSettings GetDefaults(PlatformId platform);
        void Validate(TSettings settings, PlatformId platform);
    }
}
