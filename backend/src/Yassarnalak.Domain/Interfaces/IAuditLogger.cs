namespace Yassarnalak.Domain.Interfaces;

public interface IAuditLogger
{
    Task LogAsync(string adminId,
        string action,
        string? targetType = null, 
        string? targetId = null,
        string? details = null,
        CancellationToken cancellationToken = default);
}