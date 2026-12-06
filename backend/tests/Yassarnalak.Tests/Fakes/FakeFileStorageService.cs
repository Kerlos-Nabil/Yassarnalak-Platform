using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Tests;

/// <summary>In-memory storage for tests. Inspect <see cref="Files"/> to see what was stored or deleted.</summary>
public class FakeFileStorageService : IFileStorageService
{
    private int _counter;

    public Dictionary<string, byte[]> Files { get; } = new();

    public Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken ct = default)
    {
        using var copy = new MemoryStream();
        content.CopyTo(copy);

        var fileId = $"f-{++_counter}";
        Files[fileId] = copy.ToArray();
        return Task.FromResult(fileId);
    }

    public Task<Stream?> OpenReadAsync(string fileId, CancellationToken ct = default)
    {
        Stream? stream = Files.TryGetValue(fileId, out var bytes) ? new MemoryStream(bytes) : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string fileId, CancellationToken ct = default)
    {
        Files.Remove(fileId);
        return Task.CompletedTask;
    }
}
