import { useEffect, useState } from 'react';
import { Link, Navigate, useLocation, useParams } from 'react-router-dom';
import {
  ArrowRightIcon,
  AwardIcon,
  BadgeCheckIcon,
  BuildingIcon,
  CalendarCheckIcon,
  CheckCircle2Icon,
  ClockIcon,
  MapPinIcon,
  StarIcon,
  WalletIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { inputClass } from '../components/signup/Field';
import { useAuth } from '../auth/AuthContext';
import { doctorsApi } from '../api/doctors';
import { bookingsApi, childrenApi } from '../api/bookings';
import { ApiError } from '../api/client';
import type {
  BookingItem,
  ChildProfile,
  DoctorAvailabilityDay,
  DoctorDetail,
} from '../types/booking';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const dayNames = ['الأحد', 'الإثنين', 'الثلاثاء', 'الأربعاء', 'الخميس', 'الجمعة', 'السبت'];
const card = 'rounded-card border border-line/70 bg-surface p-7 shadow-xs';

export function DoctorProfile() {
  const { id = '' } = useParams();
  const { user } = useAuth();
  const location = useLocation();

  const [doctor, setDoctor] = useState<DoctorDetail | null>(null);
  const [days, setDays] = useState<DoctorAvailabilityDay[]>([]);
  const [children, setChildren] = useState<ChildProfile[]>([]);
  const [selectedChildId, setSelectedChildId] = useState('');
  const [date, setDate] = useState('');
  const [slot, setSlot] = useState('');
  const [notes, setNotes] = useState('');

  const [loading, setLoading] = useState(true);
  const [notFound, setNotFound] = useState(false);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [booked, setBooked] = useState<BookingItem | null>(null);

  const isParent = user?.role === 'parent';

  useEffect(() => {
    let active = true;
    setLoading(true);
    setNotFound(false);
    setError('');

    Promise.all([
      doctorsApi.getDoctorById(id),
      doctorsApi.getAvailability(id, 7),
    ])
      .then(([doc, avail]) => {
        if (!active) return;
        setDoctor(doc);
        setDays(avail);
      })
      .catch((err) => {
        if (!active) return;
        if (err instanceof ApiError && err.status === 404) {
          setNotFound(true);
        } else {
          setError(err instanceof ApiError ? err.message : 'تعذر تحميل بيانات الدكتور.');
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [id]);

  useEffect(() => {
    if (!isParent) return;
    let active = true;
    childrenApi
      .getMyChildren()
      .then((list) => {
        if (!active) return;
        setChildren(list);
        if (list.length > 0) {
          setSelectedChildId(list[0].id);
        }
      })
      .catch(() => {
        /* handled cleanly by empty children state */
      });
    return () => {
      active = false;
    };
  }, [isParent]);

  useEffect(() => {
    if (location.hash === '#book') {
      document.getElementById('book')?.scrollIntoView();
    }
  }, [location.hash, doctor]);

  if (user?.role === 'child') {
    return <Navigate to="/child" replace />;
  }

  if (loading) {
    return (
      <div className="min-h-screen bg-cream" dir="rtl">
        <AccountHeader />
        <main className="mx-auto max-w-[1140px] px-6 py-12">
          <div className="h-64 animate-pulse rounded-card border border-line bg-surface" />
        </main>
      </div>
    );
  }

  if (notFound || !doctor) {
    return (
      <div className="min-h-screen bg-cream" dir="rtl">
        <AccountHeader />
        <main className="mx-auto max-w-[600px] px-6 py-20 text-center">
          <h1 className="text-3xl font-bold text-ink tracking-tight">مش لاقيين الدكتور ده</h1>
          <Button to="/doctors" className="mt-6">رجوع للأطباء</Button>
        </main>
      </div>
    );
  }

  const day = days.find((d) => d.date === date);

  const confirm = async () => {
    if (!user || !selectedChildId || !date || !slot) return;
    setSubmitting(true);
    setError('');
    try {
      const created = await bookingsApi.createBooking({
        childId: selectedChildId,
        doctorId: doctor.id,
        date,
        slot,
        notes: notes.trim() || null,
      });
      setBooked(created);
      const updatedAvail = await doctorsApi.getAvailability(doctor.id, 7);
      setDays(updatedAvail);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تأكيد الحجز.');
      if (err instanceof ApiError && err.status === 409) {
        setSlot('');
        doctorsApi.getAvailability(doctor.id, 7).then(setDays).catch(() => undefined);
      }
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen w-full bg-cream" dir="rtl">
      <AccountHeader />
      <main className="mx-auto max-w-[1140px] px-6 py-12">
        <Link to="/doctors" className="inline-flex min-h-[44px] items-center gap-2 text-sm font-bold text-primary transition-colors hover:text-primary/80">
          <ArrowRightIcon className="h-4 w-4" aria-hidden="true" />
          <span>كل الأطباء</span>
        </Link>

        <div className="mt-6 grid gap-8 lg:grid-cols-[1.4fr_1fr]">
          <div className="space-y-6">
            <section className={card} aria-labelledby="doc-name">
              <div className="flex flex-wrap items-start gap-5">
                <span aria-hidden="true" className="flex h-24 w-24 shrink-0 items-center justify-center rounded-3xl bg-primary-light text-4xl font-bold text-primary shadow-xs">
                  {doctor.name.replace('د. ', '').charAt(0)}
                </span>
                <div className="min-w-0 flex-1">
                  <h1 id="doc-name" className="text-2xl sm:text-3xl font-bold text-ink tracking-tight">{doctor.name}</h1>
                  <p className="mt-0.5 text-base sm:text-lg text-ink-soft">{doctor.specialty}</p>
                  <div className="mt-3 flex flex-wrap items-center gap-2.5">
                    <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-3 py-1 text-xs sm:text-sm font-bold text-success-ink">
                      <BadgeCheckIcon className="h-4 w-4 text-success" aria-hidden="true" />
                      <span>موثّق من المنصة</span>
                    </span>
                    {doctor.avgRating !== null && doctor.avgRating !== undefined && (
                      <span className="inline-flex items-center gap-1 rounded-full bg-warning-tint px-3 py-1 text-xs sm:text-sm font-bold text-warning-ink">
                        <StarIcon className="h-4 w-4 fill-current" aria-hidden="true" />
                        <span>{toArabicDigits(doctor.avgRating)}</span>
                      </span>
                    )}
                  </div>
                </div>
              </div>
            </section>

            <section className={card} aria-labelledby="about">
              <h2 id="about" className="text-xl sm:text-2xl font-bold text-ink tracking-tight">نبذة</h2>
              <p className="mt-3 text-base leading-relaxed text-ink-soft">
                {doctor.bio || 'لم يضف الدكتور نبذة تعريفية بعد.'}
              </p>
              {doctor.experienceYears !== null && doctor.experienceYears !== undefined && (
                <p className="mt-4 flex items-center gap-2.5 text-base font-semibold text-ink">
                  <AwardIcon className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                  <span>خبرة {toArabicDigits(doctor.experienceYears)} سنة</span>
                </p>
              )}
              {doctor.licenseNo && (
                <p className="mt-3 flex items-center gap-2.5 text-sm text-ink-soft">
                  <CheckCircle2Icon className="h-5 w-5 shrink-0 text-success" aria-hidden="true" />
                  <span>رقم القيد بالنقابة: {doctor.licenseNo}</span>
                </p>
              )}
            </section>

            <section className={card} aria-labelledby="clinic">
              <h2 id="clinic" className="text-xl sm:text-2xl font-bold text-ink tracking-tight">العيادة والمواعيد</h2>
              <dl className="mt-5 space-y-3.5 text-base text-ink-soft">
                <div className="flex items-start gap-3">
                  <BuildingIcon className="mt-1 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                  <div><dt className="sr-only">العيادة</dt><dd className="font-bold text-ink">{doctor.clinicName || doctor.workplace || 'عيادة خاصة'}</dd></div>
                </div>
                <div className="flex items-start gap-3">
                  <MapPinIcon className="mt-1 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                  <div>
                    <dt className="sr-only">العنوان</dt>
                    <dd className="leading-relaxed">
                      {[doctor.clinicAddress, doctor.area, doctor.governorate].filter(Boolean).join('، ') || 'غير محدد'}
                    </dd>
                  </div>
                </div>
                <div className="flex items-start gap-3">
                  <WalletIcon className="mt-1 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                  <div>
                    <dt className="sr-only">سعر الكشف</dt>
                    <dd className="font-semibold text-ink">
                      {doctor.price > 0 ? `سعر الكشف ${toArabicDigits(doctor.price)} ج.م` : 'سعر الكشف عند التواصل'}
                    </dd>
                  </div>
                </div>
                <div className="flex items-start gap-3">
                  <ClockIcon className="mt-1 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
                  <div>
                    <dt className="sr-only">أيام العمل</dt>
                    <dd className="leading-relaxed">
                      {doctor.workDays.length > 0
                        ? doctor.workDays.map((d) => dayNames[d]).join('، ')
                        : 'لم تُحدد أيام عمل بعد'}
                      {doctor.slots.length > 0
                        ? ` — من ${doctor.slots[0]} إلى ${doctor.slots[doctor.slots.length - 1]}`
                        : ''}
                    </dd>
                  </div>
                </div>
              </dl>
            </section>
          </div>

          <aside id="book" aria-labelledby="book-title" className="lg:sticky lg:top-28 lg:self-start">
            <div className={card}>
              <h2 id="book-title" className="flex items-center gap-2.5 text-xl sm:text-2xl font-bold text-ink tracking-tight">
                <CalendarCheckIcon className="h-6 w-6 text-primary" aria-hidden="true" />
                <span>احجز كشف</span>
              </h2>

              {booked ? (
                <div className="mt-6 space-y-3 text-center">
                  <span className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-success-tint text-success-ink shadow-xs">
                    <CheckCircle2Icon className="h-9 w-9" aria-hidden="true" />
                  </span>
                  <p className="text-xl font-bold text-ink">تم تأكيد الحجز</p>
                  <p className="text-base font-semibold text-ink-soft">{longDate(booked.date)} — {booked.slot}</p>
                  <p className="text-sm text-ink-soft">للطفل: {booked.childName}</p>
                  <p className="text-sm text-ink-soft">{booked.clinicName || doctor.clinicName}، {doctor.area}</p>
                  <Button to="/profile" variant="accent" className="mt-6 shadow-xs">شوف حجوزاتي</Button>
                </div>
              ) : !user ? (
                <div className="mt-5 space-y-4">
                  <p className="text-base text-ink-soft">سجّل دخولك كولي أمر عشان تحجز.</p>
                  <div className="flex gap-3">
                    <Button to="/login" variant="accent">تسجيل الدخول</Button>
                    <Button to="/signup" variant="secondary">حساب جديد</Button>
                  </div>
                </div>
              ) : !isParent ? (
                <p className="mt-5 text-base text-ink-soft">الحجز متاح لحسابات أولياء الأمور فقط.</p>
              ) : children.length === 0 ? (
                <div className="mt-5 space-y-4">
                  <p className="text-base text-ink-soft">أضف بيانات طفلك أولًا من بروفايلك لتتمكن من حجز كشف.</p>
                  <Button to="/profile" variant="accent">إضافة طفل من بروفايلي</Button>
                </div>
              ) : doctor.slots.length === 0 || days.length === 0 ? (
                <p className="mt-5 text-base text-ink-soft">مفيش مواعيد متاحة حاليًا.</p>
              ) : (
                <>
                  <div className="mt-4">
                    <label htmlFor="book-child" className="mb-1.5 block text-sm font-bold text-ink">اختار الطفل</label>
                    <select
                      id="book-child"
                      className={inputClass}
                      value={selectedChildId}
                      onChange={(e) => {
                        setSelectedChildId(e.target.value);
                        setError('');
                      }}
                    >
                      {children.map((c) => (
                        <option key={c.id} value={c.id}>
                          {c.name} ({c.ageText})
                        </option>
                      ))}
                    </select>
                  </div>

                  <fieldset className="mt-6">
                    <legend className="mb-2.5 text-sm font-bold text-ink">اختار اليوم</legend>
                    <div className="flex flex-wrap gap-2" role="radiogroup" aria-label="اليوم">
                      {days.map((d) => (
                        <button
                          key={d.date}
                          type="button"
                          role="radio"
                          aria-checked={date === d.date}
                          onClick={() => {
                            setDate(d.date);
                            setSlot('');
                            setError('');
                          }}
                          className={`min-h-[44px] rounded-full border-2 px-4 text-sm font-bold transition-all duration-200 ${
                            date === d.date
                              ? 'border-primary bg-primary text-white shadow-xs'
                              : 'border-line/80 bg-surface text-ink hover:border-primary/60'
                          }`}
                        >
                          {longDate(d.date)}
                        </button>
                      ))}
                    </div>
                  </fieldset>

                  {day && (
                    <fieldset className="mt-6">
                      <legend className="mb-2.5 text-sm font-bold text-ink">اختار الميعاد</legend>
                      <div className="flex flex-wrap gap-2" role="radiogroup" aria-label="الميعاد">
                        {day.slots.map((s) => (
                          <button
                            key={s.time}
                            type="button"
                            role="radio"
                            aria-checked={slot === s.time}
                            disabled={s.taken}
                            onClick={() => {
                              setSlot(s.time);
                              setError('');
                            }}
                            className={`min-h-[44px] rounded-full border-2 px-4 text-sm font-bold transition-all duration-200 disabled:cursor-not-allowed disabled:border-line/40 disabled:bg-cream/60 disabled:text-ink-soft/50 disabled:line-through ${
                              slot === s.time
                                ? 'border-accent bg-accent text-ink shadow-xs'
                                : 'border-line/80 bg-surface text-ink hover:border-accent/60'
                            }`}
                          >
                            <span>{s.time}</span>
                            {s.taken && <span className="sr-only"> (محجوز)</span>}
                          </button>
                        ))}
                      </div>
                    </fieldset>
                  )}

                  <div className="mt-5">
                    <label htmlFor="book-notes" className="mb-1.5 block text-sm font-bold text-ink">ملاحظات للطبيب (اختياري)</label>
                    <textarea
                      id="book-notes"
                      className={`${inputClass} min-h-[84px] py-2.5`}
                      value={notes}
                      onChange={(e) => setNotes(e.target.value)}
                      placeholder="سبب الكشف أو أي ملاحظة تهم الدكتور..."
                    />
                  </div>

                  {error && (
                    <p role="alert" className="mt-5 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
                      {error}
                    </p>
                  )}

                  <Button
                    variant="accent"
                    size="lg"
                    fullWidth
                    className="mt-6 shadow-xs"
                    onClick={confirm}
                    disabled={submitting || !selectedChildId || !date || !slot}
                  >
                    {submitting ? 'جاري تأكيد الحجز…' : 'تأكيد الحجز'}
                  </Button>
                  <p className="mt-4 text-center text-xs sm:text-sm leading-relaxed text-ink-soft">
                    الدفع في العيادة. تقدر تلغي الحجز من بروفايلك.
                  </p>
                </>
              )}
            </div>
          </aside>
        </div>
      </main>
    </div>
  );
}
