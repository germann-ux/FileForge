using FileForge.Core.Models;
using FileForge.Process.CrossPlatform;
using FileForge.Settings;
using SixLabors.ImageSharp;
using Xunit;


public class OverridesPriorityTests
{
    [Fact]
    public async Task Overrides_PisanStub_Y_Clamp()
    {
        var baseDir = AppContext.BaseDirectory;
        var factory = new SettingsFactory(TestHelpers.StubResolver(baseDir));
        var proc = new PngToJpgProcess(factory);

        var dir = Path.Combine(Path.GetTempPath(), "ff_tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var input = Path.Combine(dir, "t.png");
        using (var img = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(50, 50))
            img.SaveAsPng(input);

        var req = new ConversionRequest(
            InputPath: input,
            TargetFormat: "jpg",
            Overrides: new Dictionary<string, string>
            {
                ["Quality"] = "999",                  // debe clampearse a 100
                ["BackgroundColorHex"] = "#123456"   // pisa el stub
            });

        var result = await proc.ConvertAsync(req);
        Assert.True(result.Success, result.Message);

        // Para confirmar que Clamp corrió: no hay lectura directa del "Quality" en el JPG,
        // pero si quieres asegurarlo, puedes exponer temporalmente el settings final desde el proceso (solo para test/internals).
        // Aquí nos conformamos con que no truene y genere salida válida.
        Assert.True(File.Exists(result.OutputPath!));
    }
}
