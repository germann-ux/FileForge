using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;

namespace FileForge.Tests;

public class OverridesPriorityTests
{
    [Fact]
    public void Overrides_PisanStub_Y_Clamp()
    {
        var baseDir = AppContext.BaseDirectory;
        var factory = new SettingsFactory(TestHelpers.StubResolver(baseDir));

        var settings = factory.GetFor<PngToJpgSettingsDTO>(
            processKey: "image/png->image/jpeg",
            platform: PlatformId.Windows,
            overrides: new Dictionary<string, string>
            {
                ["Quality"] = "999",
                ["BackgroundColorHex"] = "#123456"
            });

        Assert.Equal(100, settings.Quality);
        Assert.Equal("#123456", settings.BackgroundColorHex);
    }
}
