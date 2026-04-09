namespace FileForge.Core.Core.Settings.VideoProcess;

public class AudioToMp3SettingsDTO
{
    public string ProcessKey { get; init; } = "audio/source->audio/mp3";
    public int SchemaVersion { get; init; } = 1;

    public int BitrateKbps { get; set; } = 192;
    public bool StripMetadata { get; set; } = false;

    public void Clamp()
    {
        BitrateKbps = Math.Clamp(BitrateKbps, 96, 320);
    }
}
