namespace FileForge.Core.Core.Settings.VideoProcess;

public class VideoToMp4SettingsDTO
{
    public string ProcessKey { get; init; } = "video/source->video/mp4";
    public int SchemaVersion { get; init; } = 1;

    public int Crf { get; set; } = 23;
    public int AudioBitrateKbps { get; set; } = 192;
    public bool FastStart { get; set; } = true;
    public bool StripMetadata { get; set; } = false;

    public void Clamp()
    {
        Crf = Math.Clamp(Crf, 18, 32);
        AudioBitrateKbps = Math.Clamp(AudioBitrateKbps, 96, 320);
    }
}
