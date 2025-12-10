using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.Core.Core.Settings.ImagesProcess
{
    public class JpgToPngSettingsDTO
    {
        public string ProcessKey { get; init; } = "image/jpeg->image/png";
        public int SchemaVersion { get; init; } = 1;

        public int? ResizeMaxPx { get; set; } = null;
        public bool StripMetadata { get; set; } = true;
        public int CompressionLevel { get; set; } = 6;
        public bool ReducePalette { get; set; } = false;

        public void Clamp()
        {
            if (ResizeMaxPx.HasValue && ResizeMaxPx.Value < 64)
                ResizeMaxPx = 64;
            CompressionLevel = Math.Clamp(CompressionLevel, 0, 9);
        }
    }
}
