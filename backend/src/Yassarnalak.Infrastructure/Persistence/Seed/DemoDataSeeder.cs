using System.Text.Json;
using Microsoft.AspNetCore.Identity;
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
/// Focuses on Dyslexia (عُسر القراءة) and keeps every role's verification and login fields complete.
/// </summary>
public static class DemoDataSeeder
{
    private const string SentinelParentEmail = "ahmed.mansour@yassarnalak.eg";
    private const string SentinelChildEmail = "yassin.ahmed@yassarnalak.eg";
    private const string SentinelExerciseTitle = "التمييز السمعي للحروف المتشابهة";
    private const string LegacyNumbersExerciseTitle = "رحلة الأرقام والعد السريع";
    private const string DemoPassword = "Yassarnalak@2026";
    private const string ChildPin = "1234";

    private sealed record ChildSeedSpec(
        string Username,
        string Email,
        string ParentId,
        string? DoctorId,
        string? SpecialistId,
        string FullName,
        string Nickname,
        DateOnly BirthDate,
        string Gender,
        LearningDifficulty Difficulty,
        DateOnly[] ActivityDates);

    public static async Task SeedAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string? existingAdminId = null,
        CancellationToken ct = default)
    {
        // Fast-path idempotency check: skip once all v2 demo sections (including child emails,
        // doctor license numbers, and dyslexia-focused exercises) are present.
        if (await identity.FindByEmailAsync(SentinelParentEmail, ct) is not null
            && await identity.FindByEmailAsync(SentinelChildEmail, ct) is not null
            && await db.Doctors.AnyAsync(d => d.Email == "dr.karim@yassarnalak.eg" && d.LicenseNo != null, ct)
            && await db.Exercises.AnyAsync(e => e.Title == SentinelExerciseTitle, ct)
            && !await db.Exercises.AnyAsync(e => e.Title == LegacyNumbersExerciseTitle, ct)
            && await db.Notifications.AnyAsync(ct))
        {
            return;
        }

        logger.LogInformation("Seeding or synchronizing realistic Arabic dyslexia demo data...");

        var adminId = await EnsureAdminIdAsync(identity, existingAdminId, ct);
        var today = ResolveEgyptToday();
        var now = DateTimeOffset.UtcNow;

        var (drKarim, drNadia, drHossam) = await SeedDoctorsAsync(db, identity, adminId, ct);
        var (specSara, specYoussef) = await SeedSpecialistsAsync(db, identity, adminId, ct);
        var (parentAhmed, parentMona, parentKhaled) = await SeedParentsAsync(identity, ct);

        var (yassin, jana, omar, layla, adam, nour) = await SeedChildrenAsync(
            db,
            identity,
            userManager,
            parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            drKarim.Id, drNadia.Id, drHossam.Id,
            specSara.Id, specYoussef.Id,
            today,
            ct);

        await SeedBookingsAsync(
            db,
            parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            yassin.Id, layla.Id, omar.Id, jana.Id,
            drKarim.Id, drNadia.Id, drHossam.Id,
            today, now, ct);

        await SeedExercisesAndAssignmentsAsync(
            db,
            specSara.Id, specYoussef.Id,
            yassin.Id, omar.Id, jana.Id, layla.Id, adam.Id, nour.Id,
            ct);

        var qPublished1Id = await SeedCommunityAsync(
            db, parentAhmed.Id, parentMona.Id, parentKhaled.Id,
            specSara.Id, specYoussef.Id, now, ct);

        await SeedNotificationsAsync(db, parentAhmed.Id, parentMona.Id, yassin.Id, qPublished1Id, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Realistic Arabic dyslexia demo data seeded successfully.");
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
        ApplicationDbContext db,
        IIdentityService identity,
        string adminId,
        CancellationToken ct)
    {
        var drKarim = await CreateOrSyncDoctorAsync(
            db, identity,
            email: "dr.karim@yassarnalak.eg",
            fullName: "د. كريم المنشاوي",
            phone: "01001122334",
            governorate: "القاهرة",
            area: "مدينة نصر",
            specialty: "طب أطفال / مخ وأعصاب",
            licenseNo: "MED-EG-14820",
            clinicName: "عيادة المنشاوي التخصصية",
            clinicAddress: "14 شارع عباس العقاد، مدينة نصر، القاهرة",
            experienceYears: 12,
            price: 400m,
            avgRating: 4.9m,
            workDays: [0, 1, 2, 3, 4],
            slots: ["4:00 م", "5:00 م", "6:00 م", "7:00 م"],
            bio: "استشاري طب الأطفال ونمو المخ وتقييم عُسر القراءة والوعي الصوتي لدى الأطفال.",
            approvedByAdminId: adminId,
            ct);

        var drNadia = await CreateOrSyncDoctorAsync(
            db, identity,
            email: "dr.nadia@yassarnalak.eg",
            fullName: "د. نادية الشريف",
            phone: "01012233445",
            governorate: "الجيزة",
            area: "الدقي",
            specialty: "أخصائي تخاطب",
            licenseNo: "MED-EG-19305",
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

        var drHossam = await CreateOrSyncDoctorAsync(
            db, identity,
            email: "dr.hossam@yassarnalak.eg",
            fullName: "د. حسام الدين طارق",
            phone: "01023344556",
            governorate: "الإسكندرية",
            area: "سموحة",
            specialty: "أخصائي نفسي",
            licenseNo: "MED-EG-16712",
            clinicName: "عيادة إشراقة للطفولة",
            clinicAddress: "7 شارع فوزي معاذ، سموحة، الإسكندرية",
            experienceYears: 10,
            price: 380m,
            avgRating: 4.7m,
            workDays: [1, 2, 3, 4],
            slots: ["4:00 م", "5:30 م", "7:00 م"],
            bio: "أخصائي نفسي إكلينيكي للأطفال وبرامج الدعم السلوكي والنفسي لمواجهة عُسر القراءة وبناء الثقة.",
            approvedByAdminId: adminId,
            ct);

        // Keep one doctor Pending so the Admin review queue has a realistic complete request.
        _ = await CreateOrSyncDoctorAsync(
            db, identity,
            email: "dr.mariam@yassarnalak.eg",
            fullName: "د. مريم فؤاد",
            phone: "01034455667",
            governorate: "القاهرة",
            area: "المعادي",
            specialty: "أخصائي صعوبات تعلم",
            licenseNo: "MED-EG-22419",
            clinicName: "مركز البداية للتعلّم",
            clinicAddress: "شارع 9، المعادي، القاهرة",
            experienceYears: 5,
            price: 320m,
            avgRating: null,
            workDays: [0, 1, 3, 4],
            slots: ["4:00 م", "5:00 م", "6:00 م"],
            bio: "تقييم وتشخيص حالات عُسر القراءة وصعوبات الفهم القرائي ووضع الخطط العلاجية.",
            approvedByAdminId: null,
            ct);

        return (drKarim, drNadia, drHossam);
    }

    private static async Task<(Specialist Sara, Specialist Youssef)> SeedSpecialistsAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        string adminId,
        CancellationToken ct)
    {
        var specSara = await CreateOrSyncSpecialistAsync(
            db, identity,
            email: "sara.khatib@yassarnalak.eg",
            fullName: "أ. سارة الخطيب",
            phone: "01112233445",
            governorate: "القاهرة",
            area: "مصر الجديدة",
            specialization: "أخصائي تخاطب",
            licenseNo: "SPEC-EG-3104",
            workplace: "مركز خطوة للتأهيل",
            experienceYears: 7,
            avgRating: 4.9m,
            bio: "متابعة برامج الوعي الصوتي وتدريبات التمييز السمعي والقراءة للأطفال.",
            approvedByAdminId: adminId,
            ct);

        var specYoussef = await CreateOrSyncSpecialistAsync(
            db, identity,
            email: "youssef.naggar@yassarnalak.eg",
            fullName: "أ. يوسف النجار",
            phone: "01123344556",
            governorate: "الجيزة",
            area: "المهندسين",
            specialization: "أخصائي صعوبات تعلم",
            licenseNo: "SPEC-EG-4289",
            workplace: "أكاديمية نبض التعلم",
            experienceYears: 6,
            avgRating: 4.8m,
            bio: "تصميم تمارين علاجية تفاعلية لعُسر القراءة والتهجئة والوعي الصوتي وتنمية التركيز القرائي.",
            approvedByAdminId: adminId,
            ct);

        // Keep one specialist Pending for Admin approval workflow.
        _ = await CreateOrSyncSpecialistAsync(
            db, identity,
            email: "heba.pending@yassarnalak.eg",
            fullName: "أ. هبة سليمان",
            phone: "01134455667",
            governorate: "الإسكندرية",
            area: "سيدي جابر",
            specialization: "تربية خاصة",
            licenseNo: "SPEC-EG-5120",
            workplace: "مركز الأمل للتربية الخاصة",
            experienceYears: 4,
            avgRating: null,
            bio: "أخصائية تربية خاصة وتنمية مهارات ما قبل القراءة والوعي الصوتي للأطفال.",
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

    private static async Task<(Child Yassin, Child Jana, Child Omar, Child Layla, Child Adam, Child Nour)> SeedChildrenAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        UserManager<ApplicationUser> userManager,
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
        var specs = new[]
        {
            new ChildSeedSpec("yassin_ahmed", SentinelChildEmail, parentAhmedId, drKarimId, specSaraId,
                "ياسين أحمد", "ياسين البطل", new DateOnly(2018, 4, 15), "male",
                LearningDifficulty.Dyslexia,
                [today.AddDays(-3), today.AddDays(-2), today.AddDays(-1), today, today, today, today, today]),

            new ChildSeedSpec("jana_khaled", "jana.khaled@yassarnalak.eg", parentKhaledId, drHossamId, specYoussefId,
                "جنى خالد", "نجمة القراءة", new DateOnly(2017, 9, 22), "female",
                LearningDifficulty.Dyslexia,
                [today.AddDays(-2), today.AddDays(-1), today, today, today, today]),

            new ChildSeedSpec("omar_mona", "omar.mona@yassarnalak.eg", parentMonaId, drNadiaId, specSaraId,
                "عمر منى", "عمر المبدع", new DateOnly(2018, 11, 3), "male",
                LearningDifficulty.Dyslexia,
                [today.AddDays(-1), today, today, today, today]),

            new ChildSeedSpec("layla_ahmed", "layla.ahmed@yassarnalak.eg", parentAhmedId, drNadiaId, specSaraId,
                "ليلى أحمد", "ليلى الذكية", new DateOnly(2019, 2, 18), "female",
                LearningDifficulty.Dyslexia,
                [today.AddDays(-1), today, today]),

            new ChildSeedSpec("adam_khaled", "adam.khaled@yassarnalak.eg", parentKhaledId, drHossamId, specYoussefId,
                "آدم خالد", "آدم الشجاع", new DateOnly(2019, 7, 10), "male",
                LearningDifficulty.Dyslexia,
                [today, today]),

            new ChildSeedSpec("nour_mona", "nour.mona@yassarnalak.eg", parentMonaId, null, specYoussefId,
                "نور منى", "نور القمر", new DateOnly(2020, 1, 25), "female",
                LearningDifficulty.Unknown,
                [today])
        };

        var created = new List<Child>(specs.Length);
        foreach (var spec in specs)
        {
            created.Add(await CreateOrSyncChildAsync(db, identity, userManager, spec, ct));
        }

        return (created[0], created[1], created[2], created[3], created[4], created[5]);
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
        var existingBookings = await db.Bookings
            .Where(b => b.ParentId == parentAhmedId || b.ParentId == parentMonaId || b.ParentId == parentKhaledId)
            .ToListAsync(ct);

        if (existingBookings.Count > 0)
        {
            // Keep existing demo booking notes aligned with dyslexia-only focus.
            foreach (var booking in existingBookings)
            {
                if (booking.ChildId == laylaId && booking.Notes?.Contains("الحساب") == true)
                {
                    booking.Notes = "كشف مبدئي لتقييم عُسر القراءة والوعي الصوتي.";
                }
                else if (booking.ChildId == omarId && booking.Notes?.Contains("عُسر الكتابة") == true)
                {
                    booking.Notes = "متابعة تقييم القراءة والتمييز البصري للحروف.";
                }
            }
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
            Notes = "كشف مبدئي لتقييم عُسر القراءة والوعي الصوتي.",
            CreatedAt = now.AddDays(-1)
        };

        var upcoming2 = new Booking
        {
            ParentId = parentMonaId,
            ChildId = omarId,
            DoctorId = drNadiaId,
            Date = today.AddDays(3),
            Slot = "5:00 م",
            Notes = "متابعة تقييم القراءة والتمييز البصري للحروف.",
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
        string nourId,
        CancellationToken ct)
    {
        var templates = await db.ExerciseTemplates
            .AsNoTracking()
            .ToDictionaryAsync(t => t.Id, ct);

        if (!templates.ContainsKey("listen-choose")
            || !templates.ContainsKey("complete-word")
            || !templates.ContainsKey("spelling")
            || !templates.ContainsKey("letter-sound"))
        {
            return;
        }

        var existingExercises = await db.Exercises
            .Where(e => e.SpecialistId == specSaraId || e.SpecialistId == specYoussefId)
            .ToListAsync(ct);

        if (existingExercises.Count > 0)
        {
            SyncExistingDemoExercises(existingExercises, templates);
            await EnsureDemoChildHasPendingAssignmentAsync(db, existingExercises, janaId, specYoussefId, ct);
            await EnsureDemoChildHasPendingAssignmentAsync(db, existingExercises, nourId, specSaraId, ct);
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
            specSaraId, "complete-word", "إكمال الكلمة بالحرف الناقص", LearningDifficulty.Dyslexia, "spelling", SkillLevel.Easy,
            "أكمل الكلمة التالية باختيار الحرف الصحيح.",
            "مناسب لتعزيز التهجئة والربط البصري لحالات عُسر القراءة.",
            [
                MakeQ("مَدْرَ...ة", "أ", ("أ", "س"), ("ب", "ص"), ("ج", "ث")),
                MakeQ("كِتَا...", "ب", ("أ", "ت"), ("ب", "ب"), ("ج", "ث")),
                MakeQ("شَمْ...", "ج", ("أ", "ص"), ("ب", "ث"), ("ج", "س")),
                MakeQ("...َمَر", "أ", ("أ", "ق"), ("ب", "ك"), ("ج", "غ")),
                MakeQ("عُصْ...ور", "ب", ("أ", "ق"), ("ب", "ف"), ("ج", "و"))
            ]);

        var exSpelling = CreatePublishedExercise(
            specYoussefId, "spelling", "اختيار الإملاء الصحيح للكلمات", LearningDifficulty.Dyslexia, "spelling", SkillLevel.Medium,
            "اقرأ الخيارات بهدوء ثم اختر الكلمة المكتوبة إملائيًا بشكل صحيح.",
            "يساعد أطفال عُسر القراءة على التمييز البصري بين الكلمات المتقاربة في النطق.",
            BuildSpellingQuestions());

        var exLetterSound = CreatePublishedExercise(
            specYoussefId, "letter-sound", "الوعي الصوتي وتمييز الحروف", LearningDifficulty.Dyslexia, "reading", SkillLevel.Medium,
            "ركّز في أول حرف أو صوت في كل كلمة واختر الكلمة المطابقة.",
            "يساعد على تقوية الوعي الصوتي والربط بين الحرف وصوته.",
            BuildLetterSoundQuestions());

        var exDraft = Exercise.CreateDraft(
            specSaraId, "complete-word", "مسودة: تكوين الجمل البسيطة", LearningDifficulty.Dyslexia, "reading", SkillLevel.Hard,
            [MakeQ("الولد ... إلى المدرسة", "أ", ("أ", "يذهب"), ("ب", "يكتب"))],
            "اقرأ الجملة واختر الفعل المناسب.",
            "مسودة قيد الإعداد لإضافة 4 أسئلة أخرى.");

        db.Exercises.AddRange(exListening, exCompleteWord, exSpelling, exLetterSound, exDraft);

        var done1 = Assignment.Create(exListening, yassinId, specSaraId);
        done1.MarkCompleted();

        var done2 = Assignment.Create(exCompleteWord, omarId, specSaraId);
        done2.MarkCompleted();

        var done3 = Assignment.Create(exLetterSound, janaId, specYoussefId);
        done3.MarkCompleted();

        // Ensure every seeded child has multiple pending dyslexia exercises on their dashboard.
        db.Assignments.AddRange(
            done1, done2, done3,
            Assignment.Create(exCompleteWord, yassinId, specSaraId),
            Assignment.Create(exSpelling, yassinId, specYoussefId),
            Assignment.Create(exListening, janaId, specSaraId),
            Assignment.Create(exCompleteWord, janaId, specSaraId),
            Assignment.Create(exSpelling, janaId, specYoussefId),
            Assignment.Create(exListening, laylaId, specSaraId),
            Assignment.Create(exSpelling, laylaId, specYoussefId),
            Assignment.Create(exLetterSound, omarId, specYoussefId),
            Assignment.Create(exSpelling, omarId, specYoussefId),
            Assignment.Create(exSpelling, adamId, specYoussefId),
            Assignment.Create(exListening, nourId, specSaraId));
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
        var existingQuestions = await db.Questions
            .Where(q => q.ParentId == parentAhmedId || q.ParentId == parentMonaId || q.ParentId == parentKhaledId)
            .ToListAsync(ct);

        if (existingQuestions.Count > 0)
        {
            SyncExistingDemoQuestions(existingQuestions);
            return existingQuestions.FirstOrDefault(q => q.Status == QuestionStatus.Published)?.Id;
        }

        var qPublished1 = CreatePublishedQuestion(
            parentAhmedId, specSaraId, "dyslexia",
            "ابني يخلط بين الحروف المتشابهة في القراءة، كيف أساعده في المنزل؟",
            "ابني ياسين في الصف الثاني الابتدائي ويخلط أحيانًا بين (ب، ت، ث) و(ق، ك) عند القراءة بصوت عالٍ. ما أفضل نشاط منزلي يومي بجانب جلسات التخاطب؟",
            "ننصح بالتركيز على حرف واحد في كل جلسة مدتها 10 دقائق باستخدام البطاقات الملوّنة والرسم بالرمل أو الصلصال، ثم ممارسة تمارين التمييز السمعي الموجودة على المنصة دون ضغط أو استعجال.",
            now.AddDays(-6), now.AddDays(-5));

        var qPublished2 = CreatePublishedQuestion(
            parentMonaId, specYoussefId, "dyslexia",
            "كيف نساعد طفل عُسر القراءة على ربط الحروف لتكوين كلمة كاملة؟",
            "عمر ينطق الحروف منفردة بشكل جيد لكنه يتردد عند دمجها في كلمة من ثلاثة أو أربعة أحرف. ما الخطوات العملية لتدريبه؟",
            "ابدأوا بمقاطع صوتية قصيرة (حرف + مد أو حركة) يوميًا قبل الانتقال للكلمة الكاملة، مع تكرار تمارين «أكمل الكلمة» و«استمع واختر» ومكافأة كل محاولة ناجحة.",
            now.AddDays(-4), now.AddDays(-3));

        var qPublished3 = CreatePublishedQuestion(
            parentKhaledId, specYoussefId, "general",
            "طرق عملية لتنظيم وقت التمرين اليومي وتشجيع الطفل دون ملل",
            "ابنتي جنى تشعر بالملل سريعًا عند المذاكرة الطويلة. كيف نقسم وقتها بطريقة مشجعة؟",
            "جرّبوا قاعدة (10 دقائق تمرين تفاعلي + 3 دقائق راحة وحركة)، وإبعاد المشتتات أثناء القراءة، والاحتفال بالحفاظ على السلسلة اليومية والنقاط في المنصة لتعزيز الدافعية.",
            now.AddDays(-3), now.AddDays(-2));

        var qPending1 = new Question
        {
            ParentId = parentAhmedId,
            Category = "dyslexia",
            Title = "ما أفضل طريقة لتدريب ليلى على التمييز بين السين والصاد؟",
            Body = "ليلى تخلط أحيانًا بين الحروف المتقاربة في الصوت أثناء القراءة. هل نبدأ بتمارين الاستماع أم التهجئة؟",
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
        var existingNotifications = await db.Notifications
            .Where(n => n.UserId == parentAhmedId || n.UserId == parentMonaId || n.UserId == yassinId)
            .ToListAsync(ct);

        if (existingNotifications.Count > 0)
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
                "تم تكليف أطفالك بتمارين قراءة جديدة لرفع نقاطهم في لوحة المتصدرين.",
                targetType: "assignment",
                targetId: yassinId),
            Notification.Create(
                parentMonaId,
                NotificationType.QuestionAnswered,
                "تمت الإجابة على سؤالك",
                "أجاب أ. يوسف النجار على استفسارك في مجتمع عُسر القراءة.",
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

    private static async Task<Doctor> CreateOrSyncDoctorAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string specialty,
        string licenseNo,
        string clinicName,
        string clinicAddress,
        short experienceYears,
        decimal price,
        decimal? avgRating,
        int[] workDays,
        string[] slots,
        string bio,
        string? approvedByAdminId,
        CancellationToken ct)
    {
        var existing = await db.Doctors.FirstOrDefaultAsync(d => d.Email == email, ct);
        if (existing is not null)
        {
            if (string.IsNullOrWhiteSpace(existing.LicenseNo))
            {
                existing.LicenseNo = licenseNo;
            }
            existing.Bio = bio;
            return existing;
        }

        return await GetOrCreateUserAsync(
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
                    LicenseNo = licenseNo,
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
    }

    private static async Task<Specialist> CreateOrSyncSpecialistAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string specialization,
        string licenseNo,
        string workplace,
        short experienceYears,
        decimal? avgRating,
        string bio,
        string? approvedByAdminId,
        CancellationToken ct)
    {
        var existing = await db.Specialists.FirstOrDefaultAsync(s => s.Email == email, ct);
        if (existing is not null)
        {
            if (string.IsNullOrWhiteSpace(existing.LicenseNo))
            {
                existing.LicenseNo = licenseNo;
            }
            existing.Bio = bio;
            return existing;
        }

        return await GetOrCreateUserAsync(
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
                    LicenseNo = licenseNo,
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
    }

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

    private static async Task<Child> CreateOrSyncChildAsync(
        ApplicationDbContext db,
        IIdentityService identity,
        UserManager<ApplicationUser> userManager,
        ChildSeedSpec spec,
        CancellationToken ct)
    {
        var existing = await db.Children.FirstOrDefaultAsync(c => c.UserName == spec.Username, ct);
        if (existing is not null)
        {
            if (string.IsNullOrWhiteSpace(existing.Email))
            {
                existing.Email = spec.Email;
                existing.NormalizedEmail = userManager.NormalizeEmail(spec.Email);
                existing.EmailConfirmed = true;
            }

            if (existing.LearningDifficulty is LearningDifficulty.Dysgraphia
                or LearningDifficulty.Dyscalculia
                or LearningDifficulty.Attention)
            {
                existing.LearningDifficulty = LearningDifficulty.Dyslexia;
            }

            return existing;
        }

        var child = new Child
        {
            UserName = spec.Username,
            Email = spec.Email,
            EmailConfirmed = true,
            FullName = spec.FullName,
            Nickname = spec.Nickname,
            BirthDate = spec.BirthDate,
            Gender = spec.Gender,
            LearningDifficulty = spec.Difficulty,
            ParentId = spec.ParentId,
            DoctorId = spec.DoctorId,
            SpecialistId = spec.SpecialistId,
            IsActive = true,
            Status = UserStatus.Active
        };

        foreach (var date in spec.ActivityDates)
        {
            child.RecordTaskCompletion(date);
        }

        child.PasswordHash = identity.HashPassword(child, ChildPin);
        await identity.CreateUserWithRoleAsync(child, password: null, "Child", ct);

        return child;
    }

    private static void SyncExistingDemoExercises(
        List<Exercise> existingExercises,
        IReadOnlyDictionary<string, ExerciseTemplate> templates)
    {
        foreach (var exercise in existingExercises)
        {
            if (!templates.TryGetValue(exercise.TemplateId, out var template))
            {
                continue;
            }

            if (exercise.Title == LegacyNumbersExerciseTitle)
            {
                exercise.UpdateContent(
                    "اختيار الإملاء الصحيح للكلمات",
                    LearningDifficulty.Dyslexia,
                    "spelling",
                    SkillLevel.Medium,
                    BuildSpellingQuestions(),
                    "اقرأ الخيارات بهدوء ثم اختر الكلمة المكتوبة إملائيًا بشكل صحيح.",
                    "يساعد أطفال عُسر القراءة على التمييز البصري بين الكلمات المتقاربة في النطق.",
                    template);
            }
            else if (exercise.Title == "تتبع الصوت والانتباه البصري" || exercise.LearningDifficulty == LearningDifficulty.Attention)
            {
                exercise.UpdateContent(
                    "الوعي الصوتي وتمييز الحروف",
                    LearningDifficulty.Dyslexia,
                    "reading",
                    exercise.Level ?? SkillLevel.Medium,
                    BuildLetterSoundQuestions(),
                    exercise.AudioText ?? "ركّز في أول حرف أو صوت في كل كلمة واختر الكلمة المطابقة.",
                    "يساعد على تقوية الوعي الصوتي والربط بين الحرف وصوته.",
                    template);
            }
            else if (exercise.LearningDifficulty is LearningDifficulty.Dysgraphia or LearningDifficulty.Dyscalculia)
            {
                exercise.UpdateContent(
                    exercise.Title,
                    LearningDifficulty.Dyslexia,
                    exercise.SkillArea == "math" ? "spelling" : exercise.SkillArea,
                    exercise.Level,
                    exercise.Questions,
                    exercise.AudioText,
                    exercise.PrivateNote,
                    template);
            }
        }
    }

    private static async Task EnsureDemoChildHasPendingAssignmentAsync(
        ApplicationDbContext db,
        List<Exercise> existingExercises,
        string childId,
        string specialistId,
        CancellationToken ct)
    {
        var hasPending = await db.Assignments
            .AnyAsync(a => a.ChildId == childId && a.Status == AssignmentStatus.Assigned, ct);

        if (hasPending)
        {
            return;
        }

        var published = existingExercises.FirstOrDefault(e =>
            e.Status == ExerciseStatus.Published && e.SpecialistId == specialistId);
        if (published is not null)
        {
            db.Assignments.Add(Assignment.Create(published, childId, specialistId));
        }
    }

    private static void SyncExistingDemoQuestions(List<Question> questions)
    {
        foreach (var q in questions)
        {
            if (string.Equals(q.Category, "dysgraphia", StringComparison.OrdinalIgnoreCase)
                || string.Equals(q.Category, "dyscalculia", StringComparison.OrdinalIgnoreCase))
            {
                q.Category = "dyslexia";
            }
            else if (string.Equals(q.Category, "attention", StringComparison.OrdinalIgnoreCase))
            {
                q.Category = "general";
            }
        }
    }

    private static ExerciseQuestion[] BuildSpellingQuestions() =>
    [
        MakeQ("اختر الكتابة الصحيحة للكلمة:", "أ", ("أ", "مَدْرَسَة"), ("ب", "مَدْرَصَة"), ("ج", "مَدْرَثَة")),
        MakeQ("اختر الكتابة الصحيحة للكلمة:", "ب", ("أ", "سَدِيق"), ("ب", "صَدِيق"), ("ج", "ضَدِيق")),
        MakeQ("اختر الكتابة الصحيحة للكلمة:", "أ", ("أ", "قَلْب"), ("ب", "كَلْب"), ("ج", "غَلْب")),
        MakeQ("اختر الكتابة الصحيحة للكلمة:", "ج", ("أ", "سَوْب"), ("ب", "تَوْب"), ("ج", "ثَوْب")),
        MakeQ("اختر الكتابة الصحيحة للكلمة:", "ب", ("أ", "تَبِيب"), ("ب", "طَبِيب"), ("ج", "دَبِيب"))
    ];

    private static ExerciseQuestion[] BuildLetterSoundQuestions() =>
    [
        MakeQ("أي كلمة تبدأ بحرف «الباء»؟", "أ", ("أ", "بَيْت"), ("ب", "تُفَّاح"), ("ج", "نَجْم")),
        MakeQ("أي كلمة تبدأ بحرف «الميم»؟", "ج", ("أ", "قَمَر"), ("ب", "شَجَرَة"), ("ج", "مِفْتَاح")),
        MakeQ("أي كلمة تحتوي على حرف «العين»؟", "ب", ("أ", "وَرْدَة"), ("ب", "عِنَب"), ("ج", "سَمَك")),
        MakeQ("أي كلمة تنتهي بحرف «الراء»؟", "أ", ("أ", "بَحْر"), ("ب", "سَحَاب"), ("ج", "كِتَاب")),
        MakeQ("أي كلمة تبدأ بحرف «الألف»؟", "ج", ("أ", "بَحْر"), ("ب", "دَفْتَر"), ("ج", "أَسَد"))
    ];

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
