namespace FileForge.Core.Core.Models;

public sealed record ConversionResult
{
    public bool Success { get; init; }
    public IReadOnlyList<string> OutputPaths { get; init; } = Array.Empty<string>();
    public string? PrimaryOutputPath => OutputPaths.FirstOrDefault();
    public string? ErrorCode { get; init; }
    public string? Message { get; init; }

    public static ConversionResult Successful(string outputPath, string? message = null) =>
        Successful([outputPath], message);

    public static ConversionResult Successful(IEnumerable<string> outputPaths, string? message = null) =>
        new()
        {
            Success = true,
            OutputPaths = Normalize(outputPaths),
            Message = message
        };

    public static ConversionResult Failure(string? errorCode, string? message) =>
        new()
        {
            Success = false,
            OutputPaths = Array.Empty<string>(),
            ErrorCode = errorCode,
            Message = message
        };

    private static IReadOnlyList<string> Normalize(IEnumerable<string> outputPaths) =>
        outputPaths
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .ToArray();
}
