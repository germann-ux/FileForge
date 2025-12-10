using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using System.Text.Json;

namespace FileForge.infrastructure.Infrastructure.Services; 

public sealed class JsonSettings : ISettings
{
    public byte JpegQuality { get; init; } = 90;
    public int Mp3BitrateKbps { get; init; } = 192;
    public int Mp4Crf { get; init; } = 20;
    public bool OverwriteExisting { get; init; } = false;

    public static ISettings Load(string? path = null)
    {
        try
        {
            path ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                  "FileForge", "settings.json");

            if (!File.Exists(path)) return new JsonSettings();
            var json = File.ReadAllText(path);
            var cfg = JsonSerializer.Deserialize<JsonSettings>(json);
            return cfg ?? new JsonSettings();
        }
        catch
        {
            return new JsonSettings();
        }
    }

    public static void Save(JsonSettings settings, string? path = null)
    {
        path ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                              "FileForge", "settings.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}
