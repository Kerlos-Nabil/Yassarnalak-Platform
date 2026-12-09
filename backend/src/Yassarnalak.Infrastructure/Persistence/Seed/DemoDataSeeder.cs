using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds realistic Arabic test data on first startup so the platform is immediately usable
/// across all roles (Admin, Doctors, Specialists, Parents, Children, Bookings, Exercises,
/// Assignments, Leaderboard, Community Q&amp;A, and Notifications).
/// </summary>
public static class DemoDataSeeder
{
    private const string SentinelParentEmail = "ahmed.mansour@yassarnalak.eg";
    private const string SentinelExerciseTitle = "التمييز السمعي للحروف المتشابهة";
    private const string DemoPassword = "Yassarnalak@2026";
    private const string ChildPin = "1234";

    public static async Task SeedAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        ILogger logger,
        string? existingAdminId = null,
        CancellationToken ct = default)
    {
        // Fast-path idempotency check: skip immediately once all demo sections are present.
        if (await identity.FindByEmailAsync(SentinelParentEmail, ct) is not null
            && await db.Exercises.AnyAsync(e => e.Title == SentinelExerciseTitle, ct)
            && await db.Notifications.AnyAsync(ct))
        {
            return;
        }

        logger.LogInformation("Seeding realistic Arabic demo data for first run...");

        var adminId = await EnsureAdminIdAsync(identity, existingAdminId, ct);
        var today = ResolveEgyptToday();
        var now = DateTimeOffset.UtcNow;

        var (drKarim, drNadia, drHossam) = await SeedDoctorsAsync(identity, adminId, ct);
        var (specSara, specYoussef) = await SeedSpecialistsAsync(identity, adminId, ct);
        var (parentAhmed, parentMona, parentKhaled) = await SeedParentsAsync(identity, ct);

        var (yassin, jana, omar, layla, adam) = await SeedChildrenAsync(
            identity,
            parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            drKarim.Id, drNadia.Id, drHossam.Id,
            specSara.Id, specYoussef.Id,
            today,
            ct);

        await SeedBookingsAsync(db, parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            yassin.Id, layla.Id, omar.Id, jana.Id,
            drKarim.Id, drNadia.Id, drHossam.Id, today, now, ct);

        await SeedExercisesAndAssignmentsAsync(
            db, specSara.Id, specYoussef.Id,
            yassin.Id, omar.Id, jana.Id, layla.Id, adam.Id, ct);

        var qPublished1Id = await SeedCommunityAsync(
            db, parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            specSara.Id, specYoussef.Id, now, ct);

        await SeedNotificationsAsync(db, parentAhmed.Id, parentMona.Id, yassin.Id, qPublished1Id, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Realistic Arabic demo data seeded successfully.");
    }

    private static async Task<string> EnsureAdminIdAsync(
        IIdentityService identity,
        string? existingAdminId,
        CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(existingAdminId))
        {
            return existingAdminId;
        }

        var admin = await GetOrCreateUserAsync(
            identity,
            email: "admin@yassarnalak.eg",
            role: "Admin",
            factory: () => new ApplicationUser
            {
                FullName = "أحمد عبد الرحمن (مدير النظام)",
                PhoneNumber = "01000000001",
                Governorate = "القاهرة",
                Area = "مدينة نصر"
            },
            ct);

        return admin.Id;
    }

    private static async Task<(Doctor Karim, Doctor Nadia, Doctor Hossam)> SeedDoctorsAsync(
        IIdentityService identity,
        string adminId,
        CancellationToken ct)
    {
        var drKarim = await CreateDoctorAsync(
            identity,
            email: "dr.karim@yassarnalak.eg",
            fullName: "د. كريم المنشاوي",
            phone: "01001122334",
            governorate: "القاهرة",
            area: "مدينة نصر",
            specialty: "طب أطفال / مخ وأعصاب",
            clinicName: "عيادة المنشاوي التخصصية",
            clinicAddress: "14 شارع عباس العقاد، مدينة نصر، القاهرة",
            experienceYears: 12,
            price: 400m,
            avgRating: 4.9m,
            workDays: [0, 1, 2, 3, 4],
            slots: ["4:00 م", "5:00 م", "6:00 م", "7:00 م"],
            bio: "استشاري طب الأطفال ونمو المخ وتقييم صعوبات التعلم والانتباه لدى الأطفال.",
            approvedByAdminId: adminId,
            ct);

        var drNadia = await CreateDoctorAsync(
            identity,
            email: "dr.nadia@yassarnalak.eg",
            fullName: "د. نادية الشريف",
            phone: "01012233445",
            governorate: "الجيزة",
            area: "الدقي",
            specialty: "أخصائي تخاطب",
            clinicName: "مركز النطق السليم",
            clinicAddress: "28 شارع مصدق، الدقي، الجيزة",
            experienceYears: 9,
            price: 350m,
            avgRating: 4.8m,
            workDays: [0, 1, 2, 4, 6],
            slots: ["5:00 م", "6:00 م", "7:00 م", "8:00 م"],
            bio: "متخصصة في تقييم وتأهيل اضطرابات النطق والتخاطب وعُسر القراءة المبكر.",
            approvedByAdminId: adminId,
            ct);

        var drHossam = await CreateDoctorAsync(
            identity,
            email: "dr.hossam@yassarnalak.eg",
            fullName: "د. حسام الدين طارق",
            phone: "01023344556",
            governorate: "الإسكندرية",
            area: "سموحة",
            specialty: "أخصائي نفسي",
            clinicName: "عيادة إشراقة للطفولة",
            clinicAddress: "7 شارع فوزي معاذ، سموحة، الإسكندرية",
            experienceYears: 10,
            price: 380m,
            avgRating: 4.7m,
            workDays: [1, 2, 3, 4],
            slots: ["4:00 م", "5:30 م", "7:00 م"],
            bio: "أخصائي نفسي إكلينيكي للأطفال وبرامج الدعم السلوكي والانتباه والتركيز.",
            approvedByAdminId: adminId,
            ct);

        // Keep one doctor Pending so the Admin review queue has a realistic request.
        _ = await CreateDoctorAsync(
            identity,
            email: "dr.mariam@yassarnalak.eg",
            fullName: "د. مريم فؤاد",
            phone: "01034455667",
            governorate: "القاهرة",
            area: "المعادي",
            specialty: "أخصائي صعوبات تعلم",
            clinicName: "مركز البداية للتعلّم",
            clinicAddress: "شارع 9، المعادي، القاهرة",
            experienceYears: 5,
            price: 320m,
            avgRating: null,
            workDays: [0, 1, 3, 4],
            slots: ["4:00 م", "5:00 م", "6:00 م"],
            bio: "تقييم وتشخيص حالات عُسر القراءة والكتابة ووضع الخطط العلاجية.",
            approvedByAdminId: null,
            ct);

        return (drKarim, drNadia, drHossam);
    }

    private static async Task<(Specialist Sara, Specialist Youssef)> SeedSpecialistsAsync(
        IIdentityService identity,
        string adminId,
        CancellationToken ct)
    {
        var specSara = await CreateSpecialistAsync(
            identity,
            email: "sara.khatib@yassarnalak.eg",
            fullName: "أ. سارة الخطيب",
            phone: "01112233445",
            governorate: "القاهرة",
            area: "مصر الجديدة",
            specialization: "أخصائي تخاطب",
            workplace: "مركز خطوة للتأهيل",
            experienceYears: 7,
            avgRating: 4.9m,
            bio: "متابعة برامج الوعي الصوتي وتدريبات التمييز السمعي والقراءة للأطفال.",
            approvedByAdminId: adminId,
            ct);

        var specYoussef = await CreateSpecialistAsync(
            identity,
            email: "youssef.naggar@yassarnalak.eg",
            fullName: "أ. يوسف النجار",
            phone: "01123344556",
            governorate: "الجيزة",
            area: "المهندسين",
            specialization: "أخصائي صعوبات تعلم",
            workplace: "أكاديمية نبض التعلم",
            experienceYears: 6,
            avgRating: 4.8m,
            bio: "تصميم تمارين علاجية تفاعلية لعُسر الكتابة والحساب وتنمية التركيز.",
            approvedByAdminId: adminId,
            ct);

        // Keep one specialist Pending for Admin approval workflow.
        _ = await CreateSpecialistAsync(
            identity,
            email: "heba.pending@yassarnalak.eg",
            fullName: "أ. هبة سليمان",
            phone: "01134455667",
            governorate: "الإسكندرية",
            area: "سيدي جابر",
            specialization: "تربية خاصة",
            workplace: "مركز الأمل للتربية الخاصة",
            experienceYears: 4,
            avgRating: null,
            bio: "أخصائية تربية خاصة وتعديل سلوك وتنمية مهارات ما قبل القراءة.",
            approvedByAdminId: null,
            ct);

        return (specSara, specYoussef);
    }

    private static async Task<(Parent Ahmed, Parent Mona, Parent Khaled)> SeedParentsAsync(
        IIdentityService identity,
        CancellationToken ct)
    {
        var parentAhmed = await CreateParentAsync(
            identity, SentinelParentEmail, "أحمد منصور", "01201122334",
            "القاهرة", "مدينة نصر", "10 شارع مكرم عبيد، مدينة نصر", "أب", ct);

        var parentMona = await CreateParentAsync(
            identity, "mona.abdelaziz@yassarnalak.eg", "منى عبد العزيز", "01212233445",
            "الجيزة", "الدقي", "18 شارع التحرير، الدقي", "أم", ct);

        var parentKhaled = await CreateParentAsync(
            identity, "khaled.ibrahim@yassarnalak.eg", "خالد إبراهيم", "01223344556",
            "الإسكندرية", "سموحة", "22 شارع فيكتور عمانويل، سموحة", "أب", ct);

        return (parentAhmed, parentMona, parentKhaled);
    }

    private static async Task<(Child Yassin, Child Jana, Child Omar, Child Layla, Child Adam)> SeedChildrenAsync(
        IIdentityService identity,
        string parentAhmedId,
        string parentMonaId,
        string parentKhaledId,
        string drKarimId,
        string drNadiaId,
        string drHossamId,
        string specSaraId,
        string specYoussefId,
        DateOnly today,
        CancellationToken ct)
    {
        var yassin = await CreateChildAsync(
            identity, parentAhmedId, drKarimId, specSaraId,
            "yassin_ahmed", "ياسين أحمد", "ياسين البطل", new DateOnly(2018, 4, 15), "male",
            LearningDifficulty.Dyslexia,
            [today.AddDays(-3), today.AddDays(-2), today.AddDays(-1), today, today, today, today, today], ct);

        var jana = await CreateChildAsync(
            identity, parentKhaledId, drHossamId, specYoussefId,
            "jana_khaled", "جنى خالد", "نجمة القراءة", new DateOnly(2017, 9, 22), "female",
            LearningDifficulty.Attention,
            [today.AddDays(-2), today.AddDays(-1), today, today, today, today], ct);

        var omar = await CreateChildAsync(
            identity, parentMonaId, drNadiaId, specSaraId,
            "omar_mona", "عمر منى", "عمر المبدع", new DateOnly(2018, 11, 3), "male",
            LearningDifficulty.Dysgraphia,
            [today.AddDays(-1), today, today, today, today], ct);

        var layla = await CreateChildAsync(
            identity, parentAhmedId, drNadiaId, specSaraId,
            "layla_ahmed", "ليلى أحمد", "ليلى الذكية", new DateOnly(2019, 2, 18), "female",
            LearningDifficulty.Dyscalculia,
            [today.AddDays(-1), today, today], ct);

        var adam = await CreateChildAsync(
            identity, parentKhaledId, drHossamId, specYoussefId,
            "adam_khaled", "آدم خالد", "آدم الشجاع", new DateOnly(2019, 7, 10), "male",
            LearningDifficulty.Dyslexia,
            [today, today], ct);

        _ = await CreateChildAsync(
            identity, parentMonaId, null, specYoussefId,
            "nour_mona", "نور منى", "نور القمر", new DateOnly(2020, 1, 25), "female",
            LearningDifficulty.Unknown,
            [today], ct);

        return (yassin, jana, omar, layla, adam);
    }

    private static async Task SeedBookingsAsync(
        ApplicationDbContext db,
        string parentAhmedId,
        string parentMonaId,
        string parentKhaledId,
        string yassinId,
        string laylaId,
        string omarId,
        string janaId,
        string drKarimId,
        string drNadiaId,
        string drHossamId,
        DateOnly today,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (await db.Bookings.AnyAsync(b => b.ParentId == parentAhmedId, ct))
        {
            return;
        }

        var examined = new Booking
        {
            ParentId = parentAhmedId,
            ChildId = yassinId,
            DoctorId = drKarimId,
            Date = today.AddDays(-2),
            Slot = "5:00 م",
            Notes = "متابعة تقييم القراءة والوعي الصوتي لياسين.",
            CreatedAt = now.AddDays(-5)
        };
        examined.MarkExamined(now.AddDays(-2));

        var upcoming1 = new Booking
        {
            ParentId = parentAhmedId,
            ChildId = laylaId,
            DoctorId = drNadiaId,
            Date = today.AddDays(2),
            Slot = "6:00 م",
            Notes = "كشف مبدئي لصعوبات الحساب والتركيز.",
            CreatedAt = now.AddDays(-1)
        };

        var upcoming2 = new Booking
        {
            ParentId = parentMonaId,
            ChildId = omarId,
            DoctorId = drNadiaId,
            Date = today.AddDays(3),
            Slot = "5:00 م",
            Notes = "استشارة خط اليد وعُسر الكتابة.",
            CreatedAt = now
        };

        var cancelled = new Booking
        {
            ParentId = parentKhaledId,
            ChildId = janaId,
            DoctorId = drHossamId,
            Date = today.AddDays(1),
            Slot = "7:00 م",
            Notes = "موعد مؤجل بسبب ظروف السفر.",
            CreatedAt = now.AddDays(-2)
        };
        cancelled.Cancel(now.AddDays(-1));

        db.Bookings.AddRange(examined, upcoming1, upcoming2, cancelled);
    }

    private static async Task SeedExercisesAndAssignmentsAsync(
        ApplicationDbContext db,
        string specSaraId,
        string specYoussefId,
        string yassinId,
        string omarId,
        string janaId,
        string laylaId,
        string adamId,
        CancellationToken ct)
    {
        if (await db.Exercises.AnyAsync(e => e.SpecialistId == specSaraId, ct))
        {
            return;
        }

        var existingTemplateIds = await db.ExerciseTemplates
            .AsNoTracking()
            .Select(t => t.Id)
            .ToHashSetAsync(ct);

        if (!existingTemplateIds.Contains("listen-choose")
            || !existingTemplateIds.Contains("complete-word")
            || !existingTemplateIds.Contains("spelling")
            || !existingTemplateIds.Contains("letter-sound"))
        {
            return;
        }

        var exListening = CreatePublishedExercise(
            specSaraId, "listen-choose", SentinelExerciseTitle, LearningDifficulty.Dyslexia, "reading", SkillLevel.Easy,
            "استمع جيدًا ثم اختر الكلمة الصحيحة بالتشكيل.",
            "تمرين تأسيسي للتمييز بين القاف والكاف والسين والصاد.",
            [
                MakeQ("اختر الكلمة التي سمعتها: «قَلَم»", "أ", ("أ", "قَلَم"), ("ب", "كَلَم"), ("ج", "عَلَم")),
                MakeQ("اختر الكلمة التي سمعتها: «سَمَاء»", "ب", ("أ", "صَمَاء"), ("ب", "سَمَاء"), ("ج", "ثَمَاء")),
                MakeQ("اختر الكلمة التي سمعتها: «ضَوْء»", "أ", ("أ", "ضَوْء"), ("ب", "دَوْء"), ("ج", "طَوْء")),
                MakeQ("اختر الكلمة التي سمعتها: «ثَعْلَب»", "ج", ("أ", "سَعْلَب"), ("ب", "تَعْلَب"), ("ج", "ثَعْلَب")),
                MakeQ("اختر الكلمة التي سمعتها: «ذِئْب»", "ب", ("أ", "زِئْب"), ("ب", "ذِئْب"), ("ج", "دِئْب"))
            ]);

        var exCompleteWord = CreatePublishedExercise(
            specSaraId, "complete-word", "إكمال الكلمة بالحرف الناقص", LearningDifficulty.Dysgraphia, "spelling", SkillLevel.Easy,
            "أكمل الكلمة التالية باختيار الحرف الصحيح.",
            "مناسب لتعزيز التهجئة والربط البصري.",
            [
                MakeQ("مَدْرَ...ة", "أ", ("أ", "س"), ("ب", "ص"), ("ج", "ث")),
                MakeQ("كِتَا...", "ب", ("أ", "ت"), ("ب", "ب"), ("ج", "ث")),
                MakeQ("شَمْ...", "ج", ("أ", "ص"), ("ب", "ث"), ("ج", "س")),
                MakeQ("...َمَر", "أ", ("أ", "ق"), ("ب", "ك"), ("ج", "غ")),
                MakeQ("عُصْ...ور", "ب", ("أ", "ق"), ("ب", "ف"), ("ج", "و"))
            ]);

        var exNumbers = CreatePublishedExercise(
            specYoussefId, "spelling", "رحلة الأرقام والعد السريع", LearningDifficulty.Dyscalculia, "math", SkillLevel.Medium,
            "احسب الناتج الصحيح بهدوء ثم اختر الرقم المناسب.",
            "يدرّب الطفل على الجمع البسيط ومقارنة الأعداد.",
            [
                MakeQ("ما ناتج ٣ + ٤ ؟", "ب", ("أ", "٦"), ("ب", "٧"), ("ج", "٨")),
                MakeQ("ما ناتج ٩ - ٣ ؟", "أ", ("أ", "٦"), ("ب", "٥"), ("ج", "٧")),
                MakeQ("أي عدد أكبر من ٨ ؟", "ج", ("أ", "٥"), ("ب", "٧"), ("ج", "١٠")),
                MakeQ("ما ناتج ٥ + ٥ ؟", "ب", ("أ", "٩"), ("ب", "١٠"), ("ج", "١١")),
                MakeQ("العدد التالي بعد ١٣ هو:", "أ", ("أ", "١٤"), ("ب", "١٢"), ("ج", "١٥"))
            ]);

        var exAttention = CreatePublishedExercise(
            specYoussefId, "letter-sound", "تتبع الصوت والانتباه البصري", LearningDifficulty.Attention, "reading", SkillLevel.Medium,
            "ركّز في أول حرف في كل كلمة واختر الكلمة المطابقة.",
            "يساعد على زيادة مدة التركيز البصري والسمعي.",
            [
                MakeQ("أي كلمة تبدأ بحرف «الباء»؟", "أ", ("أ", "بَيْت"), ("ب", "تُفَّاح"), ("ج", "نَجْم")),
                MakeQ("أي كلمة تبدأ بحرف «الميم»؟", "ج", ("أ", "قَمَر"), ("ب", "شَجَرَة"), ("ج", "مِفْتَاح")),
                MakeQ("أي كلمة تحتوي على حرف «العين»؟", "ب", ("أ", "وَرْدَة"), ("ب", "عِنَب"), ("ج", "سَمَك")),
                MakeQ("أي كلمة تنتهي بحرف «الراء»؟", "أ", ("أ", "بَحْر"), ("ب", "سَحَاب"), ("ج", "كِتَاب")),
                MakeQ("أي كلمة تبدأ بحرف «الألف»؟", "ج", ("أ", "بَحْر"), ("ب", "دَفْتَر"), ("ج", "أَسَد"))
            ]);

        var exDraft = Exercise.CreateDraft(
            specSaraId, "complete-word", "مسودة: تكوين الجمل البسيطة", LearningDifficulty.Dyslexia, "reading", SkillLevel.Hard,
            [MakeQ("الولد ... إلى المدرسة", "أ", ("أ", "يذهب"), ("ب", "يكتب"))],
            "اقرأ الجملة واختر الفعل المناسب.",
            "مسودة قيد الإعداد لإضافة 4 أسئلة أخرى.");

        db.Exercises.AddRange(exListening, exCompleteWord, exNumbers, exAttention, exDraft);

        var done1 = Assignment.Create(exListening, yassinId, specSaraId);
        done1.MarkCompleted();

        var done2 = Assignment.Create(exCompleteWord, omarId, specSaraId);
        done2.MarkCompleted();

        var done3 = Assignment.Create(exAttention, janaId, specYoussefId);
        done3.MarkCompleted();

        db.Assignments.AddRange(
            done1, done2, done3,
            Assignment.Create(exCompleteWord, yassinId, specSaraId),
            Assignment.Create(exListening, laylaId, specSaraId),
            Assignment.Create(exNumbers, laylaId, specYoussefId),
            Assignment.Create(exAttention, omarId, specYoussefId),
            Assignment.Create(exNumbers, adamId, specYoussefId));
    }

    private static async Task<string?> SeedCommunityAsync(
        ApplicationDbContext db,
        string parentAhmedId,
        string parentMonaId,
        string parentKhaledId,
        string specSaraId,
        string specYoussefId,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (await db.Questions.AnyAsync(q => q.ParentId == parentAhmedId, ct))
        {
            return null;
        }

        var qPublished1 = CreatePublishedQuestion(
            parentAhmedId, specSaraId, "dyslexia",
            "ابني يخلط بين الحروف المتشابهة في القراءة، كيف أساعده في المنزل؟",
            "ابني ياسين في الصف الثاني الابتدائي ويخلط أحيانًا بين (ب، ت، ث) و(ق، ك) عند القراءة بصوت عالٍ. ما أفضل نشاط منزلي يومي بجانب جلسات التخاطب؟",
            "ننصح بالتركيز على حرف واحد في كل جلسة مدتها 10 دقائق باستخدام البطاقات الملوّنة والرسم بالرمل أو الصلصال، ثم ممارسة تمارين التمييز السمعي الموجودة على المنصة دون ضغط أو استعجال.",
            now.AddDays(-6), now.AddDays(-5));

        var qPublished2 = CreatePublishedQuestion(
            parentMonaId, specYoussefId, "dysgraphia",
            "كيف نحسّن مسكة القلم وتنظيم السطر لطفل يعاني من عُسر الكتابة؟",
            "عمر يضغط بقوة على القلم وتتعب يده سريعًا بعد سطرين فقط، كما تخرج الكلمات عن السطر. هل توجد تمارين لعضلات اليد الدقيقة؟",
            "أنشطة تقوية الأصابع مثل اللعب بالمشابك والصلصال وتتبّع النقاط قبل الكتابة مفيدة جدًا، كما يُفضل استخدام أقلام مثلثة مريحة ودفاتر بمسافات واضحة بين السطور مع فترات راحة قصيرة.",
            now.AddDays(-4), now.AddDays(-3));

        var qPublished3 = CreatePublishedQuestion(
            parentKhaledId, specYoussefId, "attention",
            "طرق عملية لتنظيم وقت المذاكرة لطفل سريع التشتت",
            "ابنتي جنى تفقد تركيزها بعد 7 دقائق تقريبًا من بدء المذاكرة. كيف نقسم وقتها بطريقة مشجعة؟",
            "جرّبوا قاعدة (10 دقائق تركيز + 3 دقائق حركة أو مكافأة بصرية)، وإبعاد المشتتات عن مكتب المذاكرة، والاحتفال بالحفاظ على السلسلة اليومية في المنصة لتعزيز الدافعية.",
            now.AddDays(-3), now.AddDays(-2));

        var qPending1 = new Question
        {
            ParentId = parentAhmedId,
            Category = "dyscalculia",
            Title = "كيف أساعد ليلى في فهم الجمع والطرح بالأشياء المحسوسة؟",
            Body = "ليلى تحفظ الأرقام شفهيًا لكنها تتلخبط عند جمع رقمين معًا. ما الأدوات البسيطة المناسبة في البيت؟",
            Status = QuestionStatus.Pending,
            CreatedAt = now.AddHours(-12)
        };

        var qPending2 = new Question
        {
            ParentId = parentMonaId,
            Category = "general",
            Title = "ما المدة المثالية لتمارين المنصة يوميًا للأطفال؟",
            Body = "هل يفضّل أن ينهي الطفل تمرينًا واحدًا يوميًا أم أكثر للحفاظ على حماسه دون إرهاق؟",
            Status = QuestionStatus.Pending,
            CreatedAt = now.AddHours(-4)
        };

        db.Questions.AddRange(qPublished1, qPublished2, qPublished3, qPending1, qPending2);

        db.QuestionLikes.AddRange(
            new QuestionLike { QuestionId = qPublished1.Id, ParentId = parentMonaId, CreatedAt = now.AddDays(-4) },
            new QuestionLike { QuestionId = qPublished1.Id, ParentId = parentKhaledId, CreatedAt = now.AddDays(-3) },
            new QuestionLike { QuestionId = qPublished2.Id, ParentId = parentAhmedId, CreatedAt = now.AddDays(-2) },
            new QuestionLike { QuestionId = qPublished3.Id, ParentId = parentAhmedId, CreatedAt = now.AddDays(-1) });

        return qPublished1.Id;
    }

    private static async Task SeedNotificationsAsync(
        ApplicationDbContext db,
        string parentAhmedId,
        string parentMonaId,
        string yassinId,
        string? qPublished1Id,
        CancellationToken ct)
    {
        if (await db.Notifications.AnyAsync(n => n.UserId == parentAhmedId, ct))
        {
            return;
        }

        db.Notifications.AddRange(
            Notification.Create(
                parentAhmedId,
                NotificationType.QuestionAnswered,
                "تمت الإجابة على سؤالك",
                "أجابت أ. سارة الخطيب على استفسارك في مجتمع عُسر القراءة.",
                targetType: "question",
                targetId: qPublished1Id),
            Notification.Create(
                parentAhmedId,
                NotificationType.ExerciseAssigned,
                "تمرين جديد لياسين وليلى",
                "تم تكليف أطفالك بتمارين تفاعلية جديدة لرفع نقاطهم في لوحة المتصدرين.",
                targetType: "assignment",
                targetId: yassinId),
            Notification.Create(
                parentMonaId,
                NotificationType.QuestionAnswered,
                "تمت الإجابة على سؤالك",
                "أجاب أ. يوسف النجار على استفسارك حول عُسر الكتابة.",
                targetType: "question",
                targetId: null),
            Notification.Create(
                yassinId,
                NotificationType.ExerciseAssigned,
                "مهمة جديدة بانتظارك يا بطل!",
                "أكمل تمرين «إكمال الكلمة بالحرف الناقص» واحصل على +3 نقاط جديدة.",
                targetType: "assignment",
                targetId: yassinId));
    }

    private static async Task<TUser> GetOrCreateUserAsync<TUser>(
        IIdentityService identity,
        string email,
        string role,
        Func<TUser> factory,
        CancellationToken ct)
        where TUser : ApplicationUser
    {
        if (await identity.FindByEmailAsync(email, ct) is TUser existing)
        {
            return existing;
        }

        var user = factory();
        user.UserName = email;
        user.Email = email;
        user.EmailConfirmed = true;
        user.IsActive = true;
        user.Status = UserStatus.Active;

        await identity.CreateUserWithRoleAsync(user, DemoPassword, role, ct);
        return user;
    }

    private static Task<Doctor> CreateDoctorAsync(
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string specialty,
        string clinicName,
        string clinicAddress,
        short experienceYears,
        decimal price,
        decimal? avgRating,
        int[] workDays,
        string[] slots,
        string bio,
        string? approvedByAdminId,
        CancellationToken ct) =>
        GetOrCreateUserAsync(
            identity,
            email,
            "Doctor",
            () =>
            {
                var doctor = new Doctor
                {
                    FullName = fullName,
                    PhoneNumber = phone,
                    Governorate = governorate,
                    Area = area,
                    Specialty = specialty,
                    ClinicName = clinicName,
                    ClinicAddress = clinicAddress,
                    Workplace = clinicName,
                    ExperienceYears = experienceYears,
                    Price = price,
                    AvgRating = avgRating,
                    WorkDaysJson = JsonSerializer.Serialize(workDays),
                    SlotsJson = JsonSerializer.Serialize(slots),
                    Bio = bio
                };

                if (!string.IsNullOrWhiteSpace(approvedByAdminId))
                {
                    doctor.Approve(approvedByAdminId);
                }

                return doctor;
            },
            ct);

    private static Task<Specialist> CreateSpecialistAsync(
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string specialization,
        string workplace,
        short experienceYears,
        decimal? avgRating,
        string bio,
        string? approvedByAdminId,
        CancellationToken ct) =>
        GetOrCreateUserAsync(
            identity,
            email,
            "Specialist",
            () =>
            {
                var specialist = new Specialist
                {
                    FullName = fullName,
                    PhoneNumber = phone,
                    Governorate = governorate,
                    Area = area,
                    Specialization = specialization,
                    Workplace = workplace,
                    ExperienceYears = experienceYears,
                    AvgRating = avgRating,
                    Bio = bio
                };

                if (!string.IsNullOrWhiteSpace(approvedByAdminId))
                {
                    specialist.Approve(approvedByAdminId);
                }

                return specialist;
            },
            ct);

    private static Task<Parent> CreateParentAsync(
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string address,
        string relationType,
        CancellationToken ct) =>
        GetOrCreateUserAsync(
            identity,
            email,
            "Parent",
            () => new Parent
            {
                FullName = fullName,
                PhoneNumber = phone,
                Governorate = governorate,
                Area = area,
                Address = address,
                RelationType = relationType
            },
            ct);

    private static async Task<Child> CreateChildAsync(
        IIdentityService identity,
        string parentId,
        string? doctorId,
        string? specialistId,
        string username,
        string fullName,
        string nickname,
        DateOnly birthDate,
        string gender,
        LearningDifficulty difficulty,
        IEnumerable<DateOnly> activityDates,
        CancellationToken ct)
    {
        if (await identity.FindByNameAsync(username, ct) is Child existing)
        {
            return existing;
        }

        var child = new Child
        {
            UserName = username,
            FullName = fullName,
            Nickname = nickname,
            BirthDate = birthDate,
            Gender = gender,
            LearningDifficulty = difficulty,
            ParentId = parentId,
            DoctorId = doctorId,
            SpecialistId = specialistId,
            IsActive = true,
            Status = UserStatus.Active
        };

        foreach (var date in activityDates)
        {
            child.RecordTaskCompletion(date);
        }

        child.PasswordHash = identity.HashPassword(child, ChildPin);
        await identity.CreateUserWithRoleAsync(child, password: null, "Child", ct);

        return child;
    }

    private static Exercise CreatePublishedExercise(
        string specialistId,
        string templateId,
        string title,
        LearningDifficulty difficulty,
        string skillArea,
        SkillLevel level,
        string audioText,
        string privateNote,
        IEnumerable<ExerciseQuestion> questions)
    {
        var exercise = Exercise.CreateDraft(
            specialistId, templateId, title, difficulty, skillArea, level, questions, audioText, privateNote);
        exercise.MarkPublished();
        return exercise;
    }

    private static Question CreatePublishedQuestion(
        string parentId,
        string specialistId,
        string category,
        string title,
        string body,
        string answerBody,
        DateTimeOffset createdAt,
        DateTimeOffset answeredAt)
    {
        var question = new Question
        {
            ParentId = parentId,
            Category = category,
            Title = title,
            Body = body,
            CreatedAt = createdAt
        };

        question.MarkAnswered(answeredAt);
        question.Answer = new Answer
        {
            QuestionId = question.Id,
            SpecialistId = specialistId,
            Body = answerBody,
            CreatedAt = answeredAt
        };
        question.Publish(answeredAt);

        return question;
    }

    private static ExerciseQuestion MakeQ(
        string questionText,
        string correctOptionId,
        params (string Id, string Text)[] options) =>
        new()
        {
            Question = questionText,
            CorrectOptionId = correctOptionId,
            Options = options
                .Select(o => new ExerciseOption { Id = o.Id, Text = o.Text })
                .ToList()
        };

    private static DateOnly ResolveEgyptToday()
    {
        foreach (var id in new[] { "Egypt Standard Time", "Africa/Cairo" })
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(id);
                return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));
            }
            catch (TimeZoneNotFoundException)
            {
            }
        }

        return DateOnly.FromDateTime(DateTime.UtcNow.AddHours(2));
    }
}
