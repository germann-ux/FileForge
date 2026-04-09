using FileForge.Core.Core.Models;
using FileForge.Core.Core.Settings;
using FileForge.infrastructure.Process.CrossPlatform;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Image = SixLabors.ImageSharp.Image;

namespace FileForge.Tests;

public class PngToJpgProcessIntegrationTests
{
    private static string TempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ff_tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static string MakeTransparentPng(string dir, int w = 200, int h = 120)
    {
        var path = Path.Combine(dir, "input.png");
        using var img = new Image<Rgba32>(w, h, new Rgba32(0, 0, 0, 0));
        img.Mutate(static x => x.Fill(new Rgba32(255, 0, 0, 255), new Rectangle(20, 20, 40, 40)));
        img.SaveAsPng(path);
        return path;
    }

    [Fact]
    public async Task Convert_RespetaOverrides_Background_Resize_Strip()
    {
        var baseDir = AppContext.BaseDirectory;
        var registry = TestHelpers.CreateSettingsRegistry(baseDir);
        var proc = new PngToJpgProcess(registry, new TestPlatformDetector(PlatformId.Windows));

        var dir = TempDir();
        var input = MakeTransparentPng(dir, 800, 600);

        var req = new ConversionRequest(
            InputPath: input,
            TargetFormat: "jpg",
            Overrides: new Dictionary<string, string>
            {
                ["ResizeMaxPx"] = "256",
                ["StripMetadata"] = "true",
                ["BackgroundColorHex"] = "#A0A0FF"
            });

        var result = await proc.ConvertAsync(req);

        Assert.True(result.Success, result.Message);
        Assert.NotNull(result.PrimaryOutputPath);
        Assert.True(File.Exists(result.PrimaryOutputPath!));

        using var outImg = await Image.LoadAsync<Rgba32>(result.PrimaryOutputPath!);

        Assert.Equal(".jpg", Path.GetExtension(result.PrimaryOutputPath!).ToLowerInvariant());

        var maxSide = Math.Max(outImg.Width, outImg.Height);
        Assert.True(maxSide <= 256, $"maxSide={maxSide}");

        var p = outImg[0, 0];
        static bool Close(byte a, byte b, int tol = 10) => Math.Abs(a - b) <= tol;

        Assert.True(Close(p.R, 160) && Close(p.G, 160) && Close(p.B, 255),
            $"Background mismatch: got ({p.R},{p.G},{p.B})");

        Assert.Null(outImg.Metadata.ExifProfile);
        Assert.Null(outImg.Metadata.IccProfile);
        Assert.Null(outImg.Metadata.XmpProfile);
    }
}
