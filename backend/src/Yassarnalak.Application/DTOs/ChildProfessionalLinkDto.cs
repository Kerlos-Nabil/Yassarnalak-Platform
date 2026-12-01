
namespace Yassarnalak.Application.DTOs;

public class ChildProfessionalLinkDto
{
    public string Id { get; set; } = null!;

    public string ChildId { get; set; } = null!;

    public string ProfessionalId { get; set; } = null!;

    public string ProfessionalName { get; set; } = null!;

    public string Kind { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? EndedAt { get; set; }
}

