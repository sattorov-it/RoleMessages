using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Storage;

public class FileStorage(IConfiguration configuration) : IFileStorage
{
    // Папка вне wwwroot: файлы доступны только через API
    public string Folder { get; } = Path.GetFullPath(configuration["Storage:Path"] ?? "uploads");

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct)
    {
        Directory.CreateDirectory(Folder);
        var key = Guid.NewGuid().ToString("N") + extension;
        await using var file = File.Create(Path.Combine(Folder, key));
        await content.CopyToAsync(file, ct);
        return key;
    }

    public Stream? Open(string storageKey)
    {
        var path = Path.Combine(Folder, storageKey);
        return File.Exists(path) ? File.OpenRead(path) : null;
    }

    public void Delete(string storageKey) => File.Delete(Path.Combine(Folder, storageKey));
}
