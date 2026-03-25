namespace FileForge.Core.Core.Settings;

public sealed record ConversionSettingsDescriptor(
    string ProcessKey,
    Type SettingsType,
    Func<PlatformId, object> CreateDefaults,
    Action<object, PlatformId> Validate)
{
    public static ConversionSettingsDescriptor Create<TSettings>(
        string processKey,
        Func<PlatformId, TSettings> createDefaults,
        Action<TSettings, PlatformId> validate)
        where TSettings : class =>
        new(
            processKey,
            typeof(TSettings),
            platform => createDefaults(platform),
            (settings, platform) => validate((TSettings)settings, platform));
}
