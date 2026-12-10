 
import { type FormEvent, useCallback, useEffect, useState } from 'react';
import {
  CalendarCheckIcon,
  CheckCircle2Icon,
  ClipboardListIcon,
  ClockIcon,
  FileTextIcon,
  KeyRoundIcon,
  PhoneIcon,
  SettingsIcon,
  StethoscopeIcon,
  UserRoundCheckIcon,
  UsersIcon,
  XCircleIcon,
} from 'lucide-react';

import { Link, Navigate } from 'react-router-dom';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { inputClass } from '../components/signup/Field';
import { Pagination } from '../components/community/Pagination';
import { useAuth } from '../auth/AuthContext';
import { bookingsApi } from '../api/bookings';
import { doctorsApi } from '../api/doctors';
import { ApiError } from '../api/client';
import type { PagedResult } from '../types/community';
import type {
  BookingItem,
  BookingStatus,
  DoctorDashboardSummary,
  DoctorDetail,
} from '../types/booking';
import { ageText, longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const card = 'rounded-card border border-line bg-surface p-6 shadow-soft';

const dayOptions = [
  { id: 0, label: 'الأحد' },
  { id: 1, label: 'الإثنين' },
  { id: 2, label: 'الثلاثاء' },
  { id: 3, label: 'الأربعاء' },
  { id: 4, label: 'الخميس' },
  { id: 5, label: 'الجمعة' },
  { id: 6, label: 'السبت' },
];

export function DoctorHome() {
  const { user, refreshProfile } = useAuth();

  const [summary, setSummary] = useState<DoctorDashboardSummary>({
    upcomingCount: 0,
    examinedCount: 0,
    cancelledCount: 0,
    totalCount: 0,
  });

  const [statusFilter, setStatusFilter] = useState<BookingStatus | ''>('confirmed');
  const [dateFilter, setDateFilter] = useState('');
  const [page, setPage] = useState(1);
  const [bookingsPage, setBookingsPage] = useState<PagedResult<BookingItem> | null>(null);
  const [examinedBookings, setExaminedBookings] = useState<BookingItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [bookingNotice, setBookingNotice] = useState('');
  const [updatingId, setUpdatingId] = useState<string | null>(null);
  const [confirmCancelId, setConfirmCancelId] = useState<string | null>(null);

  // Clinic profile & schedule settings panel
  const [doctorProfile, setDoctorProfile] = useState<DoctorDetail | null>(null);
  const [showSchedule, setShowSchedule] = useState(false);
  const [workDays, setWorkDays] = useState<number[]>([0, 1, 2, 3, 4]);
  const [slotsText, setSlotsText] = useState('4:00 م, 5:00 م, 6:00 م, 7:00 م');
  const [price, setPrice] = useState('400');
  const [experienceYears, setExperienceYears] = useState('');
  const [clinicName, setClinicName] = useState('');
  const [clinicAddress, setClinicAddress] = useState('');
  const [bio, setBio] = useState('');
  const [savingSchedule, setSavingSchedule] = useState(false);
  const [scheduleNotice, setScheduleNotice] = useState('');

  const loadBookingsAndSummary = useCallback(async () => {
    setLoading(true);
    setError('');

    try {
      const [sum, list, examined] = await Promise.all([
        bookingsApi.getDoctorSummary(),
        bookingsApi.getDoctorBookings(statusFilter, dateFilter, page, 12),
        bookingsApi.getDoctorBookings('examined', '', 1, 10),
      ]);

      setSummary(sum);
      setBookingsPage(list);
      setExaminedBookings(examined.items);
    } catch (err) {
      if (err instanceof ApiError && err.status === 403) {
        await refreshProfile().catch(() => null);
        setError('حسابك غير معتمد بعد. يرجى انتظار موافقة الإدارة قبل الوصول للحجوزات.');
      } else {
        setError(err instanceof ApiError ? err.message : 'تعذر تحميل الحجوزات.');
      }
    } finally {
      setLoading(false);
    }
  }, [statusFilter, dateFilter, page, refreshProfile]);

  useEffect(() => {
    if (user?.role === 'doctor' && user.status === 'approved') {
      loadBookingsAndSummary();
    }
  }, [user, loadBookingsAndSummary]);

  useEffect(() => {
    if (user?.role !== 'doctor' || user.status !== 'approved') return;

    doctorsApi
      .getMySchedule()
      .then((doc) => {
        setDoctorProfile(doc);
        setWorkDays(doc.workDays);
        setSlotsText(doc.slots.join(', '));
        setPrice(String(doc.price ?? 0));
        setExperienceYears(
          doc.experienceYears !== null && doc.experienceYears !== undefined
            ? String(doc.experienceYears)
            : ''
        );
        setClinicName(doc.clinicName ?? '');
        setClinicAddress(doc.clinicAddress ?? '');
        setBio(doc.bio ?? '');
      })
      .catch(() => {
        // Ignore schedule loading errors here.
      });
  }, [user?.id, user?.role, user?.status]);

  if (!user) return null;
  if (user.role === 'doctor' && user.status !== 'approved') {
    return <Navigate to="/pending" replace />;
  }

  const handleMarkExamined = async (bookingId: string) => {
    setUpdatingId(bookingId);
    setConfirmCancelId(null);
    setError('');
    setBookingNotice('');

    try {
      await bookingsApi.markExamined(bookingId);
      setBookingNotice('تم تأكيد الكشف بنجاح.');
      await loadBookingsAndSummary();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحديث حالة الحجز.');
    } finally {
      setUpdatingId(null);
    }
  };

  const handleCancelBooking = async (bookingId: string) => {
    setUpdatingId(bookingId);
    setError('');
    setBookingNotice('');

    try {
      await bookingsApi.cancelBooking(bookingId);
      setConfirmCancelId(null);
      setBookingNotice('تم إلغاء الحجز بنجاح.');
      await loadBookingsAndSummary();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر إلغاء الحجز.');
    } finally {
      setUpdatingId(null);
    }
  };

  const toggleDay = (dayId: number) => {
    setWorkDays((prev) =>
      prev.includes(dayId)
        ? prev.filter((d) => d !== dayId)
        : [...prev, dayId].sort()
    );
  };

  const handleSaveSchedule = async (e: FormEvent) => {
    e.preventDefault();
    setSavingSchedule(true);
    setScheduleNotice('');
    setError('');

    try {
      const parsedSlots = slotsText
        .split(/[,،\n]+/)
        .map((s) => s.trim())
        .filter(Boolean);

      const parsedPrice = Number(price);
      if (Number.isNaN(parsedPrice) || parsedPrice < 0 || parsedPrice > 100000) {
        setError('سعر الكشف يجب أن يكون بين 0 و 100000 ج.م.');
        return;
      }

      const expTrimmed = experienceYears.trim();
      let parsedExp: number | null = null;
      if (expTrimmed !== '') {
        const expVal = Number(expTrimmed);
        if (!Number.isInteger(expVal) || expVal < 0 || expVal > 80) {
          setError('سنوات الخبرة يجب أن تكون رقمًا صحيحًا بين 0 و 80.');
          return;
        }
        parsedExp = expVal;
      }

      const updated = await doctorsApi.updateMySchedule({
        workDays,
        slots: parsedSlots,
        price: parsedPrice,
        experienceYears: parsedExp,
        clinicName: clinicName.trim() || null,
        clinicAddress: clinicAddress.trim() || null,
        bio: bio.trim() || null,
      });

      setDoctorProfile(updated);
      await refreshProfile().catch(() => null);
      setScheduleNotice('تم حفظ بيانات العيادة والمواعيد بنجاح.');
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر حفظ بيانات العيادة والمواعيد.');
    } finally {
      setSavingSchedule(false);
    }
  };

  const stats = [
    {
      icon: <CalendarCheckIcon className="h-6 w-6" aria-hidden="true" />,
      value: summary.upcomingCount,
      label: 'حجوزات قادمة',
    },
    {
      icon: <ClipboardListIcon className="h-6 w-6" aria-hidden="true" />,
      value: summary.examinedCount,
      label: 'حالات تم الكشف عليها',
    },
    {
      icon: <XCircleIcon className="h-6 w-6" aria-hidden="true" />,
      value: summary.cancelledCount,
      label: 'حجوزات ملغاة',
    },
    {
      icon: <CheckCircle2Icon className="h-6 w-6" aria-hidden="true" />,
      value: summary.totalCount,
      label: 'إجمالي الحجوزات',
    },
  ];

  const bookings = bookingsPage?.items ?? [];

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-[1100px] space-y-6 px-6 py-10">
        <header className="flex flex-wrap items-end justify-between gap-3">
          <div>
            <h1 className="text-4xl font-bold text-ink">
              مرحبًا، د. {user.name.split(' ')[0]}
            </h1>
            <p className="text-ink-soft">
              تابع حجوزات عيادتك ومواعيد الكشف في مكان واحد.
            </p>
          </div>

          <div className="flex flex-wrap gap-3">
            <Button
              type="button"
              variant="primary"
              onClick={() => {
                setShowSchedule((v) => !v);
                setScheduleNotice('');
              }}
            >
              <SettingsIcon aria-hidden="true" />
              {showSchedule ? 'إخفاء إعدادات العيادة والمواعيد' : 'إدارة العيادة والمواعيد'}
            </Button>

            <Button variant="secondary" to={`/doctors/${user.id}`}>
              شوف ملفك العام
            </Button>

            <Button variant="secondary" to="/change-password">
              <KeyRoundIcon className="me-2 h-4 w-4" aria-hidden="true" />
              تغيير كلمة المرور
            </Button>
          </div>
        </header>

        <ul className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {stats.map((s) => (
            <li key={s.label} className={card}>
              <span className="text-primary">{s.icon}</span>
              <p className="mt-2 text-5xl font-bold text-ink">
                {toArabicDigits(s.value)}
              </p>
              <p className="text-base text-ink-soft">{s.label}</p>
            </li>
          ))}
        </ul>

        <section aria-labelledby="doc-profile-title" className={card}>
          <div className="flex flex-wrap items-center justify-between gap-3">
            <h2
              id="doc-profile-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <StethoscopeIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              ملف العيادة والبيانات المهنية
            </h2>
            <Button
              type="button"
              variant="secondary"
              onClick={() => {
                setShowSchedule(true);
                setScheduleNotice('');
              }}
            >
              تعديل البيانات والمواعيد
            </Button>
          </div>

          <dl className="mt-5 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <div className="rounded-2xl bg-cream px-4 py-3">
              <dt className="text-xs font-semibold text-ink-soft">التخصص</dt>
              <dd className="mt-1 font-bold text-ink">
                {doctorProfile?.specialty || user.pro?.specialty || '—'}
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3">
              <dt className="text-xs font-semibold text-ink-soft">رقم القيد بالنقابة</dt>
              <dd dir="ltr" className="mt-1 text-end font-bold text-ink">
                {doctorProfile?.licenseNo || user.pro?.licenseNo || '—'}
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3">
              <dt className="text-xs font-semibold text-ink-soft">سنوات الخبرة</dt>
              <dd className="mt-1 font-bold text-ink">
                {(doctorProfile?.experienceYears ?? user.pro?.experienceYears) !== undefined &&
                (doctorProfile?.experienceYears ?? user.pro?.experienceYears) !== null
                  ? `${toArabicDigits(doctorProfile?.experienceYears ?? user.pro?.experienceYears ?? 0)} سنة`
                  : 'غير محدد'}
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3">
              <dt className="text-xs font-semibold text-ink-soft">سعر الكشف</dt>
              <dd className="mt-1 font-bold text-ink">
                {toArabicDigits(doctorProfile?.price ?? user.pro?.price ?? 0)} ج.م
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3 sm:col-span-2">
              <dt className="text-xs font-semibold text-ink-soft">العيادة / المركز</dt>
              <dd className="mt-1 font-bold text-ink">
                {doctorProfile?.clinicName || user.pro?.workplace || 'عيادة خاصة'}
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3 sm:col-span-2">
              <dt className="text-xs font-semibold text-ink-soft">عنوان العيادة</dt>
              <dd className="mt-1 font-bold text-ink">
                {doctorProfile?.clinicAddress || user.pro?.clinicAddress || 'لم يُحدد بعد'}
              </dd>
            </div>
            <div className="rounded-2xl bg-cream px-4 py-3 sm:col-span-2 lg:col-span-4">
              <dt className="text-xs font-semibold text-ink-soft">النبذة التعريفية</dt>
              <dd className="mt-1 leading-relaxed text-ink">
                {doctorProfile?.bio || user.pro?.bio || 'لم تُضف نبذة تعريفية بعد.'}
              </dd>
            </div>
          </dl>
        </section>

        {showSchedule && (
          <section aria-labelledby="sched-title" className={card}>
            <h2
              id="sched-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <ClockIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              إعدادات ملف العيادة والمواعيد
            </h2>

            {scheduleNotice && (
              <p
                role="status"
                className="mt-4 rounded-2xl bg-success-tint px-4 py-3 text-sm font-bold text-success-ink"
              >
                {scheduleNotice}
              </p>
            )}

            <form onSubmit={handleSaveSchedule} className="mt-5 space-y-4">
              <div>
                <p className="mb-2 text-sm font-bold text-ink">أيام العمل</p>

                <div className="flex flex-wrap gap-2">
                  {dayOptions.map((d) => (
                    <button
                      key={d.id}
                      type="button"
                      onClick={() => toggleDay(d.id)}
                      className={`min-h-[40px] rounded-full border-2 px-4 text-sm font-bold transition-colors ${
                        workDays.includes(d.id)
                          ? 'border-primary bg-primary text-white'
                          : 'border-line bg-surface text-ink hover:border-primary'
                      }`}
                    >
                      {d.label}
                    </button>
                  ))}
                </div>
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
                <div>
                  <label
                    htmlFor="sch-slots"
                    className="mb-1 block text-sm font-bold text-ink"
                  >
                    المواعيد المتاحة (افصل بفاصلة)
                  </label>
                  <input
                    id="sch-slots"
                    className={inputClass}
                    value={slotsText}
                    onChange={(e) => setSlotsText(e.target.value)}
                    placeholder="4:00 م, 5:00 م, 6:00 م"
                  />
                </div>

                <div>
                  <label
                    htmlFor="sch-price"
                    className="mb-1 block text-sm font-bold text-ink"
                  >
                    سعر الكشف (ج.م)
                  </label>
                  <input
                    id="sch-price"
                    type="number"
                    min={0}
                    max={100000}
                    dir="ltr"
                    className={`${inputClass} text-end`}
                    value={price}
                    onChange={(e) => setPrice(e.target.value)}
                  />
                </div>

                <div>
                  <label
                    htmlFor="sch-exp"
                    className="mb-1 block text-sm font-bold text-ink"
                  >
                    سنوات الخبرة
                  </label>
                  <input
                    id="sch-exp"
                    type="number"
                    min={0}
                    max={80}
                    dir="ltr"
                    className={`${inputClass} text-end`}
                    value={experienceYears}
                    onChange={(e) => setExperienceYears(e.target.value)}
                  />
                </div>

                <div>
                  <label
                    htmlFor="sch-clinic"
                    className="mb-1 block text-sm font-bold text-ink"
                  >
                    اسم العيادة / المركز
                  </label>
                  <input
                    id="sch-clinic"
                    className={inputClass}
                    value={clinicName}
                    onChange={(e) => setClinicName(e.target.value)}
                  />
                </div>

                <div className="sm:col-span-2">
                  <label
                    htmlFor="sch-addr"
                    className="mb-1 block text-sm font-bold text-ink"
                  >
                    عنوان العيادة
                  </label>
                  <input
                    id="sch-addr"
                    className={inputClass}
                    value={clinicAddress}
                    onChange={(e) => setClinicAddress(e.target.value)}
                  />
                </div>
              </div>

              <div>
                <label
                  htmlFor="sch-bio"
                  className="mb-1 block text-sm font-bold text-ink"
                >
                  نبذة تعريفية
                </label>
                <textarea
                  id="sch-bio"
                  className={`${inputClass} min-h-[90px] py-2.5`}
                  value={bio}
                  onChange={(e) => setBio(e.target.value)}
                />
              </div>

              <div className="flex justify-end">
                <Button
                  type="submit"
                  variant="accent"
                  disabled={savingSchedule}
                >
                  {savingSchedule ? 'جاري الحفظ…' : 'حفظ المواعيد'}
                </Button>
              </div>
            </form>
          </section>
        )}

        {bookingNotice && (
          <p
            role="status"
            className="rounded-2xl bg-success-tint px-4 py-3 text-sm font-bold text-success-ink"
          >
            {bookingNotice}
          </p>
        )}

        {error && (
          <p
            role="alert"
            className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error"
          >
            {error}
          </p>
        )}

        <section aria-labelledby="up-title" className={card}>
          <div className="flex flex-wrap items-center justify-between gap-4">
            <h2
              id="up-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <UsersIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              حجوزات العيادة
            </h2>

            <div className="flex flex-wrap items-center gap-2">
              {(
                [
                  { key: 'confirmed', label: 'القادمة' },
                  { key: 'examined', label: 'تم الكشف' },
                  { key: 'cancelled', label: 'الملغاة' },
                  { key: '', label: 'الكل' },
                ] as { key: BookingStatus | ''; label: string }[]
              ).map((tab) => (
                <button
                  key={tab.label}
                  type="button"
                  onClick={() => {
                    setStatusFilter(tab.key);
                    setPage(1);
                  }}
                  className={`min-h-[40px] rounded-full px-4 text-sm font-bold transition-colors ${
                    statusFilter === tab.key
                      ? 'bg-primary text-white'
                      : 'border border-line bg-surface text-ink hover:border-primary'
                  }`}
                >
                  {tab.label}
                </button>
              ))}

              <input
                type="date"
                aria-label="تصفية بالتاريخ"
                className={`${inputClass} !min-h-[40px] w-auto text-sm`}
                value={dateFilter}
                onChange={(e) => {
                  setDateFilter(e.target.value);
                  setPage(1);
                }}
              />

              {dateFilter && (
                <button
                  type="button"
                  onClick={() => {
                    setDateFilter('');
                    setPage(1);
                  }}
                  className="text-sm font-bold text-primary hover:underline"
                >
                  كل التواريخ
                </button>
              )}
            </div>
          </div>

          {loading ? (
            <div className="mt-5 h-40 animate-pulse rounded-2xl bg-cream" />
          ) : bookings.length === 0 ? (
            <p className="mt-4 text-ink-soft">
              مفيش حجوزات مطابقة للتصفية الحالية. ملفك ظاهر للأهالي في صفحة الأطباء،
              وأي حجز جديد هيظهر هنا.
            </p>
          ) : (
            <>
              <ul className="mt-4 divide-y divide-line">
                {bookings.map((b) => (
                  <li
                    key={b.id}
                    className="flex flex-wrap items-center justify-between gap-4 py-4"
                  >
                    <div className="space-y-1">
                      <div className="flex flex-wrap items-center gap-2">
                        <p className="text-lg font-bold text-ink">
                          {b.childName}{' '}
                          <span className="text-base font-normal text-ink-soft">
                            ({ageText(b.childBirthDate)})
                          </span>
                        </p>

                        <span
                          className={`rounded-full px-3 py-0.5 text-xs font-bold ${
                            b.status === 'confirmed'
                              ? 'bg-primary-light text-primary'
                              : b.status === 'examined'
                              ? 'bg-success-tint text-success-ink'
                              : 'bg-error-tint text-error'
                          }`}
                        >
                          {b.status === 'confirmed'
                            ? 'مؤكد'
                            : b.status === 'examined'
                            ? 'تم الكشف'
                            : 'ملغي'}
                        </span>
                      </div>

                      <p className="text-ink-soft">
                        ولي الأمر: <strong className="text-ink">{b.parentName}</strong>

                        {b.parentPhone && (
                          <span className="ms-3 inline-flex items-center gap-1 text-sm">
                            <PhoneIcon
                              className="h-3.5 w-3.5 text-primary"
                              aria-hidden="true"
                            />
                            <span dir="ltr">{b.parentPhone}</span>
                          </span>
                        )}
                      </p>

                      <p className="text-sm font-semibold text-primary">
                        {longDate(b.date)} — {b.slot}
                      </p>

                      {b.notes && (
                        <p className="text-sm text-ink-soft">
                          ملاحظات: {b.notes}
                        </p>
                      )}
                    </div>

                    {b.status === 'confirmed' && (
                      <div className="flex flex-wrap items-center gap-2">
                        <Button
                          type="button"
                          variant="secondary"
                          disabled={updatingId === b.id}
                          onClick={() => handleMarkExamined(b.id)}
                        >
                          {updatingId === b.id ? 'جاري التحديث…' : 'تم الكشف'}
                        </Button>

                        {confirmCancelId === b.id ? (
                          <>
                            <Button
                              type="button"
                              variant="primary"
                              disabled={updatingId === b.id}
                              onClick={() => handleCancelBooking(b.id)}
                            >
                              {updatingId === b.id ? 'جاري الإلغاء…' : 'تأكيد الإلغاء'}
                            </Button>
                            <Button
                              type="button"
                              variant="ghost"
                              disabled={updatingId === b.id}
                              onClick={() => setConfirmCancelId(null)}
                            >
                              تراجع
                            </Button>
                          </>
                        ) : (
                          <Button
                            type="button"
                            variant="secondary"
                            disabled={updatingId === b.id}
                            onClick={() => setConfirmCancelId(b.id)}
                          >
                            <XCircleIcon className="h-4 w-4 text-error" aria-hidden="true" />
                            إلغاء الحجز
                          </Button>
                        )}

                        <Button variant="accent" to={`/doctor/case/${b.id}`}>
                          ابدأ الكشف
                        </Button>
                      </div>
                    )}
                  </li>
                ))}
              </ul>

              {bookingsPage && (
                <Pagination
                  page={bookingsPage.page}
                  totalPages={bookingsPage.totalPages}
                  onPageChange={setPage}
                />
              )}
            </>
          )}
        </section>

        <section aria-labelledby="cases-title" className={card}>
          <h2
            id="cases-title"
            className="flex items-center gap-2 text-2xl font-bold text-ink"
          >
            <FileTextIcon className="h-6 w-6 text-primary" aria-hidden="true" />
            سجل الحالات التي تم الكشف عليها
          </h2>

          {examinedBookings.length === 0 ? (
            <p className="mt-4 text-ink-soft">
              لم يتم تسجيل حالات كشف مكتملة بعد. عند الضغط على «تم الكشف» أو تأكيد
              الكشف ستظهر الحالات هنا.
            </p>
          ) : (
            <div className="mt-4 overflow-x-auto">
              <table className="w-full min-w-[640px] text-start">
                <thead>
                  <tr className="border-b border-line text-sm text-ink-soft">
                    <th scope="col" className="py-2 pe-4 text-start font-semibold">
                      الطفل
                    </th>
                    <th scope="col" className="py-2 pe-4 text-start font-semibold">
                      ولي الأمر
                    </th>
                    <th scope="col" className="py-2 pe-4 text-start font-semibold">
                      موعد الكشف
                    </th>
                    <th scope="col" className="py-2 pe-4 text-start font-semibold">
                      الحالة
                    </th>
                    <th scope="col" className="py-2 text-start font-semibold">
                      التفاصيل
                    </th>
                  </tr>
                </thead>

                <tbody>
                  {examinedBookings.map((c) => (
                    <tr key={c.id} className="border-b border-line/60 last:border-0">
                      <td className="py-3 pe-4 font-bold text-ink">
                        {c.childName}
                        <span className="block text-sm font-normal text-ink-soft">
                          {ageText(c.childBirthDate)}
                        </span>
                      </td>

                      <td className="py-3 pe-4 text-ink-soft">
                        {c.parentName}
                        {c.parentPhone && (
                          <span dir="ltr" className="block text-xs">
                            {c.parentPhone}
                          </span>
                        )}
                      </td>

                      <td className="py-3 pe-4 text-ink-soft">
                        {longDate(c.date)} — {c.slot}
                      </td>

                      <td className="py-3 pe-4">
                        <span className="rounded-full bg-success-tint px-3 py-1 text-sm font-bold text-success-ink">
                          تم الكشف
                        </span>
                      </td>

                      <td className="py-3">
                        <Link
                          to={`/doctor/case/${c.id}`}
                          className="text-sm font-bold text-primary hover:underline"
                        >
                          عرض التفاصيل
                        </Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          <p className="mt-4 flex items-center gap-2 text-sm text-ink-soft">
            <UserRoundCheckIcon
              className="h-5 w-5 text-primary"
              aria-hidden="true"
            />
            تُحدَّث الحالات هنا تلقائيًا عند تأكيد الكشف في العيادة.
          </p>
        </section>
      </main>
    </div>
  );
}
