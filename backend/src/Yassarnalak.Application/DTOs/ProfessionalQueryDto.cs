
public class ProfessionalQueryDto
{
    public string? Kind { get; set; }

    public string? Governorate { get; set; }

    public string? Area { get; set; }

    public string? Specialty { get; set; }

    public string? Difficulty { get; set; }

    public string? Search { get; set; }

    public string? SortBy { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 12;
}

