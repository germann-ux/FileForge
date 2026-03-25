using FileForge.Core;
using FileForge.Core.Core.Interfaces;
using FileForge.Core.Core.Models;

namespace FileForge.infrastructure.Conversions; 

/// Selecciona el proceso adecuado, aísla el trabajo en un scope temporal
/// y devuelve un resultado estándar.
public sealed class ConversionOrchestrator : IConversionOrchestrator
{
    private readonly IConversionProcessSelector _selector;
    private readonly IFileStore _fileStore;
    private readonly IFormatProbe _probe;

    public ConversionOrchestrator(
        IConversionProcessSelector selector,
        IFileStore fileStore,
        IFormatProbe probe)
    {
        _selector = selector;
        _fileStore = fileStore;
        _probe = probe;
    }

    public async Task<ConversionResult> RunAsync(ConversionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.InputPath) || !File.Exists(request.InputPath))
            return ConversionResult.Failure(ErrorCodes.Unknown, "Input file not found.");

        // Detectar formato real (por magic numbers; extensión es fallback)
        var srcFormat = _probe.DetectFormat(request.InputPath).ToLowerInvariant();
        var dstFormat = (request.TargetFormat ?? string.Empty).ToLowerInvariant();

        // Elegir el proceso compatible
        var proc = _selector.Select(srcFormat, dstFormat);
        if (proc is null)
            return ConversionResult.Failure(ErrorCodes.UnsupportedFormat, $"{srcFormat} → {dstFormat}");

        // Aislar en un scope de trabajo
        await using var scope = await _fileStore.CreateJobScopeAsync(request.InputPath, dstFormat, ct);

        try
        {
            // Redirigir la ruta de entrada al scope
            var scopedReq = request with { InputPath = scope.InputPath };

            // Ejecutar conversión
            var result = await proc.ConvertAsync(scopedReq, ct);
            if (!result.Success)
                return result with { ErrorCode = result.ErrorCode ?? ErrorCodes.AdapterFailure };

            var producedPaths = result.OutputPaths
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToArray();

            if (producedPaths.Length == 0)
            {
                return result with
                {
                    Success = false,
                    ErrorCode = result.ErrorCode ?? ErrorCodes.AdapterFailure,
                    Message = result.Message ?? "The adapter completed without outputs."
                };
            }

            // Mover/renombrar a salida final
            var finalized = scope.FinalizeOutputs(producedPaths);
            return result with
            {
                OutputPaths = finalized,
                Success = true
            };
        }
        catch (OperationCanceledException)
        {
            return ConversionResult.Failure(ErrorCodes.Unknown, "Operation canceled.");
        }
        catch (Exception ex)
        {
            return ConversionResult.Failure(ErrorCodes.AdapterFailure, ex.Message);
        }
        // Scope se limpia en Dispose/DisposeAsync
    }
}
