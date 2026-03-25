using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;

namespace FileForge.Tests;

public class SettingsRegistryTests
{
    [Fact]
    public void Registry_LeeStubCorrectamente()
    {
        var baseDir = AppContext.BaseDirectory;
        var registry = TestHelpers.CreateSettingsRegistry(baseDir);

        var settings = registry.GetFor<PngToJpgSettingsDTO>(
            "image/png->image/jpeg",
            PlatformId.Windows);

        Assert.Equal("#00FF00", settings.BackgroundColorHex);
        Assert.Equal(75, settings.Quality);
        Assert.Equal(512, settings.ResizeMaxPx);
    }
}
