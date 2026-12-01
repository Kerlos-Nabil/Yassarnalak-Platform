
namespace Yassarnalak.Domain.Entities;

public class Qualification
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string ProfessionalId { get; set; } = null!;

    public Professional Professional { get; set; } = null!;
}
