

namespace Yassarnalak.Domain.Entities;

public class ChildProfessionalLink
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string ChildId { get; set; } = null!;

    public string ProfessionalId { get; set; } = null!;

    public string Status { get; set; } = "active";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? EndedAt { get; set; }

    public Child Child { get; set; } = null!;

    public Professional Professional { get; set; } = null!;
}
