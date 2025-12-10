using CommunityToolkit.Maui.Storage;
using FileForge.Core;

namespace FileForge.infrastructure.Infrastructure.Services; 

public interface IFileDialogService
{
    Task<string?> PickToTempAsync(CancellationToken ct = default);
    Task<bool> SaveAsAsync(string sourceFullPath, string suggestedFileName, CancellationToken ct = default);
}

public sealed class FileDialogService : IFileDialogService
{
    private readonly IFileSaver _fileSaver;

    public FileDialogService(IFileSaver fileSaver) => _fileSaver = fileSaver;

    public async Task<string?> PickToTempAsync(CancellationToken ct = default)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            // Opcional: filtra imágenes primero, luego amplías
            // FileTypes = FilePickerFileType.Images
        });

        if (result is null)
            return null;

        // Copiamos al sandbox de la app (temp estable)
        var tempName = $"{Path.GetFileName(result.FileName)}";
        var tempPath = Path.Combine(FileSystem.CacheDirectory, tempName);

        await using var src = await result.OpenReadAsync();
        await using var dst = File.Create(tempPath);
        await src.CopyToAsync(dst, ct);

        return tempPath;
    }

    //public async Task<bool> SaveAsAsync(string sourceFullPath, string suggestedFileName, CancellationToken ct = default)
    //{
    //    await using var stream = File.OpenRead(sourceFullPath);
    //    var save = await _fileSaver.SaveAsync(suggestedFileName, stream, ct);
    //    return save.IsSuccessful;
    //}
    public async Task<bool> SaveAsAsync(string sourceFullPath, string suggestedFileName, CancellationToken ct = default)
    {
        // Guard clause para el analizador:
        if (!OperatingSystem.IsAndroid() &&
            !OperatingSystem.IsIOS() &&
            !OperatingSystem.IsMacCatalyst() &&
            !OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException("Guardar archivos no está soportado en esta plataforma.");
        }
        await using var stream = File.OpenRead(sourceFullPath);
        // Supresión de advertencia CA1416: SaveAsync solo está disponible en ciertas plataformas
        // Se garantiza por el guard clause anterior
        #pragma warning disable CA1416
        var save = await _fileSaver.SaveAsync(suggestedFileName, stream, ct);
        #pragma warning restore CA1416

        return save.IsSuccessful;
    }
}
