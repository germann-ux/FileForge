using FileForge.infrastructure.Infrastructure.Services;

namespace FileForge.Tests;

public sealed class FormatProbeTests
{
    [Theory]
    [InlineData("bmp", new byte[] { 0x42, 0x4D, 0x01, 0x00 })]
    [InlineData("gif", new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 })]
    [InlineData("tiff", new byte[] { 0x49, 0x49, 0x2A, 0x00 })]
    [InlineData("m4a", new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70, 0x4D, 0x34, 0x41, 0x20 })]
    public void DetectFormat_Reconoce_Formatos_Raster_Nuevos(string expectedFormat, byte[] header)
    {
        var probe = new FormatProbe();
        var path = Path.Combine(Path.GetTempPath(), $"fileforge-format-{Guid.NewGuid():N}.{expectedFormat}");

        try
        {
            File.WriteAllBytes(path, header);
            var detected = probe.DetectFormat(path);
            Assert.Equal(expectedFormat, detected);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
