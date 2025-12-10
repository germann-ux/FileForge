using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess;

/// <summary>
/// Configuración para convertir WebP a PNG.
/// </summary>
public class WebPToPngSettingsDTO
{
    public string ProcessKey { get; init; } = "image/webp->image/png";
    public int SchemaVersion { get; init; } = 1;

    /// <summary>
    /// Redimensionado máximo (lado más largo). null = no redimensionar.
    /// </summary>
    public int? ResizeMaxPx { get; set; } = null;

    /// <summary>
    /// Eliminar metadatos EXIF/ICC/XMP.
    /// </summary>
    public bool StripMetadata { get; set; } = true;

    /// <summary>
    /// Nivel de compresión PNG (0 = sin compresión, 9 = máximo).
    /// </summary>
    public int CompressionLevel { get; set; } = 6;

    /// <summary>
    /// Reducir la paleta de colores cuando sea posible para ahorrar espacio.
    /// </summary>
    public bool ReducePalette { get; set; } = false;

    /// <summary>
    /// Mantener el canal alpha (transparencia) si existe.
    /// </summary>
    public bool PreserveAlpha { get; set; } = true;

    public void Clamp()
    {
        if (ResizeMaxPx.HasValue && ResizeMaxPx.Value < 64)
            ResizeMaxPx = 64;

        CompressionLevel = Math.Clamp(CompressionLevel, 0, 9);
    }
}
