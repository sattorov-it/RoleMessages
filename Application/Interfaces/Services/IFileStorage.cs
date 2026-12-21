namespace Application.Interfaces.Services;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken ct);
    Stream? Open(string storageKey);
    void Delete(string storageKey);
}
