using FileForge.Core.Core.Settings;
using FileForge.Core.Core.Settings.ImagesProcess;

namespace FileForge.Tests;

public class SettingsFactoryTests
{
    [Fact]
    public void Factory_LeeStubCorrectamente()
    {
        var baseDir = AppContext.BaseDirectory;
        var factory = new SettingsFactory(TestHelpers.StubResolver(baseDir));

        var settings = factory.GetFor<PngToJpgSettingsDTO>(
            "image/png->image/jpeg",
            PlatformId.Windows);

        Assert.Equal("#00FF00", settings.BackgroundColorHex);
        Assert.Equal(75, settings.Quality);
        Assert.Equal(512, settings.ResizeMaxPx);
    }
}
