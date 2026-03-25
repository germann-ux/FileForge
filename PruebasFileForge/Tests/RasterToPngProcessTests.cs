using FileForge.Core.Core.Settings;
using FileForge.infrastructure.Process.CrossPlatform;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace FileForge.Tests;

public sealed class RasterToPngProcessTests
{
    [Fact]
    public async Task Convert_Bmp_A_Png_Funciona()
    {
        var workDir = Path.Combine(Path.GetTempPath(), $"fileforge-bmp-{Guid.NewGuid():N}");
        Directory.CreateDirectory(workDir);

        try
        {
            var inputPath = Path.Combine(workDir, "sample.bmp");
            using (var image = new Image<Rgba32>(8, 8, new Rgba32(10, 20, 30, 255)))
            {
                await image.SaveAsBmpAsync(inputPath);
            }

            var process = new RasterToPngProcess(
                sourceFormat: "bmp",
                processKey: "image/bmp->image/png",
                settingsFactory: new SettingsFactory(),
                platformDetector: new TestPlatformDetector(PlatformId.Windows));

            var result = await process.ConvertAsync(new(inputPath, "png"));

            Assert.True(result.Success);
            Assert.NotNull(result.OutputPath);
            Assert.True(File.Exists(result.OutputPath!));
            Assert.Equal(".png", Path.GetExtension(result.OutputPath!));
        }
        finally
        {
            if (Directory.Exists(workDir))
                Directory.Delete(workDir, recursive: true);
        }
    }
}
