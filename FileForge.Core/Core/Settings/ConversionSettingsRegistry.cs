using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FileForge.Core.Core.Settings;

public sealed class ConversionSettingsRegistry : IConversionSettingsRegistry
{
    private readonly IReadOnlyDictionary<string, ConversionSettingsDescriptor> _descriptors;
    private readonly Func<string, PlatformId, string?>? _stubPathResolver;

    public ConversionSettingsRegistry(IEnumerable<ConversionSettingsDescriptor> descriptors)
        : this(descriptors, null)
    {
    }

    public ConversionSettingsRegistry(
        IEnumerable<ConversionSettingsDescriptor> descriptors,
        Func<string, PlatformId, string?>? stubPathResolver)
    {
        _descriptors = descriptors.ToDictionary(
            descriptor => descriptor.ProcessKey,
            descriptor => descriptor,
            StringComparer.OrdinalIgnoreCase);
        _stubPathResolver = stubPathResolver;
    }

    public ConversionSettingsDescriptor? Find(string processKey) =>
        _descriptors.TryGetValue(processKey, out var descriptor) ? descriptor : null;

    public Type? ResolveSettingsType(string processKey) =>
        Find(processKey)?.SettingsType;

    public object? CreateDefault(string processKey, PlatformId platform)
    {
        var descriptor = Find(processKey);
        return descriptor is null ? null : descriptor.CreateDefaults(platform);
    }

    public object? GetFor(string processKey, PlatformId platform, IReadOnlyDictionary<string, string>? overrides = null)
    {
        var descriptor = Find(processKey);
        if (descriptor is null)
            return null;

        var settings = descriptor.CreateDefaults(platform);

        if (_stubPathResolver is not null)
        {
            var path = _stubPathResolver(processKey, platform);
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                var fromStub = LoadStubIfExists(path, descriptor.SettingsType);
                if (fromStub is not null)
                    settings = fromStub;
            }
        }

        if (overrides is not null && overrides.Count > 0)
            ApplyOverrides(settings, overrides);

        descriptor.Validate(settings, platform);
        return settings;
    }

    public TSettings GetFor<TSettings>(
        string processKey,
        PlatformId platform,
        IReadOnlyDictionary<string, string>? overrides = null)
        where TSettings : class
    {
        var descriptor = Find(processKey)
            ?? throw new InvalidOperationException($"No hay settings registrados para '{processKey}'.");

        if (descriptor.SettingsType != typeof(TSettings))
        {
            throw new InvalidOperationException(
                $"El proceso '{processKey}' usa '{descriptor.SettingsType.Name}' y no '{typeof(TSettings).Name}'.");
        }

        return (TSettings)GetFor(processKey, platform, overrides)!;
    }

    private static object? LoadStubIfExists(string path, Type settingsType)
    {
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return JsonSerializer.Deserialize(json, settingsType, options);
    }

    private static void ApplyOverrides(object target, IReadOnlyDictionary<string, string> overrides)
    {
        var properties = target
            .GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanWrite)
            .ToDictionary(property => property.Name, property => property, StringComparer.OrdinalIgnoreCase);

        foreach (var (key, value) in overrides)
        {
            if (!properties.TryGetValue(key, out var property))
                continue;

            try
            {
                property.SetValue(target, ConvertString(value, property.PropertyType));
            }
            catch
            {
                // Ignore invalid overrides; final validation still clamps values.
            }
        }
    }

    private static object? ConvertString(string raw, Type targetType)
    {
        if (targetType == typeof(string))
            return raw;

        if (targetType == typeof(int) || targetType == typeof(int?))
        {
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                ? value
                : targetType == typeof(int) ? 0 : null;
        }

        if (targetType == typeof(bool) || targetType == typeof(bool?))
        {
            return bool.TryParse(raw, out var value)
                ? value
                : targetType == typeof(bool) ? false : null;
        }

        if (targetType.IsEnum)
        {
            if (Enum.TryParse(targetType, raw, ignoreCase: true, out var enumValue))
                return enumValue;

            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numericValue))
                return Enum.ToObject(targetType, numericValue);
        }

        var underlyingNullable = Nullable.GetUnderlyingType(targetType);
        if (underlyingNullable is not null)
            return string.IsNullOrWhiteSpace(raw) ? null : ConvertString(raw, underlyingNullable);

        throw new NotSupportedException($"No se puede convertir '{raw}' a {targetType.Name}.");
    }
}
