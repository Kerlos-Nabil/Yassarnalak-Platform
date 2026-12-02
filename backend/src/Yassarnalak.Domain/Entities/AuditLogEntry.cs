namespace Yassarnalak.Domain.Entities;

public class AuditLogEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string AdminId { get; set; } = null!;
    
    public string Action { get; set; } = null!;
    
    public string? TargetType { get; set; }
    
    public string? TargetId { get; set; }
    
    public string? Details { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}