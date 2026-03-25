using CommunityToolkit.Maui.Storage;

namespace FileForge.Services;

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
        var result = await FilePicker.Default.PickAsync(new PickOptions());

        if (result is null)
            return null;

        var tempName = Path.GetFileName(result.FileName);
        var tempPath = Path.Combine(FileSystem.CacheDirectory, tempName);

        await using var src = await result.OpenReadAsync();
        await using var dst = File.Create(tempPath);
        await src.CopyToAsync(dst, ct);

        return tempPath;
    }

    public async Task<bool> SaveAsAsync(string sourceFullPath, string suggestedFileName, CancellationToken ct = default)
    {
        if (!OperatingSystem.IsAndroid() &&
            !OperatingSystem.IsIOS() &&
            !OperatingSystem.IsMacCatalyst() &&
            !OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException("Guardar archivos no esta soportado en esta plataforma.");
        }

        await using var stream = File.OpenRead(sourceFullPath);

#pragma warning disable CA1416
        var save = await _fileSaver.SaveAsync(suggestedFileName, stream, ct);
#pragma warning restore CA1416

        return save.IsSuccessful;
    }
}
