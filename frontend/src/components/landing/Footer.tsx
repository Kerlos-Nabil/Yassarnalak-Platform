import { Link } from 'react-router-dom';
import { MailIcon, MapPinIcon } from 'lucide-react';
import { Logo } from '../ui/Logo';
import { homePathFor, useAuth, type User } from '../../auth/AuthContext';
import { footerGroups } from '../../data/landing';
import type { FooterGroup, FooterLink } from '../../types/landing';
import { toArabicDigits } from '../../utils/numbers';

const linkClass =
  'inline-block py-0.5 text-sm sm:text-base text-ink-soft transition-colors duration-200 hover:text-primary';

function accountGroupFor(user: User | null): FooterGroup {
  if (!user) {
    return {
      title: 'ابدأ معنا',
      links: [
        { label: 'إنشاء حساب جديد', to: '/signup' },
        { label: 'تسجيل الدخول', to: '/login' },
        { label: 'مجالات الدعم', to: '/#difficulties' },
      ],
    };
  }

  const links: FooterLink[] = [
    {
      label:
        user.role === 'admin'
          ? 'لوحة الإدارة'
          : user.role === 'parent'
            ? 'حسابي والأطفال'
            : user.status === 'approved'
              ? user.role === 'doctor'
                ? 'بوابة الطبيب'
                : 'لوحة الأخصائي'
              : 'حالة الطلب',
      to: homePathFor(user),
    },
  ];

  if (user.role === 'parent') {
    links.push(
      { label: 'المجتمع', to: '/community' },
      { label: 'لوحة المتصدرين', to: '/leaderboard' }
    );
  } else if (user.role === 'doctor' && user.status === 'approved') {
    links.push(
      { label: 'المجتمع', to: '/community' },
      { label: 'لوحة المتصدرين', to: '/leaderboard' }
    );
  } else if (user.role === 'specialist' && user.status === 'approved') {
    links.push(
      { label: 'استوديو التمارين', to: '/studio' },
      { label: 'أسئلة الأهالي', to: '/specialist/questions' }
    );
  } else if (user.role === 'admin') {
    links.push({ label: 'لوحة المتصدرين', to: '/leaderboard' });
  }

  return { title: 'حسابي', links };
}

export function Footer() {
  const { user } = useAuth();
  const currentYear = toArabicDigits(new Date().getFullYear());
  const groups: FooterGroup[] = [
    footerGroups[0],
    accountGroupFor(user),
    footerGroups[1],
  ];

  return (
    <footer
      className="relative overflow-hidden border-t border-line/60 bg-cream"
      dir="rtl"
    >
      <div className="mx-auto grid max-w-[1140px] gap-10 px-6 py-14 md:grid-cols-[1.6fr_repeat(3,1fr)] lg:gap-10">
        <div className="space-y-4">
          <Link
            to="/"
            aria-label="يَسَّرْنَالَك — الصفحة الرئيسية"
            className="inline-block rounded-xl"
          >
            <Logo />
          </Link>

          <p className="max-w-[300px] text-sm leading-relaxed text-ink-soft sm:text-base">
            منصة عربية تربط العائلات بأطباء وأخصائيين موثّقين وتوفّر تمارين تفاعلية
            لدعم الأطفال ذوي صعوبات التعلّم.
          </p>

          <div className="space-y-1.5 pt-1 text-sm text-ink-soft">
            <p className="flex items-center gap-2">
              <MailIcon className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
              <a
                href="mailto:support@yassarnalak.eg"
                dir="ltr"
                className="font-semibold text-ink hover:text-primary hover:underline"
              >
                support@yassarnalak.eg
              </a>
            </p>
            <p className="flex items-center gap-2">
              <MapPinIcon className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
              <span>جمهورية مصر العربية</span>
            </p>
          </div>
        </div>

        {groups.map((group) => (
          <nav key={group.title} aria-label={group.title} className="space-y-4">
            <h2 className="text-sm font-bold tracking-tight text-ink sm:text-base">
              {group.title}
            </h2>
            <ul className="space-y-2.5">
              {group.links.map((link) => (
                <li key={link.label}>
                  {link.to ? (
                    <Link to={link.to} className={linkClass}>
                      {link.label}
                    </Link>
                  ) : (
                    <a href={link.href} className={linkClass}>
                      {link.label}
                    </a>
                  )}
                </li>
              ))}
            </ul>
          </nav>
        ))}
      </div>

      <div className="border-t border-line/40 bg-black/[0.01]">
        <div className="mx-auto flex max-w-[1140px] flex-col items-center justify-between gap-3 px-6 py-5 text-xs text-ink-soft sm:flex-row sm:text-sm">
          <p>© {currentYear} يَسَّرْنَالَك. جميع الحقوق محفوظة.</p>
          <p className="text-ink-soft/80">دعم تعليمي وتخصصي للأطفال في مصر</p>
        </div>
      </div>
    </footer>
  );
}
