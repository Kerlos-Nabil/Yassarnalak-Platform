
import { Link } from 'react-router-dom';
import {
  ArrowRightIcon,
  BookOpenIcon,
  BrainIcon,
  LightbulbIcon,
  HeartHandshakeIcon,
  GraduationCapIcon,
  SearchIcon,
  MessageCircleHeartIcon,
} from 'lucide-react';

const sections = [
  {
    id: 'definition',
    icon: BrainIcon,
    title: 'ما هو عسر القراءة؟',
    content: [
      'عسر القراءة (Dyslexia) هو أحد اضطرابات التعلم المحددة، ويؤثر بشكل أساسي على المهارات المرتبطة بالقراءة، مثل التعرف على الكلمات وفك رموز الحروف والتهجئة.',
      'قد يواجه الشخص المصاب بعسر القراءة صعوبة في الربط بين الحروف وأصواتها، أو قراءة الكلمات بسرعة ودقة، حتى مع حصوله على تعليم مناسب.',
      'يختلف تأثير عسر القراءة من شخص لآخر، وقد تظهر الصعوبات بدرجات متفاوتة.',
    ],
  },
  {
    id: 'intelligence',
    icon: LightbulbIcon,
    title: 'هل عسر القراءة يعني ضعف الذكاء؟',
    content: [
      'لا، عسر القراءة لا يعني انخفاض الذكاء أو ضعف القدرات العقلية.',
      'يمكن للأشخاص الذين لديهم عسر قراءة أن يمتلكوا قدرات مميزة في مجالات مختلفة، مثل التفكير الإبداعي وحل المشكلات والتفكير البصري.',
      'الصعوبة الأساسية تكون في معالجة اللغة المكتوبة، وليست في القدرة على التعلم أو التفكير بشكل عام.',
    ],
  },
  {
    id: 'signs',
    icon: SearchIcon,
    title: 'ما العلامات التي قد تشير إلى عسر القراءة؟',
    content: [
      'تختلف العلامات حسب العمر والمرحلة التعليمية، ومن المهم الانتباه إلى استمرار الصعوبات وتأثيرها على التعلم.',
    ],
    bullets: [
      'صعوبة تعلم الحروف وأصواتها.',
      'صعوبة تهجئة الكلمات أو تذكر طريقة كتابتها.',
      'الخلط بين بعض الحروف أو الأصوات المتشابهة.',
      'القراءة ببطء أو ارتكاب أخطاء متكررة أثناء القراءة.',
      'صعوبة تقسيم الكلمات إلى مقاطع صوتية.',
      'تجنب القراءة بصوت مرتفع بسبب الشعور بالتوتر.',
      'صعوبة تذكر الكلمات أو تسميتها بسرعة.',
    ],
  },
  {
    id: 'causes',
    icon: BrainIcon,
    title: 'ما أسباب عسر القراءة؟',
    content: [
      'لا يوجد سبب واحد مؤكد لجميع الحالات، لكن الأبحاث تشير إلى وجود عوامل وراثية وعصبية مرتبطة بطريقة معالجة الدماغ للغة.',
      'قد يكون عسر القراءة أكثر شيوعًا داخل بعض العائلات، كما ترتبط الحالة باختلافات في العمليات الدماغية المسؤولة عن معالجة الأصوات والكلمات.',
      'عسر القراءة ليس ناتجًا عن الكسل أو قلة المجهود أو ضعف التعليم، ولا يعني أن الطفل غير قادر على التعلم.',
    ],
  },
  {
    id: 'diagnosis',
    icon: SearchIcon,
    title: 'كيف يتم اكتشاف عسر القراءة؟',
    content: [
      'يتم تقييم صعوبات القراءة من خلال متخصصين مؤهلين، وقد يشمل التقييم مراجعة التاريخ التعليمي والنمو اللغوي ومهارات القراءة والكتابة.',
      'قد يتضمن التقييم اختبارات للوعي الصوتي، والتعرف على الكلمات، والتهجئة، والطلاقة في القراءة.',
      'التقييم المبكر يساعد على فهم احتياجات الطفل وتقديم الدعم المناسب في الوقت المناسب.',
    ],
  },
  {
    id: 'home',
    icon: HeartHandshakeIcon,
    title: 'كيف يمكن دعم الطفل في المنزل؟',
    content: [
      'الدعم الأسري والتشجيع المستمر لهما دور مهم في مساعدة الطفل على التعامل مع صعوبات القراءة.',
    ],
    bullets: [
      'اقرئي مع الطفل بصوت واضح وهادئ.',
      'استخدمي الكتب المصورة والأنشطة التعليمية الممتعة.',
      'قسّمي الكلمات والمهام إلى خطوات صغيرة.',
      'شجعي الطفل على المحاولة دون توبيخ عند الخطأ.',
      'استخدمي الألعاب التي تساعد على تمييز الأصوات والحروف.',
      'احتفلي بالتقدم مهما كان بسيطًا.',
    ],
  },
  {
    id: 'school',
    icon: GraduationCapIcon,
    title: 'كيف يمكن مساعدة الطفل في المدرسة؟',
    content: [
      'يحتاج بعض الطلاب إلى طرق تدريس تتناسب مع احتياجاتهم التعليمية، وقد تساعد الاستراتيجيات التالية:',
    ],
    bullets: [
      'تقديم تعليم منظم ومتدرج للقراءة.',
      'استخدام الوسائل البصرية والسمعية معًا.',
      'منح وقت إضافي عند الحاجة في بعض الأنشطة.',
      'تقسيم التعليمات الطويلة إلى خطوات واضحة.',
      'التواصل المستمر بين الأسرة والمعلمين والمتخصصين.',
    ],
  },
  {
    id: 'specialist',
    icon: MessageCircleHeartIcon,
    title: 'متى يجب طلب المساعدة من متخصص؟',
    content: [
      'إذا استمرت صعوبات القراءة والتهجئة رغم الحصول على تعليم وممارسة مناسبين، أو بدأت تؤثر على ثقة الطفل بنفسه وتقدمه الدراسي، فمن الأفضل طلب تقييم متخصص.',
      'يمكن أن يساعد أخصائي صعوبات التعلم أو أخصائي التخاطب المؤهل في تقييم المهارات اللغوية والتعليمية وتحديد نوع الدعم المناسب.',
      'كلما تم التعرف على الصعوبات مبكرًا، زادت فرصة تقديم تدخل تعليمي مناسب.',
    ],
  },
];

