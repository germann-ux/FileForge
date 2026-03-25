namespace FileForge.Core.Core.Settings;

public interface IConversionSettingsRegistry
{
    ConversionSettingsDescriptor? Find(string processKey);
    Type? ResolveSettingsType(string processKey);
    object? CreateDefault(string processKey, PlatformId platform);
    object? GetFor(string processKey, PlatformId platform, IReadOnlyDictionary<string, string>? overrides = null);
    TSettings GetFor<TSettings>(string processKey, PlatformId platform, IReadOnlyDictionary<string, string>? overrides = null)
        where TSettings : class;
}
