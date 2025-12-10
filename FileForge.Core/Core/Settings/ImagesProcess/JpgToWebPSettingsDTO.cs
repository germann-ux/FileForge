using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess;

/// <summary>
/// Configuración para convertir JPG a WebP.
/// </summary>
public class JpgToWebPSettingsDTO
{
    public string ProcessKey { get; init; } = "image/jpeg->image/webp";
    public int SchemaVersion { get; init; } = 1;

    /// <summary>
    /// Calidad WebP (1..100) en modo con pérdida.
    /// </summary>
    public int Quality { get; set; } = 90;

    /// <summary>
    /// Usar codificación WebP sin pérdida.
    /// </summary>
    public bool Lossless { get; set; } = false;

    /// <summary>
    /// Redimensionado máximo (lado más largo). null = no redimensionar.
    /// </summary>
    public int? ResizeMaxPx { get; set; } = null;

    /// <summary>
    /// Eliminar metadatos EXIF/ICC/XMP.
    /// </summary>
    public bool StripMetadata { get; set; } = true;

    /// <summary>
    /// Método del encoder WebP (0 = más rápido, 6 = mejor calidad).
    /// </summary>
    public int Method { get; set; } = 4;

    public void Clamp()
    {
        Quality = Math.Clamp(Quality, 1, 100);

        if (ResizeMaxPx.HasValue && ResizeMaxPx.Value < 64)
            ResizeMaxPx = 64;

        Method = Math.Clamp(Method, 0, 6);
    }
}