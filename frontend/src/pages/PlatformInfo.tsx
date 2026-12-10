import { Link } from 'react-router-dom';
import {
  ArrowRightIcon,
  ClockIcon,
  HeartHandshakeIcon,
  LockIcon,
  MailIcon,
  MapPinIcon,
  ShieldCheckIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Disclaimer } from '../components/landing/Disclaimer';
import { Footer } from '../components/landing/Footer';
import { Button } from '../components/ui/Button';

export type InfoSection = 'about' | 'privacy' | 'contact';

interface PlatformInfoProps {
  section: InfoSection;
}

const tabs: { key: InfoSection; to: string; label: string }[] = [
  { key: 'about', to: '/about', label: 'من نحن' },
  { key: 'privacy', to: '/privacy', label: 'سياسة الخصوصية' },
  { key: 'contact', to: '/contact', label: 'تواصل معنا' },
];

export function PlatformInfo({ section }: PlatformInfoProps) {
  return (
    <div className="min-h-screen w-full bg-cream" dir="rtl">
      <AccountHeader />

      <main className="mx-auto max-w-[960px] space-y-8 px-6 py-12">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <Link
            to="/"
            className="inline-flex min-h-[44px] items-center gap-2 text-sm font-bold text-primary transition-colors hover:text-primary/80"
          >
            <ArrowRightIcon className="h-4 w-4" aria-hidden="true" />
            <span>العودة إلى الرئيسية</span>
          </Link>

          <nav aria-label="أقسام المعلومات" className="flex flex-wrap gap-2">
            {tabs.map((tab) => (
              <Link
                key={tab.key}
                to={tab.to}
                className={`inline-flex min-h-[40px] items-center rounded-full px-4 text-sm font-bold transition-colors ${
                  section === tab.key
                    ? 'bg-primary text-white'
                    : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
                }`}
              >
                {tab.label}
              </Link>
            ))}
          </nav>
        </div>

        {section === 'about' && (
          <section className="space-y-6 rounded-card border border-line bg-surface p-8 shadow-soft">
            <div className="flex items-center gap-3">
              <span className="flex h-12 w-12 items-center justify-center rounded-2xl bg-primary-light text-primary">
                <HeartHandshakeIcon className="h-6 w-6" aria-hidden="true" />
              </span>
              <div>
                <h1 className="text-3xl font-bold text-ink">عن منصة يَسَّرْنَالَك</h1>
                <p className="text-sm text-ink-soft">
                  دعم تعليمي وتأهيلي متكامل للأطفال ذوي صعوبات التعلّم
                </p>
              </div>
            </div>

            <p className="text-base leading-relaxed text-ink-soft">
              تهدف منصة <strong className="text-ink">يَسَّرْنَالَك</strong> إلى مساعدة الأسر في
              مصر والعالم العربي على فهم صعوبات التعلّم (عُسر القراءة، عُسر الكتابة، عُسر
              الحساب، وتشتت الانتباه) وربطهم بأطباء وأخصائيين معتمدين مع متابعة عملية
              بتمارين تفاعلية مخصصة للطفل.
            </p>

            <div className="grid gap-4 sm:grid-cols-3">
              <div className="rounded-2xl bg-cream p-5">
                <h2 className="font-bold text-ink">أطباء وأخصائيون موثّقون</h2>
                <p className="mt-1.5 text-sm leading-relaxed text-ink-soft">
                  تتم مراجعة واعتماد حسابات الأطباء وأخصائيي المتابعة من إدارة المنصة قبل
                  ظهورها للأهالي.
                </p>
              </div>
              <div className="rounded-2xl bg-cream p-5">
                <h2 className="font-bold text-ink">تمارين تراعي الطفل</h2>
                <p className="mt-1.5 text-sm leading-relaxed text-ink-soft">
                  تمارين مبسطة بدعم القراءة الصوتية وأدوات إمكانية الوصول ونقاط وتحفيز يومي
                  للاستمرار.
                </p>
              </div>
              <div className="rounded-2xl bg-cream p-5">
                <h2 className="font-bold text-ink">متابعة مستمرة للأسرة</h2>
                <p className="mt-1.5 text-sm leading-relaxed text-ink-soft">
                  حجوزات عيادات منظمة، مجتمع للأسئلة والأجوبة بإشراف مختصين، ومتابعة لتقدم كل
                  طفل.
                </p>
              </div>
            </div>

            <div className="flex flex-wrap gap-3 pt-2">
              <Button to="/doctors" variant="primary">
                تصفح الأطباء المعتمدين
              </Button>
              <Button to="/signup" variant="accent">
                أنشئ حسابك الآن
              </Button>
            </div>
          </section>
        )}

        {section === 'privacy' && (
          <section className="space-y-6 rounded-card border border-line bg-surface p-8 shadow-soft">
            <div className="flex items-center gap-3">
              <span className="flex h-12 w-12 items-center justify-center rounded-2xl bg-primary-light text-primary">
                <LockIcon className="h-6 w-6" aria-hidden="true" />
              </span>
              <div>
                <h1 className="text-3xl font-bold text-ink">سياسة الخصوصية وحماية البيانات</h1>
                <p className="text-sm text-ink-soft">
                  أمان بيانات طفلك وأسرتك أولوية أساسية في يَسَّرْنَالَك
                </p>
              </div>
            </div>

            <ul className="space-y-4 text-base leading-relaxed text-ink-soft">
              <li className="rounded-2xl bg-cream p-5">
                <h2 className="flex items-center gap-2 font-bold text-ink">
                  <ShieldCheckIcon className="h-5 w-5 text-primary" aria-hidden="true" />
                  سرية بيانات الأطفال والأهالي
                </h2>
                <p className="mt-1.5 text-sm">
                  تُستخدم بيانات الطفل وتاريخه التعليمي فقط لتخصيص التمارين ومتابعة التقدم مع
                  الطبيب والأخصائي المعنيين، ولا تُشارك مع أي أطراف خارجية.
                </p>
              </li>
              <li className="rounded-2xl bg-cream p-5">
                <h2 className="font-bold text-ink">مراجعة بيانات المختصين</h2>
                <p className="mt-1.5 text-sm">
                  تُعرض البيانات المهنية للأطباء وأخصائيي المتابعة لإدارة المنصة بغرض التحقق
                  والاعتماد، ولا تُنشر بيانات التواصل الشخصية إلا وفق ما يلزم للحجز والمتابعة.
                </p>
              </li>
              <li className="rounded-2xl bg-cream p-5">
                <h2 className="font-bold text-ink">الوصول الآمن والتحكم بالحساب</h2>
                <p className="mt-1.5 text-sm">
                  تُحمى جميع الجلسات برموز مصادقة مشفرة (JWT)، ويمكن للمستخدم تغيير كلمة المرور
                  أو استعادتها في أي وقت من إعدادات حسابه.
                </p>
              </li>
            </ul>
          </section>
        )}

        {section === 'contact' && (
          <section className="space-y-6 rounded-card border border-line bg-surface p-8 shadow-soft">
            <div className="flex items-center gap-3">
              <span className="flex h-12 w-12 items-center justify-center rounded-2xl bg-primary-light text-primary">
                <MailIcon className="h-6 w-6" aria-hidden="true" />
              </span>
              <div>
                <h1 className="text-3xl font-bold text-ink">تواصل معنا</h1>
                <p className="text-sm text-ink-soft">
                  فريق دعم يَسَّرْنَالَك جاهز للإجابة على استفسارات الأهالي والأطباء
                </p>
              </div>
            </div>

            <div className="grid gap-4 sm:grid-cols-3">
              <div className="rounded-2xl bg-cream p-5">
                <p className="flex items-center gap-2 text-sm font-bold text-ink">
                  <MailIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                  البريد الإلكتروني للدعم
                </p>
                <a
                  href="mailto:support@yassarnalak.eg"
                  dir="ltr"
                  className="mt-2 inline-block text-sm font-bold text-primary hover:underline"
                >
                  support@yassarnalak.eg
                </a>
              </div>

              <div className="rounded-2xl bg-cream p-5">
                <p className="flex items-center gap-2 text-sm font-bold text-ink">
                  <ClockIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                  ساعات الرد والمتابعة
                </p>
                <p className="mt-2 text-sm text-ink-soft">
                  الأحد – الخميس، ٩:٠٠ صباحًا – ٦:٠٠ مساءً بتوقيت القاهرة
                </p>
              </div>

              <div className="rounded-2xl bg-cream p-5">
                <p className="flex items-center gap-2 text-sm font-bold text-ink">
                  <MapPinIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                  نطاق الخدمة
                </p>
                <p className="mt-2 text-sm text-ink-soft">
                  جمهورية مصر العربية — القاهرة والجيزة والإسكندرية و١٧ محافظة
                </p>
              </div>
            </div>

            <div className="rounded-2xl border border-line/70 bg-cream/60 p-5">
              <h2 className="font-bold text-ink">هل لديك سؤال تربوي أو طبي عام؟</h2>
              <p className="mt-1 text-sm text-ink-soft">
                إذا كنت ولي أمر مسجلًا، يمكنك طرح سؤالك مباشرة في قسم المجتمع ليجيب عنه
                الأخصائيون المعتمدون.
              </p>
              <div className="mt-4 flex flex-wrap gap-3">
                <Button to="/community" variant="primary">
                  الانتقال إلى المجتمع
                </Button>
                <Button to="/signup" variant="secondary">
                  إنشاء حساب جديد
                </Button>
              </div>
            </div>
          </section>
        )}
      </main>

      <Disclaimer />
      <Footer />
    </div>
  );
}
