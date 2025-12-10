using FileForge.Core.Models;
using FileForge.Process.CrossPlatform;
using FileForge.Settings;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Xunit;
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
        using var img = new Image<Rgba32>(w, h, new Rgba32(0, 0, 0, 0)); // totalmente transparente
        img.Mutate(static x => x.Fill(new Rgba32(255, 0, 0, 255),
                                      new Rectangle(20, 20, 40, 40))); // cuadrado rojo opaco
        img.SaveAsPng(path);
        return path;
    }

    [Fact]
    public async Task Convert_RespetaStub_Background_Resize_Strip()
    {
        // Arrange: stub debe poner BackgroundColorHex = "#00FF00", ResizeMaxPx = 1000, StripMetadata = false/true según tu stub
        var baseDir = AppContext.BaseDirectory;
        var factory = new SettingsFactory(TestHelpers.StubResolver(baseDir));
        var proc = new PngToJpgProcess(factory);

        var dir = TempDir();
        var input = MakeTransparentPng(dir, 800, 600);

        // Opcionalmente fuerzo resize via overrides para que sea verificable
        var req = new ConversionRequest(
            InputPath: input,
            TargetFormat: "jpg",
            Overrides: new Dictionary<string, string>
            {
                ["ResizeMaxPx"] = "256",
                ["StripMetadata"] = "true",   // para comprobar borrado
                // si tu stub trae otro color, písalo aquí:
                ["BackgroundColorHex"] = "#A0A0FF"
            });

        // Act
        var result = await proc.ConvertAsync(req);

        // Assert básicos
        Assert.True(result.Success, result.Message);
        Assert.NotNull(result.OutputPath);
        Assert.True(File.Exists(result.OutputPath!));

        // Reabrir y verificar
        using var outImg = await Image.LoadAsync<Rgba32>(result.OutputPath!);

        // 1) Es JPG (extensión; si tienes un probe, úsalo)
        Assert.Equal(".jpg", Path.GetExtension(result.OutputPath!).ToLowerInvariant());

        // 2) ResizeMaxPx respetado (lado mayor <= 256)
        var maxSide = Math.Max(outImg.Width, outImg.Height);
        Assert.True(maxSide <= 256, $"maxSide={maxSide}");

        // 3) Sin alfa (JPEG no soporta alfa, pero revisamos color aplicado donde era transparente)
        // esquina (0,0) era transparente: ahora debe ser el color de fondo aproximado
        var p = outImg[0, 0];
        // tolerancia porque JPEG introduce compresión
        static bool Close(byte a, byte b, int tol = 10) => Math.Abs(a - b) <= tol;

        // color esperado #A0A0FF → (160,160,255)
        Assert.True(Close(p.R, 160) && Close(p.G, 160) && Close(p.B, 255),
            $"Background mismatch: got ({p.R},{p.G},{p.B})");

        // 4) Metadatos removidos
        Assert.Null(outImg.Metadata.ExifProfile);
        Assert.Null(outImg.Metadata.IccProfile);
        Assert.Null(outImg.Metadata.XmpProfile);
    }
}
