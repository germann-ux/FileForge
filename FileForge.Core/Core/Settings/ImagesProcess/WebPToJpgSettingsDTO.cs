using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess;

/// <summary>
/// Configuración para convertir WebP a JPG.
/// </summary>
public class WebPToJpgSettingsDTO
{
    public string ProcessKey { get; init; } = "image/webp->image/jpeg";
    public int SchemaVersion { get; init; } = 1;

    /// <summary>
    /// Color de fondo para compositar WebP con transparencia al convertir a JPG.
    /// </summary>
    public string BackgroundColorHex { get; set; } = "#FFFFFF";

    /// <summary>
    /// Calidad JPEG (1..100).
    /// </summary>
    public int Quality { get; set; } = 90;

    /// <summary>
    /// Eliminar metadatos EXIF/ICC/XMP.
    /// </summary>
    public bool StripMetadata { get; set; } = true;

    /// <summary>
    /// Redimensionado máximo (lado más largo). null = no redimensionar.
    /// </summary>
    public int? ResizeMaxPx { get; set; } = null;

    /// <summary>
    /// Submuestreo JPEG.
    /// </summary>
    public JpegSubsampling Subsampling { get; set; } = JpegSubsampling.Auto;

    public void Clamp()
    {
        Quality = Math.Clamp(Quality, 1, 100);

        if (ResizeMaxPx.HasValue && ResizeMaxPx.Value < 64)
            ResizeMaxPx = 64;
    }
}
