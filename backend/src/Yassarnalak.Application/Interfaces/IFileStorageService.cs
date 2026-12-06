namespace Yassarnalak.Application.Interfaces;

/// <summary>
/// Saves, reads and deletes uploaded files. The caller never builds a path:
/// it receives an opaque file id and uses that id from then on.
/// </summary>
public interface IFileStorageService
{
    /// <returns>The file id (a reference) that identifies the stored file.</returns>
    Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken ct = default);

    /// <returns>The file content, or null if the id is unknown.</returns>
    Task<Stream?> OpenReadAsync(string fileId, CancellationToken ct = default);

    Task DeleteAsync(string fileId, CancellationToken ct = default);
}
