using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using System.Buffers.Binary;
using System.Text;

namespace FileForge.infrastructure.Infrastructure.Services;

/// <summary>
/// Clase que implementa un detector de formatos de archivo basado en "magic numbers".
/// </summary>
public sealed class FormatProbe : IFormatProbe
{
    public string DetectFormat(string path)
    {
        try
        {
            using var fs = File.OpenRead(path);
            Span<byte> head = stackalloc byte[16];
            var bytesRead = fs.Read(head);
            head = head[..bytesRead];

            // PDF: "%PDF"
            if (head.Length >= 4 && head[0] == (byte)'%' && head[1] == (byte)'P' && head[2] == (byte)'D' && head[3] == (byte)'F')
                return "pdf";

            // BMP: "BM"
            if (head.Length >= 2 && head[0] == (byte)'B' && head[1] == (byte)'M')
                return "bmp";

            // GIF: "GIF87a" / "GIF89a"
            if (head.Length >= 6)
            {
                var gifHeader = Encoding.ASCII.GetString(head.Slice(0, 6));
                if (gifHeader is "GIF87a" or "GIF89a")
                    return "gif";
            }

            // TIFF: II*\0 o MM\0*
            if (head.Length >= 4 &&
                ((head[0] == (byte)'I' && head[1] == (byte)'I' && head[2] == 0x2A && head[3] == 0x00) ||
                 (head[0] == (byte)'M' && head[1] == (byte)'M' && head[2] == 0x00 && head[3] == 0x2A)))
                return "tiff";

            // JPG: FF D8 FF
            if (head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF)
                return "jpg";

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (head.Length >= 8 && head[0] == 0x89 && head[1] == 0x50 && head[2] == 0x4E && head[3] == 0x47 &&
                head[4] == 0x0D && head[5] == 0x0A && head[6] == 0x1A && head[7] == 0x0A)
                return "png";

            // WEBP: "RIFF....WEBP"
            if (Encoding.ASCII.GetString(head.Slice(0, 4)) == "RIFF" &&
                Encoding.ASCII.GetString(head.Slice(8, 4)) == "WEBP")
                return "webp";

            // FLAC: "fLaC"
            if (Encoding.ASCII.GetString(head.Slice(0, 4)) == "fLaC")
                return "flac";

            // WAV: "RIFF....WAVE"
            if (Encoding.ASCII.GetString(head.Slice(0, 4)) == "RIFF" &&
                Encoding.ASCII.GetString(head.Slice(8, 4)) == "WAVE")
                return "wav";

            // MP3: "ID3" o frame sync 0xFFEx
            if (Encoding.ASCII.GetString(head.Slice(0, 3)) == "ID3" || head[0] == 0xFF && (head[1] & 0xE0) == 0xE0)
                return "mp3";

            // MP4/MOV: "ftyp"
            if (head.Length >= 12 && Encoding.ASCII.GetString(head.Slice(4, 4)) == "ftyp")
            {
                var brand = Encoding.ASCII.GetString(head.Slice(8, 4));
                // heurística simple
                if (brand.Contains("qt", StringComparison.OrdinalIgnoreCase)) return "mov";
                if (brand.StartsWith("M4A", StringComparison.OrdinalIgnoreCase)) return "m4a";
                return "mp4";
            }

            // DOCX: ZIP "PK" (heurística)
            if (head[0] == (byte)'P' && head[1] == (byte)'K')
            {
                // podría ser docx, xlsx, etc.; asumimos docx si extensión lo indica
                var ext = Path.GetExtension(path).ToLowerInvariant().Trim('.');
                if (ext is "docx") return "docx";
            }
        }
        catch { /* ignore and fallback */ }

        // Fallback por extensión
        return Path.GetExtension(path).ToLowerInvariant().Trim('.'); // puede devolver string vacío
    }
}
