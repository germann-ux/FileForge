using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess;
//TODO: Seguir con la
//implementacion de los procesos de imagenes y etc
//, ademas tengo que revisar el error que me
//lanzo en android, guarde captura asi que tengo que verla.

/// <summary>
/// Configuración para convertir PNG a WebP.
/// </summary>
public class PngToWebPSettingsDTO
{
    public string ProcessKey { get; init; } = "image/png->image/webp";
    public int SchemaVersion { get; init; } = 1;

    /// <summary>
    /// Calidad WebP (1..100) en modo con pérdida.
    /// Ignorado si Lossless = true.
    /// </summary>
    public int Quality { get; set; } = 90;

    /// <summary>
    /// codificación WebP sin pérdida (lossless).
    /// </summary>
    public bool Lossless { get; set; } = false;

    /// <summary>
    /// Mantener canal alpha (transparencia) del PNG.
    /// </summary>
    public bool PreserveAlpha { get; set; } = true;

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