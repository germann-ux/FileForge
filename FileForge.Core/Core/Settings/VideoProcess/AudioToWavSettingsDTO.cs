namespace FileForge.Core.Core.Settings.VideoProcess;

public class AudioToWavSettingsDTO
{
    public string ProcessKey { get; init; } = "audio/source->audio/wav";
    public int SchemaVersion { get; init; } = 1;

    public int SampleRateHz { get; set; } = 44100;
    public int Channels { get; set; } = 2;
    public bool StripMetadata { get; set; } = false;

    public void Clamp()
    {
        SampleRateHz = Math.Clamp(SampleRateHz, 8000, 192000);
        Channels = Math.Clamp(Channels, 1, 2);
    }
}
