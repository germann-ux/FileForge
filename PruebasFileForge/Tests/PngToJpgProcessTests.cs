using FileForge.Settings;
using FileForge.Tests;
using Xunit;

public class SettingsFactoryTests
{
    [Fact]
    public void Factory_LeeStubCorrectamente()
    {
        var baseDir = AppContext.BaseDirectory;
        var factory = new SettingsFactory(TestHelpers.StubResolver(baseDir));

        var s = factory.GetFor<PngToJpgSettingsDTO>(
            "image/png->image/jpeg",
            PlatformId.Windows);

        Assert.Equal("#00FF00", s.BackgroundColorHex);
        Assert.Equal(75, s.Quality);
    }
}
