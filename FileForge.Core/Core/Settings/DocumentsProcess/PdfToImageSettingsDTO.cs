namespace FileForge.Core.Core.Settings.DocumentsProcess;

public class PdfToImageSettingsDTO
{
    public string ProcessKey { get; init; } = "application/pdf->image/png";
    public int SchemaVersion { get; init; } = 1;

    public int Dpi { get; set; } = 144;
    public int Quality { get; set; } = 90;

    public void Clamp()
    {
        Dpi = Math.Clamp(Dpi, 72, 300);
        Quality = Math.Clamp(Quality, 1, 100);
    }
}
