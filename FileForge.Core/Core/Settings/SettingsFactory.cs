using FileForge.Core.Core.Settings.ImagesProcess;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FileForge.Core.Core.Settings
{
    public class SettingsFactory : ISettingsFactory
    {
        private static readonly Dictionary<Type, Func<object>> _activators = new()
        {
            { typeof(PngToJpgSettingsDTO), () => new PngToJpgSettingsDTO() }
        };

        // Delegado opcional para resolver la ruta del stub desde processKey y platform
        private readonly Func<string, PlatformId, string?>? _stubPathResolver;

        public SettingsFactory(Func<string, PlatformId, string?>? stubPathResolver = null)
        {
            _stubPathResolver = stubPathResolver;
        }

        public TSettings GetFor<TSettings>(
            string processKey,
            PlatformId platform,
            IReadOnlyDictionary<string, string>? overrides = null)
        {
            // 1) Defaults
            var settings = CreateDefaults<TSettings>();

            // 2) Stub JSON (solo si nos dieron resolver de ruta)
            if (_stubPathResolver is not null)
            {
                var path = _stubPathResolver(processKey, platform);
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    var fromStub = LoadStubIfExists<TSettings>(path);
                    if (fromStub is not null) settings = fromStub;
                }
            }

            // 3) Overrides
            if (overrides is not null && overrides.Count > 0)
                ApplyOverrides(settings!, overrides);

            // 4) Clamp si existe
            var clamp = settings!.GetType().GetMethod("Clamp",
                BindingFlags.Instance | BindingFlags.Public);
            clamp?.Invoke(settings, null);

            return settings!;
        }

        public void Save<TSettings>(string processKey, TSettings settings) { /* stub */ }
        public void Reset(string processKey) { /* stub */ }

        // -------- helpers --------
        private static TSettings CreateDefaults<TSettings>()
        {
            if (_activators.TryGetValue(typeof(TSettings), out var ctor))
                return (TSettings)ctor();
            var obj = Activator.CreateInstance(typeof(TSettings))
                      ?? throw new InvalidOperationException($"No pude crear {typeof(TSettings).Name}");
            return (TSettings)obj;
        }

        private static TSettings? LoadStubIfExists<TSettings>(string path)
        {
            var json = File.ReadAllText(path);
            var opts = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            opts.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<TSettings>(json, opts);
        }

        private static void ApplyOverrides<TSettings>(TSettings target, IReadOnlyDictionary<string, string> overrides)
        {
            var type = target!.GetType();
            var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                            .Where(p => p.CanWrite)
                            .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

            foreach (var (key, value) in overrides)
            {
                if (!props.TryGetValue(key, out var prop)) continue;
                try
                {
                    object? converted = ConvertString(value, prop.PropertyType);
                    prop.SetValue(target, converted);
                }
                catch
                {
                    // opcional: log en Debug
                }
            }
        }

        private static object? ConvertString(string raw, Type targetType)
        {
            if (targetType == typeof(string)) return raw;

            if (targetType == typeof(int) || targetType == typeof(int?))
                return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)
                    ? targetType == typeof(int) ? i : i as int?
                    : targetType == typeof(int) ? 0 : null;

            if (targetType == typeof(bool) || targetType == typeof(bool?))
                return bool.TryParse(raw, out var b)
                    ? targetType == typeof(bool) ? b : b as bool?
                    : targetType == typeof(bool) ? false : null;

            if (targetType.IsEnum)
            {
                if (Enum.TryParse(targetType, raw, ignoreCase: true, out var e)) return e;
                if (int.TryParse(raw, out var num)) return Enum.ToObject(targetType, num);
            }

            var underlying = Nullable.GetUnderlyingType(targetType);
            if (underlying is not null)
            {
                if (string.IsNullOrWhiteSpace(raw)) return null;
                return ConvertString(raw, underlying);
            }

            throw new NotSupportedException($"No sé convertir '{raw}' a {targetType.Name}");
        }
    }
}
