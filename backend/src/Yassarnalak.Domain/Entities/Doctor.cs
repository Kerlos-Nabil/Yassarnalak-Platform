
namespace Yassarnalak.Domain.Entities;

public class Doctor : Professional
{
    public string? ClinicName { get; set; }

    public decimal? Price { get; set; }

    public string? ClinicAddress { get; set; }

    public ICollection<Child> Children { get; set; } = new List<Child>();
}
