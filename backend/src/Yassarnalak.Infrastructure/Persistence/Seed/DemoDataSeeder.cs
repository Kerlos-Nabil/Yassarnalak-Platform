using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
    private const string DemoPassword = "Yassarnalak@2026";
    private const string ChildPin = "1234";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var identity = scope.ServiceProvider.GetRequiredService<IIdentityService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(DemoDataSeeder));

        // Ensure first-run idempotency: skip if demo dataset was completely seeded.
        var parentExisting = await identity.FindByEmailAsync(SentinelParentEmail, ct);
        if (parentExisting is not null
            && await db.Exercises.AnyAsync(e => e.Title == "التمييز السمعي للحروف المتشابهة", ct))
        {
            return;
        }

        logger.LogInformation("Seeding realistic Arabic demo data for first run...");

        var adminId = await EnsureDemoAdminAsync(identity, ct);

        // 1. Approved & Pending Doctors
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
            ct: ct);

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
            ct: ct);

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
            ct: ct);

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
            approvedByAdminId: null, // stays Pending for Admin review
            ct: ct);

        // 2. Approved & Pending Specialists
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
            ct: ct);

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
            ct: ct);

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
            approvedByAdminId: null, // Pending for Admin review
            ct: ct);

        // 3. Parents
        var parentAhmed = await CreateParentAsync(
            identity,
            email: SentinelParentEmail,
            fullName: "أحمد منصور",
            phone: "01201122334",
            governorate: "القاهرة",
            area: "مدينة نصر",
            address: "10 شارع مكرم عبيد، مدينة نصر",
            relationType: "أب",
            ct: ct);

        var parentMona = await CreateParentAsync(
            identity,
            email: "mona.abdelaziz@yassarnalak.eg",
            fullName: "منى عبد العزيز",
            phone: "01212233445",
            governorate: "الجيزة",
            area: "الدقي",
            address: "18 شارع التحرير، الدقي",
            relationType: "أم",
            ct: ct);

        var parentKhaled = await CreateParentAsync(
            identity,
            email: "khaled.ibrahim@yassarnalak.eg",
            fullName: "خالد إبراهيم",
            phone: "01223344556",
            governorate: "الإسكندرية",
            area: "سموحة",
            address: "22 شارع فيكتور عمانويل، سموحة",
            relationType: "أب",
            ct: ct);

        // 4. Children with realistic Egypt-time points & streaks for Leaderboard Top 3 + Top 20
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(2));

        var yassin = await CreateChildAsync(
            identity,
            parentId: parentAhmed.Id,
            doctorId: drKarim.Id,
            specialistId: specSara.Id,
            username: "yassin_ahmed",
            fullName: "ياسين أحمد",
            nickname: "ياسين البطل",
            birthDate: new DateOnly(2018, 4, 15),
            gender: "male",
            difficulty: LearningDifficulty.Dyslexia,
            activityDates: [today.AddDays(-3), today.AddDays(-2), today.AddDays(-1), today, today, today, today, today], // 24 pts, 4-day streak
            ct: ct);

        var jana = await CreateChildAsync(
            identity,
            parentId: parentKhaled.Id,
            doctorId: drHossam.Id,
            specialistId: specYoussef.Id,
            username: "jana_khaled",
            fullName: "جنى خالد",
            nickname: "نجمة القراءة",
            birthDate: new DateOnly(2017, 9, 22),
            gender: "female",
            difficulty: LearningDifficulty.Attention,
            activityDates: [today.AddDays(-2), today.AddDays(-1), today, today, today, today], // 18 pts, 3-day streak
            ct: ct);

        var omar = await CreateChildAsync(
            identity,
            parentId: parentMona.Id,
            doctorId: drNadia.Id,
            specialistId: specSara.Id,
            username: "omar_mona",
            fullName: "عمر منى",
            nickname: "عمر المبدع",
            birthDate: new DateOnly(2018, 11, 3),
            gender: "male",
            difficulty: LearningDifficulty.Dysgraphia,
            activityDates: [today.AddDays(-1), today, today, today, today], // 15 pts, 2-day streak
            ct: ct);

        var layla = await CreateChildAsync(
            identity,
            parentId: parentAhmed.Id,
            doctorId: drNadia.Id,
            specialistId: specSara.Id,
            username: "layla_ahmed",
            fullName: "ليلى أحمد",
            nickname: "ليلى الذكية",
            birthDate: new DateOnly(2019, 2, 18),
            gender: "female",
            difficulty: LearningDifficulty.Dyscalculia,
            activityDates: [today.AddDays(-1), today, today], // 9 pts, 2-day streak
            ct: ct);

        var adam = await CreateChildAsync(
            identity,
            parentId: parentKhaled.Id,
            doctorId: drHossam.Id,
            specialistId: specYoussef.Id,
            username: "adam_khaled",
            fullName: "آدم خالد",
            nickname: "آدم الشجاع",
            birthDate: new DateOnly(2019, 7, 10),
            gender: "male",
            difficulty: LearningDifficulty.Dyslexia,
            activityDates: [today, today], // 6 pts, 1-day streak
            ct: ct);

        var nour = await CreateChildAsync(
            identity,
            parentId: parentMona.Id,
            doctorId: null,
            specialistId: specYoussef.Id,
            username: "nour_mona",
            fullName: "نور منى",
            nickname: "نور القمر",
            birthDate: new DateOnly(2020, 1, 25),
            gender: "female",
            difficulty: LearningDifficulty.Unknown,
            activityDates: [today], // 3 pts, 1-day streak
            ct: ct);

        // 5. Bookings (Examined, Confirmed, Cancelled)
        var now = DateTimeOffset.UtcNow;
        if (!await db.Bookings.AnyAsync(b => b.ParentId == parentAhmed.Id, ct))
        {
            var bookingExamined = new Booking
            {
                ParentId = parentAhmed.Id,
                ChildId = yassin.Id,
                DoctorId = drKarim.Id,
                Date = today.AddDays(-2),
                Slot = "5:00 م",
                Status = BookingStatus.Confirmed,
                Notes = "متابعة تقييم القراءة والوعي الصوتي لياسين.",
                CreatedAt = now.AddDays(-5)
            };
            bookingExamined.MarkExamined(now.AddDays(-2));

            var bookingUpcoming1 = new Booking
            {
                ParentId = parentAhmed.Id,
                ChildId = layla.Id,
                DoctorId = drNadia.Id,
                Date = today.AddDays(2),
                Slot = "6:00 م",
                Status = BookingStatus.Confirmed,
                Notes = "كشف مبدئي لصعوبات الحساب والتركيز.",
                CreatedAt = now.AddDays(-1)
            };

            var bookingUpcoming2 = new Booking
            {
                ParentId = parentMona.Id,
                ChildId = omar.Id,
                DoctorId = drNadia.Id,
                Date = today.AddDays(3),
                Slot = "5:00 م",
                Status = BookingStatus.Confirmed,
                Notes = "استشارة خط اليد وعُسر الكتابة.",
                CreatedAt = now
            };

            var bookingCancelled = new Booking
            {
                ParentId = parentKhaled.Id,
                ChildId = jana.Id,
                DoctorId = drHossam.Id,
                Date = today.AddDays(1),
                Slot = "7:00 م",
                Status = BookingStatus.Confirmed,
                Notes = "موعد مؤجل بسبب ظروف السفر.",
                CreatedAt = now.AddDays(-2)
            };
            bookingCancelled.Cancel(now.AddDays(-1));

            db.Bookings.AddRange(bookingExamined, bookingUpcoming1, bookingUpcoming2, bookingCancelled);
        }

        // 6. Arabic Exercises across seeded templates
        var templates = await db.ExerciseTemplates.AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        if (!await db.Exercises.AnyAsync(e => e.SpecialistId == specSara.Id, ct)
            && templates.ContainsKey("listen-choose")
            && templates.ContainsKey("complete-word")
            && templates.ContainsKey("spelling")
            && templates.ContainsKey("letter-sound"))
        {
            var exListening = CreatePublishedExercise(
                specialistId: specSara.Id,
                templateId: "listen-choose",
                title: "التمييز السمعي للحروف المتشابهة",
                difficulty: LearningDifficulty.Dyslexia,
                skillArea: "reading",
                level: SkillLevel.Easy,
                audioText: "استمع جيدًا ثم اختر الكلمة الصحيحة بالتشكيل.",
                privateNote: "تمرين تأسيسي للتمييز بين القاف والكاف والسين والصاد.",
                questions:
                [
                    MakeQ("اختر الكلمة التي سمعتها: «قَلَم»", "أ", ("أ", "قَلَم"), ("ب", "كَلَم"), ("ج", "عَلَم")),
                    MakeQ("اختر الكلمة التي سمعتها: «سَمَاء»", "ب", ("أ", "صَمَاء"), ("ب", "سَمَاء"), ("ج", "ثَمَاء")),
                    MakeQ("اختر الكلمة التي سمعتها: «ضَوْء»", "أ", ("أ", "ضَوْء"), ("ب", "دَوْء"), ("ج", "طَوْء")),
                    MakeQ("اختر الكلمة التي سمعتها: «ثَعْلَب»", "ج", ("أ", "سَعْلَب"), ("ب", "تَعْلَب"), ("ج", "ثَعْلَب")),
                    MakeQ("اختر الكلمة التي سمعتها: «ذِئْب»", "ب", ("أ", "زِئْب"), ("ب", "ذِئْب"), ("ج", "دِئْب"))
                ]);

            var exCompleteWord = CreatePublishedExercise(
                specialistId: specSara.Id,
                templateId: "complete-word",
                title: "إكمال الكلمة بالحرف الناقص",
                difficulty: LearningDifficulty.Dysgraphia,
                skillArea: "spelling",
                level: SkillLevel.Easy,
                audioText: "أكمل الكلمة التالية باختيار الحرف الصحيح.",
                privateNote: "مناسب لتعزيز التهجئة والربط البصري.",
                questions:
                [
                    MakeQ("مَدْرَ...ة", "أ", ("أ", "س"), ("ب", "ص"), ("ج", "ث")),
                    MakeQ("كِتَا...", "ب", ("أ", "ت"), ("ب", "ب"), ("ج", "ث")),
                    MakeQ("شَمْ...", "ج", ("أ", "ص"), ("ب", "ث"), ("ج", "س")),
                    MakeQ("...َمَر", "أ", ("أ", "ق"), ("ب", "ك"), ("ج", "غ")),
                    MakeQ("عُصْ...ور", "ب", ("أ", "ق"), ("ب", "ف"), ("ج", "و"))
                ]);

            var exNumbers = CreatePublishedExercise(
                specialistId: specYoussef.Id,
                templateId: "spelling",
                title: "رحلة الأرقام والعد السريع",
                difficulty: LearningDifficulty.Dyscalculia,
                skillArea: "math",
                level: SkillLevel.Medium,
                audioText: "احسب الناتج الصحيح بهدوء ثم اختر الرقم المناسب.",
                privateNote: "يدرّب الطفل على الجمع البسيط ومقارنة الأعداد.",
                questions:
                [
                    MakeQ("ما ناتج ٣ + ٤ ؟", "ب", ("أ", "٦"), ("ب", "٧"), ("ج", "٨")),
                    MakeQ("ما ناتج ٩ - ٣ ؟", "أ", ("أ", "٦"), ("ب", "٥"), ("ج", "٧")),
                    MakeQ("أي عدد أكبر من ٨ ؟", "ج", ("أ", "٥"), ("ب", "٧"), ("ج", "١٠")),
                    MakeQ("ما ناتج ٥ + ٥ ؟", "ب", ("أ", "٩"), ("ب", "١٠"), ("ج", "١١")),
                    MakeQ("العدد التالي بعد ١٣ هو:", "أ", ("أ", "١٤"), ("ب", "١٢"), ("ج", "١٥"))
                ]);

            var exAttention = CreatePublishedExercise(
                specialistId: specYoussef.Id,
                templateId: "letter-sound",
                title: "تتبع الصوت والانتباه البصري",
                difficulty: LearningDifficulty.Attention,
                skillArea: "reading",
                level: SkillLevel.Medium,
                audioText: "ركّز في أول حرف في كل كلمة واختر الكلمة المطابقة.",
                privateNote: "يساعد على زيادة مدة التركيز البصري والسمعي.",
                questions:
                [
                    MakeQ("أي كلمة تبدأ بحرف «الباء»؟", "أ", ("أ", "بَيْت"), ("ب", "تُفَّاح"), ("ج", "نَجْم")),
                    MakeQ("أي كلمة تبدأ بحرف «الميم»؟", "ج", ("أ", "قَمَر"), ("ب", "شَجَرَة"), ("ج", "مِفْتَاح")),
                    MakeQ("أي كلمة تحتوي على حرف «العين»؟", "ب", ("أ", "وَرْدَة"), ("ب", "عِنَب"), ("ج", "سَمَك")),
                    MakeQ("أي كلمة تنتهي بحرف «الراء»؟", "أ", ("أ", "بَحْر"), ("ب", "سَحَاب"), ("ج", "كِتَاب")),
                    MakeQ("أي كلمة تبدأ بحرف «الألف»؟", "ج", ("أ", "بَحْر"), ("ب", "دَفْتَر"), ("ج", "أَسَد"))
                ]);

            var exDraft = Exercise.CreateDraft(
                specialistId: specSara.Id,
                templateId: "complete-word",
                title: "مسودة: تكوين الجمل البسيطة",
                learningDifficulty: LearningDifficulty.Dyslexia,
                skillArea: "reading",
                level: SkillLevel.Hard,
                questions: [MakeQ("الولد ... إلى المدرسة", "أ", ("أ", "يذهب"), ("ب", "يكتب"))],
                audioText: "اقرأ الجملة واختر الفعل المناسب.",
                privateNote: "مسودة قيد الإعداد لإضافة 4 أسئلة أخرى.");

            db.Exercises.AddRange(exListening, exCompleteWord, exNumbers, exAttention, exDraft);

            // 7. Assignments (completed history + pending assignments ready to play/submit)
            var aDone1 = Assignment.Create(exListening, yassin.Id, specSara.Id);
            aDone1.MarkCompleted();

            var aDone2 = Assignment.Create(exCompleteWord, omar.Id, specSara.Id);
            aDone2.MarkCompleted();

            var aDone3 = Assignment.Create(exAttention, jana.Id, specYoussef.Id);
            aDone3.MarkCompleted();

            var aPending1 = Assignment.Create(exCompleteWord, yassin.Id, specSara.Id);
            var aPending2 = Assignment.Create(exListening, layla.Id, specSara.Id);
            var aPending3 = Assignment.Create(exNumbers, layla.Id, specYoussef.Id);
            var aPending4 = Assignment.Create(exAttention, omar.Id, specYoussef.Id);
            var aPending5 = Assignment.Create(exNumbers, adam.Id, specYoussef.Id);

            db.Assignments.AddRange(
                aDone1, aDone2, aDone3,
                aPending1, aPending2, aPending3, aPending4, aPending5);
        }

        // 8. Community Questions, Answers, and Likes
        if (!await db.Questions.AnyAsync(q => q.ParentId == parentAhmed.Id, ct))
        {
            var qPublished1 = CreatePublishedQuestion(
                parentId: parentAhmed.Id,
                specialistId: specSara.Id,
                category: "dyslexia",
                title: "ابني يخلط بين الحروف المتشابهة في القراءة، كيف أساعده في المنزل؟",
                body: "ابني ياسين في الصف الثاني الابتدائي ويخلط أحيانًا بين (ب، ت، ث) و(ق، ك) عند القراءة بصوت عالٍ. ما أفضل نشاط منزلي يومي بجانب جلسات التخاطب؟",
                answerBody: "ننصح بالتركيز على حرف واحد في كل جلسة مدتها 10 دقائق باستخدام البطاقات الملوّنة والرسم بالرمل أو الصلصال، ثم ممارسة تمارين التمييز السمعي الموجودة على المنصة دون ضغط أو استعجال.",
                createdAt: now.AddDays(-6),
                answeredAt: now.AddDays(-5));

            var qPublished2 = CreatePublishedQuestion(
                parentId: parentMona.Id,
                specialistId: specYoussef.Id,
                category: "dysgraphia",
                title: "كيف نحسّن مسكة القلم وتنظيم السطر لطفل يعاني من عُسر الكتابة؟",
                body: "عمر يضغط بقوة على القلم وتتعب يده سريعًا بعد سطرين فقط، كما تخرج الكلمات عن السطر. هل توجد تمارين لعضلات اليد الدقيقة؟",
                answerBody: "أنشطة تقوية الأصابع مثل اللعب بالمشابك والصلصال وتتبّع النقاط قبل الكتابة مفيدة جدًا، كما يُفضل استخدام أقلام مثلثة مريحة ودفاتر بمسافات واضحة بين السطور مع فترات راحة قصيرة.",
                createdAt: now.AddDays(-4),
                answeredAt: now.AddDays(-3));

            var qPublished3 = CreatePublishedQuestion(
                parentId: parentKhaled.Id,
                specialistId: specYoussef.Id,
                category: "attention",
                title: "طرق عملية لتنظيم وقت المذاكرة لطفل سريع التشتت",
                body: "ابنتي جنى تفقد تركيزها بعد 7 دقائق تقريبًا من بدء المذاكرة. كيف نقسم وقتها بطريقة مشجعة؟",
                answerBody: "جرّبوا قاعدة (10 دقائق تركيز + 3 دقائق حركة أو مكافأة بصرية)، وإبعاد المشتتات عن مكتب المذاكرة، والاحتفال بالحفاظ على السلسلة اليومية في المنصة لتعزيز الدافعية.",
                createdAt: now.AddDays(-3),
                answeredAt: now.AddDays(-2));

            var qPending1 = new Question
            {
                ParentId = parentAhmed.Id,
                Category = "dyscalculia",
                Title = "كيف أساعد ليلى في فهم الجمع والطرح بالأشياء المحسوسة؟",
                Body = "ليلى تحفظ الأرقام شفهيًا لكنها تتلخبط عند جمع رقمين معًا. ما الأدوات البسيطة المناسبة في البيت؟",
                Status = QuestionStatus.Pending,
                CreatedAt = now.AddHours(-12)
            };

            var qPending2 = new Question
            {
                ParentId = parentMona.Id,
                Category = "general",
                Title = "ما المدة المثالية لتمارين المنصة يوميًا للأطفال؟",
                Body = "هل يفضّل أن ينهي الطفل تمرينًا واحدًا يوميًا أم أكثر للحفاظ على حماسه دون إرهاق؟",
                Status = QuestionStatus.Pending,
                CreatedAt = now.AddHours(-4)
            };

            db.Questions.AddRange(qPublished1, qPublished2, qPublished3, qPending1, qPending2);

            db.QuestionLikes.AddRange(
                new QuestionLike { QuestionId = qPublished1.Id, ParentId = parentMona.Id, CreatedAt = now.AddDays(-4) },
                new QuestionLike { QuestionId = qPublished1.Id, ParentId = parentKhaled.Id, CreatedAt = now.AddDays(-3) },
                new QuestionLike { QuestionId = qPublished2.Id, ParentId = parentAhmed.Id, CreatedAt = now.AddDays(-2) },
                new QuestionLike { QuestionId = qPublished3.Id, ParentId = parentAhmed.Id, CreatedAt = now.AddDays(-1) });

            // 9. Notifications
            if (!await db.Notifications.AnyAsync(n => n.UserId == parentAhmed.Id, ct))
            {
                db.Notifications.AddRange(
                    Notification.Create(
                        parentAhmed.Id,
                        NotificationType.QuestionAnswered,
                        "تمت الإجابة على سؤالك",
                        "أجابت أ. سارة الخطيب على استفسارك في مجتمع عُسر القراءة.",
                        targetType: "question",
                        targetId: qPublished1.Id),
                    Notification.Create(
                        parentAhmed.Id,
                        NotificationType.ExerciseAssigned,
                        "تمرين جديد لياسين وليلى",
                        "تم تكليف أطفالك بتمارين تفاعلية جديدة لرفع نقاطهم في لوحة المتصدرين.",
                        targetType: "assignment",
                        targetId: yassin.Id),
                    Notification.Create(
                        parentMona.Id,
                        NotificationType.QuestionAnswered,
                        "تمت الإجابة على سؤالك",
                        "أجاب أ. يوسف النجار على استفسارك حول عُسر الكتابة.",
                        targetType: "question",
                        targetId: qPublished2.Id),
                    Notification.Create(
                        yassin.Id,
                        NotificationType.ExerciseAssigned,
                        "مهمة جديدة بانتظارك يا بطل!",
                        "أكمل تمرين «إكمال الكلمة بالحرف الناقص» واحصل على +3 نقاط جديدة.",
                        targetType: "assignment",
                        targetId: yassin.Id));
            }
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Realistic Arabic demo data seeded successfully.");
    }

    private static async Task<string> EnsureDemoAdminAsync(IIdentityService identity, CancellationToken ct)
    {
        const string adminEmail = "admin@yassarnalak.eg";
        var existing = await identity.FindByEmailAsync(adminEmail, ct);
        if (existing is not null)
        {
            return existing.Id;
        }

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "أحمد عبد الرحمن (مدير النظام)",
            PhoneNumber = "01000000001",
            Governorate = "القاهرة",
            Area = "مدينة نصر",
            EmailConfirmed = true,
            IsActive = true,
            Status = UserStatus.Active
        };

        await identity.CreateUserWithRoleAsync(admin, DemoPassword, "Admin", ct);
        return admin.Id;
    }

    private static async Task<Doctor> CreateDoctorAsync(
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
        CancellationToken ct)
    {
        if (await identity.FindByEmailAsync(email, ct) is Doctor existing)
        {
            return existing;
        }

        var doctor = new Doctor
        {
            UserName = email,
            Email = email,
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
            Bio = bio,
            EmailConfirmed = true,
            IsActive = true,
            Status = UserStatus.Active
        };

        if (!string.IsNullOrWhiteSpace(approvedByAdminId))
        {
            doctor.Approve(approvedByAdminId);
        }

        await identity.CreateUserWithRoleAsync(doctor, DemoPassword, "Doctor", ct);
        return doctor;
    }

    private static async Task<Specialist> CreateSpecialistAsync(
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
        CancellationToken ct)
    {
        if (await identity.FindByEmailAsync(email, ct) is Specialist existing)
        {
            return existing;
        }

        var specialist = new Specialist
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            PhoneNumber = phone,
            Governorate = governorate,
            Area = area,
            Specialization = specialization,
            Workplace = workplace,
            ExperienceYears = experienceYears,
            AvgRating = avgRating,
            Bio = bio,
            EmailConfirmed = true,
            IsActive = true,
            Status = UserStatus.Active
        };

        if (!string.IsNullOrWhiteSpace(approvedByAdminId))
        {
            specialist.Approve(approvedByAdminId);
        }

        await identity.CreateUserWithRoleAsync(specialist, DemoPassword, "Specialist", ct);
        return specialist;
    }

    private static async Task<Parent> CreateParentAsync(
        IIdentityService identity,
        string email,
        string fullName,
        string phone,
        string governorate,
        string area,
        string address,
        string relationType,
        CancellationToken ct)
    {
        if (await identity.FindByEmailAsync(email, ct) is Parent existing)
        {
            return existing;
        }

        var parent = new Parent
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            PhoneNumber = phone,
            Governorate = governorate,
            Area = area,
            Address = address,
            RelationType = relationType,
            EmailConfirmed = true,
            IsActive = true,
            Status = UserStatus.Active
        };

        await identity.CreateUserWithRoleAsync(parent, DemoPassword, "Parent", ct);
        return parent;
    }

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
            specialistId: specialistId,
            templateId: templateId,
            title: title,
            learningDifficulty: difficulty,
            skillArea: skillArea,
            level: level,
            questions: questions,
            audioText: audioText,
            privateNote: privateNote);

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
}
