using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services.Development;

/// <summary>
/// DEVELOPMENT ONLY stand-in until Member 5's real IFileStorageService is registered.
/// Writes files to the temp folder under a generated id. The caller's file name is never used as a path.
/// </summary>
public class DevelopmentFileStorageService : IFileStorageService
{
    private static readonly string Root =
        Path.Combine(Path.GetTempPath(), "yassarnalak-dev-files");

    public async Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken ct = default)
    {
        Directory.CreateDirectory(Root);

        var fileId = $"f-{Guid.NewGuid():N}";
        await using var target = File.Create(Path.Combine(Root, fileId));
        await content.CopyToAsync(target, ct);

        return fileId;
    }

    public Task<Stream?> OpenReadAsync(string fileId, CancellationToken ct = default)
    {
        var path = PathFor(fileId);
        Stream? stream = File.Exists(path) ? File.OpenRead(path) : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string fileId, CancellationToken ct = default)
    {
        var path = PathFor(fileId);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    // Path.GetFileName strips any directory part, so an id can never escape the root folder.
    private static string PathFor(string fileId) =>
        Path.Combine(Root, Path.GetFileName(fileId));
}
