using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Settings;

namespace FileForge.Tests;

public static class TestHelpers
{
    private static string NormalizeProcessKey(string processKey) =>
        processKey.Replace("/", "_").Replace("->", "__");

    public static Func<string, PlatformId, string?> StubResolver(string baseDir) =>
        (processKey, _) =>
        {
            var fileName = $"{NormalizeProcessKey(processKey)}.stub.json";
            return Path.Combine(baseDir, "Tests", "Configs", fileName);
        };
}

public sealed class TestPlatformDetector : IPlatformDetector
{
    public TestPlatformDetector(PlatformId current = PlatformId.Windows)
    {
        Current = current;
    }

    public PlatformId Current { get; }
}
