import { useCallback, useEffect, useState } from 'react';
import {
  AccessibilityIcon,
  BabyIcon,
  BookOpenIcon,
  CalendarCheckIcon,
  FileTextIcon,
  LockIcon,
  MapPinIcon,
  PlayCircleIcon,
  PlusIcon,
  SearchIcon,
  ShieldCheckIcon,
  UserRoundCheckIcon,
  UsersRoundIcon,
} from 'lucide-react';
import { Link } from 'react-router-dom';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { inputClass } from '../components/signup/Field';
import { useAuth } from '../auth/AuthContext';
import { useA11y } from '../a11y/AccessibilityProvider';
import { bookingsApi, childrenApi } from '../api/bookings';
import { ApiError } from '../api/client';
import type { BookingItem, ChildProfile } from '../types/booking';
import { conditionLabel, conditions, severityLabels } from '../data/conditions';
import { usePlatform } from '../store/platform';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const card = 'rounded-card border border-line bg-surface p-6 shadow-soft';

export function ParentProfile() {
  const { user } = useAuth();
  const { openPanel } = useA11y();
  const { cases } = usePlatform();

  const [children, setChildren] = useState<ChildProfile[]>([]);
  const [bookings, setBookings] = useState<BookingItem[]>([]);
  const [loadingBookings, setLoadingBookings] = useState(true);
  const [cancellingId, setCancellingId] = useState<string | null>(null);
  const [bookingError, setBookingError] = useState('');

  // Inline Add Child form state
  const [showAddChild, setShowAddChild] = useState(false);
  const [childName, setChildName] = useState('');
  const [childBirthDate, setChildBirthDate] = useState('');
  const [childGender, setChildGender] = useState<'male' | 'female'>('male');
  const [childUsername, setChildUsername] = useState('');
  const [childPin, setChildPin] = useState('');
  const [childError, setChildError] = useState('');
  const [addingChild, setAddingChild] = useState(false);

  const loadData = useCallback(async () => {
    setLoadingBookings(true);
    setBookingError('');
    try {
      const [kids, bks] = await Promise.all([
        childrenApi.getMyChildren(),
        bookingsApi.getMyBookings('', 1, 20),
      ]);
      setChildren(kids);
      setBookings(bks.items);
    } catch (err) {
      setBookingError(err instanceof ApiError ? err.message : 'تعذر تحميل البيانات.');
    } finally {
      setLoadingBookings(false);
    }
  }, []);

  useEffect(() => {
    if (user?.role === 'parent') {
      loadData();
    }
  }, [user, loadData]);

  if (!user) return null;

  const firstName = user.name.split(' ')[0];
  const myCases = cases
    .filter((c) => c.parentId === user.id)
    .sort((a, b) => b.createdAt.localeCompare(a.createdAt));
  const latest = myCases[0];
  const confirmedCase = myCases.find((c) => c.confirmed);
  const upcoming = bookings.filter((b) => b.status === 'confirmed');
  const examined = bookings.filter((b) => b.status === 'examined');

  const headline = confirmedCase
    ? { text: 'مؤكد ومتابَع', cls: 'bg-success-tint text-success-ink', dot: 'bg-success' }
    : upcoming.length > 0
    ? { text: 'الحجز مؤكد', cls: 'bg-primary-light text-primary', dot: 'bg-primary' }
    : examined.length > 0
    ? { text: 'تم الكشف', cls: 'bg-success-tint text-success-ink', dot: 'bg-success' }
    : { text: 'بانتظار الكشف الطبي', cls: 'bg-warning-tint text-warning-ink', dot: 'bg-warning' };

  const tiles: { icon: React.ReactNode; label: string; to?: string; href?: string }[] = [
    { icon: <SearchIcon className="h-6 w-6" aria-hidden="true" />, label: 'ابحث عن دكتور قريب منك', to: '/doctors' },
    { icon: <UsersRoundIcon className="h-6 w-6" aria-hidden="true" />, label: 'مجتمع الأهالي', to: '/community' },
    { icon: <BookOpenIcon className="h-6 w-6" aria-hidden="true" />, label: 'اسأل أخصائي', to: '/community/ask' },
    { icon: <FileTextIcon className="h-6 w-6" aria-hidden="true" />, label: 'أسئلتي', to: '/community/my-questions' },
    { icon: <PlayCircleIcon className="h-6 w-6" aria-hidden="true" />, label: 'تمرين تجريبي', to: '/exercise' },
  ];

  const tileClass =
    'flex min-h-[56px] items-center gap-3 rounded-2xl px-3 font-semibold text-ink transition-colors duration-200 hover:bg-primary-light hover:text-primary';

  const handleCancelBooking = async (bookingId: string) => {
    setCancellingId(bookingId);
    setBookingError('');
    try {
      const updated = await bookingsApi.cancelBooking(bookingId);
      setBookings((prev) => prev.map((b) => (b.id === bookingId ? updated : b)));
    } catch (err) {
      setBookingError(err instanceof ApiError ? err.message : 'تعذر إلغاء الحجز.');
    } finally {
      setCancellingId(null);
    }
  };

  const handleAddChild = async (e: React.FormEvent) => {
    e.preventDefault();
    setChildError('');
    if (!childName.trim() || !childBirthDate || !childUsername.trim() || !/^\d{4,6}$/.test(childPin)) {
      setChildError('أدخل اسم الطفل وتاريخ الميلاد واسم المستخدم ورقم سري (4-6 أرقام).');
      return;
    }

    setAddingChild(true);
    try {
      const created = await childrenApi.createChild({
        name: childName.trim(),
        birthDate: childBirthDate,
        gender: childGender,
        username: childUsername.trim(),
        pin: childPin,
      });
      setChildren((prev) => [...prev, created]);
      setChildName('');
      setChildBirthDate('');
      setChildUsername('');
      setChildPin('');
      setShowAddChild(false);
    } catch (err) {
      setChildError(err instanceof ApiError ? err.message : 'تعذر إضافة الطفل.');
    } finally {
      setAddingChild(false);
    }
  };

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[1100px] space-y-6 px-6 py-10">
        <header className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h1 className="text-4xl font-bold text-ink">أهلًا، {firstName}</h1>
            <p className="mt-1 flex items-center gap-2 text-ink-soft">
              <MapPinIcon className="h-5 w-5 text-primary" aria-hidden="true" />
              {[user.area, user.governorate].filter(Boolean).join('، ') || 'غير محدد'}
            </p>
          </div>
          <span className={`inline-flex items-center gap-2 rounded-full px-4 py-1.5 text-base font-bold ${headline.cls}`}>
            <span className={`h-2 w-2 rounded-full ${headline.dot}`} aria-hidden="true" />
            {headline.text}
          </span>
        </header>

        <div className="grid gap-6 lg:grid-cols-3">
          <section aria-labelledby="children-title" className={`${card} lg:col-span-2`}>
            <div className="flex flex-wrap items-center justify-between gap-3">
              <h2 id="children-title" className="flex items-center gap-2 text-2xl font-bold text-ink">
                <BabyIcon className="h-6 w-6 text-primary" aria-hidden="true" />
                أطفالي
              </h2>
              <Button
                type="button"
                variant="secondary"
                onClick={() => {
                  setShowAddChild((v) => !v);
                  setChildError('');
                }}
              >
                <PlusIcon aria-hidden="true" />
                {showAddChild ? 'إغلاق' : 'إضافة طفل'}
              </Button>
            </div>

            {showAddChild && (
              <form onSubmit={handleAddChild} className="mt-4 grid gap-3 rounded-2xl border border-line bg-cream/70 p-4 sm:grid-cols-2">
                {childError && (
                  <p role="alert" className="rounded-xl bg-error-tint px-3 py-2 text-sm font-semibold text-error sm:col-span-2">
                    {childError}
                  </p>
                )}
                <div>
                  <label htmlFor="c-name" className="mb-1 block text-sm font-bold text-ink">اسم الطفل</label>
                  <input id="c-name" className={inputClass} value={childName} onChange={(e) => setChildName(e.target.value)} placeholder="مثال: ياسين أحمد" />
                </div>
                <div>
                  <label htmlFor="c-birth" className="mb-1 block text-sm font-bold text-ink">تاريخ الميلاد</label>
                  <input id="c-birth" type="date" className={inputClass} value={childBirthDate} onChange={(e) => setChildBirthDate(e.target.value)} />
                </div>
                <div>
                  <label htmlFor="c-gender" className="mb-1 block text-sm font-bold text-ink">النوع</label>
                  <select id="c-gender" className={inputClass} value={childGender} onChange={(e) => setChildGender(e.target.value as 'male' | 'female')}>
                    <option value="male">ولد</option>
                    <option value="female">بنت</option>
                  </select>
                </div>
                <div>
                  <label htmlFor="c-user" className="mb-1 block text-sm font-bold text-ink">اسم دخول الطفل</label>
                  <input id="c-user" dir="ltr" className={`${inputClass} text-end`} value={childUsername} onChange={(e) => setChildUsername(e.target.value)} placeholder="yassin_1" />
                </div>
                <div>
                  <label htmlFor="c-pin" className="mb-1 block text-sm font-bold text-ink">الرمز السري للطفل (4-6 أرقام)</label>
                  <input id="c-pin" dir="ltr" type="password" inputMode="numeric" className={`${inputClass} text-end`} value={childPin} onChange={(e) => setChildPin(e.target.value)} placeholder="1234" />
                </div>
                <div className="flex items-end">
                  <Button type="submit" variant="accent" fullWidth disabled={addingChild}>
                    {addingChild ? 'جاري الإضافة…' : 'حفظ الطفل'}
                  </Button>
                </div>
              </form>
            )}

            {children.length > 0 ? (
              <div className="mt-5 space-y-3">
                {children.map((child) => (
                  <div key={child.id} className="flex flex-wrap items-center gap-4 rounded-2xl border border-line bg-cream/60 p-5">
                    <span aria-hidden="true" className="flex h-16 w-16 items-center justify-center rounded-2xl bg-kid-sun text-2xl font-bold text-ink">
                      {child.name.charAt(0)}
                    </span>
                    <div className="min-w-0 flex-1">
                      <p className="text-xl font-bold text-ink">{child.name}</p>
                      <p className="text-base text-ink-soft">{child.ageText}</p>
                      <p className="mt-1 text-xs text-ink-soft">اسم الدخول: {child.username}</p>
                    </div>
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun/80 px-3.5 py-1.5 text-sm font-extrabold text-ink">
                        {child.points} نقطة
                      </span>
                      <span className="inline-flex items-center gap-1.5 rounded-full bg-[#FFF0E6] px-3.5 py-1.5 text-sm font-bold text-[#C2410C]">
                        سلسلة {child.currentStreak} يوم
                      </span>
                      <span className="rounded-full bg-primary-light px-4 py-1.5 text-sm font-bold text-primary">
                        {child.learningDifficulty !== 'unknown' ? child.learningDifficulty : 'بانتظار التقييم'}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <p className="mt-5 text-ink-soft">لسه ما أضفتش طفل. أضف بيانات طفلك لتتمكن من حجز كشف مع الطبيب.</p>
            )}
            {!confirmedCase && (
              <p className="mt-4 flex items-start gap-2 text-sm text-ink-soft">
                <ShieldCheckIcon className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                بعد ما الدكتور يكشف على طفلك ويؤكد التشخيص، بتتفتح خطة المتابعة الخاصة بصعوبته.
              </p>
            )}
          </section>

          <section aria-labelledby="quick-title" className={card}>
            <h2 id="quick-title" className="text-2xl font-bold text-ink">اختصارات</h2>
            <ul className="mt-4 space-y-2">
              {tiles.map((t) => (
                <li key={t.label}>
                  {t.to ? (
                    <Link to={t.to} className={tileClass}><span className="text-primary">{t.icon}</span>{t.label}</Link>
                  ) : (
                    <a href={t.href} className={tileClass}><span className="text-primary">{t.icon}</span>{t.label}</a>
                  )}
                </li>
              ))}
              <li>
                <button type="button" onClick={openPanel} className={`${tileClass} w-full text-start`}>
                  <span className="text-primary"><AccessibilityIcon className="h-6 w-6" aria-hidden="true" /></span>
                  إعدادات سهولة الوصول
                </button>
              </li>
            </ul>
          </section>

          <section aria-labelledby="bookings-title" className={`${card} lg:col-span-3`}>
            <div className="flex flex-wrap items-center justify-between gap-3">
              <h2 id="bookings-title" className="flex items-center gap-2 text-2xl font-bold text-ink">
                <CalendarCheckIcon className="h-6 w-6 text-primary" aria-hidden="true" />
                حجوزاتي ({toArabicDigits(bookings.length)})
              </h2>
              <Button to="/doctors" variant="accent">
                <SearchIcon aria-hidden="true" />
                حجز موعد جديد
              </Button>
            </div>

            {bookingError && (
              <p role="alert" className="mt-4 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
                {bookingError}
              </p>
            )}

            {loadingBookings ? (
              <div className="mt-5 h-32 animate-pulse rounded-2xl bg-cream" />
            ) : bookings.length === 0 ? (
              <div className="mt-5">
                <p className="text-ink-soft">مفيش حجوزات لسه. ابدأ بالبحث عن دكتور قريب منك{user.governorate ? ` في ${user.governorate}` : ''}.</p>
                <Button to="/doctors" variant="secondary" className="mt-4"><SearchIcon aria-hidden="true" />ابحث عن دكتور</Button>
              </div>
            ) : (
              <ul className="mt-4 grid gap-4 md:grid-cols-2">
                {bookings.map((b) => (
                  <li key={b.id} className="rounded-2xl border border-line bg-cream/60 p-4">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <Link to={`/doctors/${b.doctorId}`} className="text-lg font-bold text-ink hover:text-primary hover:underline">
                          {b.doctorName}
                        </Link>
                        <p className="text-xs text-ink-soft">{b.doctorSpecialty}{b.clinicName ? ` · ${b.clinicName}` : ''}</p>
                      </div>
                      <span
                        className={`rounded-full px-3 py-0.5 text-sm font-bold ${
                          b.status === 'confirmed'
                            ? 'bg-primary-light text-primary'
                            : b.status === 'examined'
                            ? 'bg-success-tint text-success-ink'
                            : 'bg-error-tint text-error'
                        }`}
                      >
                        {b.status === 'confirmed' ? 'مؤكد' : b.status === 'examined' ? 'تم الكشف' : 'ملغي'}
                      </span>
                    </div>

                    <p className="mt-2 text-sm font-semibold text-ink">الطفل: {b.childName}</p>
                    <p className="text-sm text-ink-soft">{longDate(b.date)} — {b.slot}</p>
                    {b.clinicAddress && <p className="mt-1 text-xs text-ink-soft">{b.clinicAddress}</p>}
                    {b.notes && <p className="mt-2 rounded-xl bg-surface p-2 text-xs text-ink-soft">ملاحظتك: {b.notes}</p>}

                    {b.status === 'confirmed' && (
                      <div className="mt-3 flex justify-end">
                        <button
                          type="button"
                          disabled={cancellingId === b.id}
                          onClick={() => handleCancelBooking(b.id)}
                          className="min-h-[44px] rounded-full px-4 text-sm font-bold text-error hover:bg-error-tint disabled:opacity-50"
                        >
                          {cancellingId === b.id ? 'جاري الإلغاء…' : 'إلغاء الحجز'}
                        </button>
                      </div>
                    )}
                  </li>
                ))}
              </ul>
            )}
          </section>

          <section aria-labelledby="dx-title" className={card}>
            <h2 id="dx-title" className="flex items-center gap-2 text-2xl font-bold text-ink">
              <FileTextIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              التشخيص والروشتة
            </h2>
            {latest ? (
              <div className="mt-4 space-y-2">
                <p className="text-lg font-bold text-ink">
                  {latest.confirmed ? `${conditionLabel(latest.condition)} — ${latest.severity ? severityLabels[latest.severity] : ''}` : 'لم يتأكد التشخيص'}
                </p>
                <p className="text-sm text-ink-soft">{latest.doctorName} — {longDate(latest.createdAt.slice(0, 10))}</p>
                <p className="text-ink-soft"><strong className="text-ink">التوصيات:</strong> {latest.recommendations}</p>
              </div>
            ) : (
              <div className="mt-5 flex items-start gap-3 rounded-2xl bg-cream/60 p-4 text-ink-soft">
                <LockIcon className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
                <p>هتظهر هنا بعد ما الدكتور يكشف على طفلك ويؤكد التشخيص.</p>
              </div>
            )}
          </section>

          <section aria-labelledby="sp-title" className={card}>
            <h2 id="sp-title" className="flex items-center gap-2 text-2xl font-bold text-ink">
              <UserRoundCheckIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              المتخصص المتابع
            </h2>
            {confirmedCase?.specialistName ? (
              <div className="mt-4">
                <p className="text-lg font-bold text-ink">{confirmedCase.specialistName}</p>
                <p className="text-sm text-ink-soft">بيتابع تقدّم {confirmedCase.childName} وبيكلّفه بالتمارين.</p>
              </div>
            ) : (
              <div className="mt-5 flex items-start gap-3 rounded-2xl bg-cream/60 p-4 text-ink-soft">
                <LockIcon className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
                <p>هيتعيّن لطفلك أخصائي متابعة بعد تأكيد التشخيص.</p>
              </div>
            )}
          </section>

          <section aria-labelledby="com-title" className={card}>
            <h2 id="com-title" className="flex items-center gap-2 text-2xl font-bold text-ink">
              <UsersRoundIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              مجتمعي
            </h2>
            <div className="mt-4 space-y-3">
              <p className="text-sm text-ink-soft">
                اسأل أخصائيي المنصة وتصفّح الإجابات المنشورة في ({conditions.map((c) => c.label).join('، ')}).
              </p>
              <Button to="/community" variant="secondary">تصفح المجتمع</Button>
            </div>
          </section>
        </div>

        <p className="flex items-center gap-2 text-sm text-ink-soft">
          <ShieldCheckIcon className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
          المنصة محتوى توعوي وداعم — لا تقدّم تشخيصًا. التشخيص من اختصاص الدكتور فقط.
        </p>
      </main>
    </div>
  );
}
