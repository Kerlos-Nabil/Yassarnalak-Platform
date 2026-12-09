using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services;

public partial class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;
    private readonly string _rootPrefix;

    public LocalFileStorageService(IConfiguration configuration)
    {
        var configuredPath = configuration["FileStorage:RootPath"];
        var basePath = string.IsNullOrWhiteSpace(configuredPath)
            ? Path.Combine(AppContext.BaseDirectory, "storage")
            : configuredPath;

        _rootPath = Path.GetFullPath(basePath);
        _rootPrefix = _rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? _rootPath
            : _rootPath + Path.DirectorySeparatorChar;
    }

    public async Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        var safeFolder = SanitizeFolder(folder);
        var safeExt = SanitizeExtension(fileName);
        var storedFileName = $"f-{Guid.NewGuid():N}{safeExt}";
        var fileId = string.IsNullOrEmpty(safeFolder)
            ? storedFileName
            : $"{safeFolder}/{storedFileName}";

        var fullPath = ResolveSafePath(fileId)
            ?? throw new InvalidOperationException("Resolved storage path is invalid.");

        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var target = File.Create(fullPath);
        await content.CopyToAsync(target, ct);

        return fileId;
    }

    public Task<Stream?> OpenReadAsync(string fileId, CancellationToken ct = default)
    {
        var fullPath = ResolveSafePath(fileId);
        Stream? stream = fullPath is not null && File.Exists(fullPath)
            ? File.OpenRead(fullPath)
            : null;

        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string fileId, CancellationToken ct = default)
    {
        var fullPath = ResolveSafePath(fileId);
        if (fullPath is not null && File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string? ResolveSafePath(string fileId)
    {
        if (string.IsNullOrWhiteSpace(fileId))
        {
            return null;
        }

        var relative = fileId.Trim().Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        var combined = Path.GetFullPath(Path.Combine(_rootPath, relative));

        if (!combined.StartsWith(_rootPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return combined;
    }

    private static string SanitizeFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            return "files";
        }

        var parts = folder
            .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => SafeSegmentRegex().Replace(p, string.Empty))
            .Where(p => !string.IsNullOrEmpty(p) && p is not "." and not "..");

        var joined = string.Join('/', parts);
        return string.IsNullOrEmpty(joined) ? "files" : joined;
    }

    private static string SanitizeExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
        return SafeExtensionRegex().IsMatch(ext) ? ext : string.Empty;
    }

    [GeneratedRegex("[^a-zA-Z0-9_-]")]
    private static partial Regex SafeSegmentRegex();

    [GeneratedRegex("^\\.[a-z0-9]{1,8}$")]
    private static partial Regex SafeExtensionRegex();
}
