using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess
{
    /// <summary>
    /// Clase de configuración para el proceso de conversión de PNG a JPG.
    /// </summary>
    public class PngToJpgSettingsDTO
    {
        public string ProcessKey { get; init; } = "image/png->image/jpeg";
        public int SchemaVersion { get; init; } = 1;

        // background color para PNGs con transparencia
        public string BackgroundColorHex { get; set; } = "#FFFFFF"; // blanco por defecto

        // Knobs
        public int Quality { get; set; } = 90;           // 1..100
        public bool StripMetadata { get; set; } = true;  // quita EXIF/ICC
        public int? ResizeMaxPx { get; set; } = null;    // null = no redimensionar
        public JpegSubsampling Subsampling { get; set; } = JpegSubsampling.Auto;

        // clamp sencillo
        public void Clamp()
        {
            //if (Quality < 1) Quality = 1;
            //if (Quality > 100) Quality = 100;

            Quality = Math.Clamp(Quality, 1, 100);

            if (ResizeMaxPx.HasValue && ResizeMaxPx.Value < 64)
                ResizeMaxPx = 64; // tamaño mínimo razonable
        }
    }

    public enum JpegSubsampling
    {
        Auto = 0,
        Subsampling420,
        Subsampling422,
        Subsampling444
    }
}
