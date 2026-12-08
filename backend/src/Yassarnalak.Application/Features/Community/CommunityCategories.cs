namespace Yassarnalak.Application.Features.Community;

public record CommunityCategoryDefinition(string Key, string Label, string Blurb);

public static class CommunityCategories
{
    public static readonly IReadOnlyList<CommunityCategoryDefinition> All =
    [
        new("dyslexia", "عُسر القراءة", "أهالي أطفال عندهم صعوبة في القراءة والتهجي. أسئلة وإجابات موثّقة من الأخصائيين."),
        new("dysgraphia", "عُسر الكتابة", "صعوبات الخط والكتابة اليدوية والتعبير الكتابي، وإزاي نساعد أطفالنا."),
        new("dyscalculia", "عُسر الحساب", "صعوبة الأرقام والعمليات الحسابية، وطرق تبسيط الرياضيات للطفل."),
        new("attention", "الانتباه والمعالجة", "تشتت الانتباه وبطء المعالجة، وتنظيم الروتين والمذاكرة."),
        new("general", "استشارات عامة", "أسئلة عامة حول دعم الطفل والتعلّم والتعامل الأسري اليومي.")
    ];

    private static readonly Dictionary<string, CommunityCategoryDefinition> ByKey =
        All.ToDictionary(c => c.Key, StringComparer.OrdinalIgnoreCase);

    public static bool TryNormalize(string? category, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(category))
        {
            return false;
        }

        var trimmed = category.Trim();
        if (!ByKey.TryGetValue(trimmed, out var def))
        {
            return false;
        }

        normalized = def.Key;
        return true;
    }
}
