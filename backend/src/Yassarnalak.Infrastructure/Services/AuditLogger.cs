using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Interfaces;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Services;

public class AuditLogger : IAuditLogger
{
    private readonly ApplicationDbContext _context;

    public AuditLogger(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        string adminId,
        string action,
        string? targetType = null,
        string? targetId = null,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new AuditLogEntry
        {
            AdminId = adminId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            Details = details,
            CreatedAt = DateTimeOffset.UtcNow
        };

        // Staged on the shared scoped DbContext so callers persist entity + audit entry together via IUnitOfWork.
        await _context.AuditLogEntries.AddAsync(entry, cancellationToken);
    }
}