export function DyslexiaDetails() {
  return (
    <main dir="rtl" className="min-h-screen bg-surface py-16">
      <div className="mx-auto max-w-[1000px] px-6">

        <Link
          to="/"
          className="mb-8 inline-flex items-center gap-2 text-sm font-semibold text-primary transition-opacity hover:opacity-75"
        >
          <ArrowRightIcon className="h-4 w-4" />
          العودة إلى الصفحة الرئيسية
        </Link>

        <header className="rounded-card border border-line bg-white p-8 md:p-12">
          <div className="mb-5 flex h-16 w-16 items-center justify-center rounded-2xl bg-primary-light text-primary">
            <BookOpenIcon className="h-8 w-8" />
          </div>

          <span className="text-sm font-bold text-primary">
            دليل تعليمي وتوعوي
          </span>

          <h1 className="mt-3 text-3xl font-bold leading-relaxed text-ink md:text-4xl">
            دليلك الشامل لفهم عسر القراءة
          </h1>

          <p className="mt-5 text-base leading-9 text-ink-soft">
            عسر القراءة ليس عائقًا أمام النجاح أو التعلم. من خلال الفهم
            الصحيح والتشخيص المناسب والدعم المستمر، يمكن للأشخاص الذين
            يواجهون صعوبات القراءة تطوير مهاراتهم وتحقيق أهدافهم.
            في هذا الدليل سنتعرف على عسر القراءة وعلاماته وأسبابه
            وطرق التعامل معه.
          </p>
        </header>

        <nav className="mt-8 rounded-card border border-line bg-white p-6">
          <h2 className="mb-4 text-lg font-bold text-ink">
            محتويات الدليل
          </h2>

          <div className="grid gap-3 sm:grid-cols-2">
            {sections.map((section, index) => (
              <a
                key={section.id}
                href={`#${section.id}`}
                className="flex items-center gap-3 rounded-lg p-3 text-sm text-ink-soft transition-colors hover:bg-primary-light hover:text-primary"
              >
                <span className="font-bold text-primary">
                  {index + 1}.
                </span>
                {section.title}
              </a>
            ))}
          </div>
        </nav>

        <div className="mt-10 space-y-6">
          {sections.map((section, index) => {
            const Icon = section.icon;

            return (
              <section
                key={section.id}
                id={section.id}
                className="scroll-mt-24 rounded-card border border-line bg-white p-7 md:p-9"
              >
                <div className="mb-5 flex items-center gap-4">
                  <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-xl bg-primary-light text-primary">
                    <Icon className="h-6 w-6" />
                  </div>

                  <div>
                    <span className="text-xs font-bold text-primary">
                      الجزء {index + 1}
                    </span>
                    <h2 className="mt-1 text-xl font-bold text-ink md:text-2xl">
                      {section.title}
                    </h2>
                  </div>
                </div>

                <div className="space-y-4 text-sm leading-9 text-ink-soft md:text-base">
                  {section.content.map((paragraph, i) => (
                    <p key={i}>{paragraph}</p>
                  ))}

                  {section.bullets && (
                    <ul className="mt-4 space-y-3">
                      {section.bullets.map((bullet, i) => (
                        <li key={i} className="flex items-start gap-3">
                          <span className="mt-3 h-2 w-2 shrink-0 rounded-full bg-primary" />
                          <span>{bullet}</span>
                        </li>
                      ))}
                    </ul>
                  )}
                </div>
              </section>
            );
          })}
        </div>

        <section className="mt-8 rounded-card border border-primary/15 bg-primary-light p-7 md:p-9">
          <h2 className="text-xl font-bold text-ink">
            رسالة مهمة لكل أسرة
          </h2>

          <p className="mt-4 text-sm leading-9 text-ink-soft md:text-base">
            الطفل الذي يواجه صعوبة في القراءة يحتاج إلى الفهم والتشجيع،
            وليس المقارنة أو اللوم. لكل طفل طريقة مختلفة في التعلم،
            والدعم المناسب يمكن أن يساعده على اكتشاف قدراته وتنميتها.
          </p>

          <Link
            to="/doctors"
            className="mt-6 inline-flex items-center gap-2 rounded-lg bg-primary px-6 py-3 text-sm font-semibold text-white transition-opacity hover:opacity-90"
          >
            استكشف المتخصصين
            <ArrowRightIcon className="h-4 w-4" />
          </Link>
        </section>

        <p className="mt-8 text-center text-xs leading-7 text-ink-soft">
          هذا المحتوى للتوعية والتثقيف فقط، ولا يُعد تشخيصًا طبيًا
          أو بديلًا عن التقييم لدى متخصص مؤهل.
        </p>

        <div className="mt-8 text-center">
          <Link
            to="/"
            className="inline-flex items-center gap-2 text-sm font-semibold text-primary hover:opacity-75"
          >
            <ArrowRightIcon className="h-4 w-4" />
            العودة للرئيسية
          </Link>
        </div>
      </div>
    </main>
  );
}
