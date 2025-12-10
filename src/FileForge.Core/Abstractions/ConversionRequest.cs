namespace FileForge.src.FileForge.Core.Abstractions
{
    public record ConversionRequest(
        string InputPath, 
        string TargetFormat, 
        IReadOnlyDictionary<string, string>? Options = null
        );
}
