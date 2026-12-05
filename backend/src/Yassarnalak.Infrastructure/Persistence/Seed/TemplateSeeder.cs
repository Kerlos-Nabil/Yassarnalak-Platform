using Microsoft.EntityFrameworkCore;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

public static class TemplateSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken ct = default)
    {
        var existingIds = await db.ExerciseTemplates.Select(t => t.Id).ToListAsync(ct);

        var missing = BuildTemplates().Where(t => !existingIds.Contains(t.Id)).ToList();
        if (missing.Count == 0)
        {
            return;
        }

        db.ExerciseTemplates.AddRange(missing);
        await db.SaveChangesAsync(ct);
    }

    private static List<ExerciseTemplate> BuildTemplates() => new()
    {
        new ExerciseTemplate
        {
            Id = "spelling",
            Name = "اختيار الإملاء",
            SkillArea = "spelling",
            Description = "اختيار الكتابة الصحيحة للكلمة",
            LayoutKey = "spelling",
            Fields = StandardFields("الكلمة الصحيحة", "اكتب الكلمة بالتشكيل")
        },
        new ExerciseTemplate
        {
            Id = "listen-choose",
            Name = "استمع واختر",
            SkillArea = "reading",
            Description = "يسمع الطفل كلمة ثم يختارها",
            LayoutKey = "listen-choose",
            Fields = StandardFields("الكلمة المسموعة", "اكتب الكلمة بالتشكيل")
        },
        new ExerciseTemplate
        {
            Id = "letter-sound",
            Name = "الحرف والصوت",
            SkillArea = "reading",
            Description = "ربط الصوت بالحرف المناسب",
            LayoutKey = "letter-sound",
            Fields = StandardFields("الكلمة المسموعة", "الكلمة التي سيسمعها الطفل")
        },
        new ExerciseTemplate
        {
            Id = "complete-word",
            Name = "أكمل الكلمة",
            SkillArea = "spelling",
            Description = "اختيار الحرف الناقص في الكلمة",
            LayoutKey = "complete-word",
            Fields = StandardFields("الكلمة الكاملة", "اكتب الكلمة كاملة بالتشكيل")
        }
    };

    private static List<TemplateField> StandardFields(string audioLabel, string audioHelp) => new()
    {
        new TemplateField { key = "question", Label = "نص السؤال", Required = true },
        new TemplateField { key = "audioText", Label = audioLabel, Required = true, HelpText = audioHelp },
        new TemplateField { key = "options", Label = "الخيارات", Required = true, Min = 2, Max = 4 }
    };
}
