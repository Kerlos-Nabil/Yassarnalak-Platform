import { type ReactNode, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import {
  ArrowRightIcon,
  CalendarClockIcon,
  CheckCircle2Icon,
  MapPinIcon,
  PhoneIcon,
  UserRoundIcon,
  WalletIcon,
  XCircleIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import { bookingsApi } from '../api/bookings';
import { ApiError } from '../api/client';
import type { BookingItem } from '../types/booking';
import { ageText, longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const card = 'rounded-card border border-line bg-surface p-6 shadow-soft md:p-8';

function Shell({ children }: { children: ReactNode }) {
  return (
    <div className="min-h-screen w-full bg-cream" dir="rtl">
      <AccountHeader />
      <main className="mx-auto max-w-[780px] px-6 py-10">
        <Link
          to="/doctor"
          className="inline-flex min-h-[44px] items-center gap-2 font-bold text-primary hover:underline"
        >
          <ArrowRightIcon className="h-5 w-5" aria-hidden="true" />
          العودة لحجوزات العيادة
        </Link>
        {children}
      </main>
    </div>
  );
}

const statusLabel: Record<BookingItem['status'], { text: string; cls: string }> = {
  confirmed: { text: 'مؤكد — بانتظار الكشف', cls: 'bg-primary-light text-primary' },
  examined: { text: 'تم الكشف', cls: 'bg-success-tint text-success-ink' },
  cancelled: { text: 'ملغي', cls: 'bg-error-tint text-error' },
};

export function DiagnosisForm() {
  const { bookingId = '' } = useParams();
  const { user } = useAuth();

  const [booking, setBooking] = useState<BookingItem | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [busyAction, setBusyAction] = useState<'examine' | 'cancel' | null>(null);
  const [confirmCancel, setConfirmCancel] = useState(false);

  useEffect(() => {
    if (!bookingId) {
      setError('معرّف الحجز غير صالح.');
      setLoading(false);
      return;
    }

    let active = true;
    setLoading(true);
    setError('');

    bookingsApi
      .getBookingById(bookingId)
      .then((data) => {
        if (active) setBooking(data);
      })
      .catch((err) => {
        if (!active) return;
        setError(
          err instanceof ApiError
            ? err.message
            : 'الحجز غير موجود أو ليس لديك صلاحية للوصول إليه.'
        );
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [bookingId]);

  if (!user) return null;

  if (loading) {
    return (
      <Shell>
        <div className={`${card} mt-4 space-y-4`}>
          <div className="h-8 w-56 animate-pulse rounded-xl bg-cream" />
          <div className="h-32 animate-pulse rounded-2xl bg-cream" />
          <div className="h-12 w-full animate-pulse rounded-xl bg-cream" />
        </div>
      </Shell>
    );
  }

  if (!booking) {
    return (
      <Shell>
        <section className={`${card} mt-4 space-y-4`}>
          <p role="alert" className="text-xl font-bold text-ink">
            {error || 'الحجز ده مش موجود أو مش تابع لك.'}
          </p>
          <Button to="/doctor" variant="primary">
            العودة إلى حالات العيادة
          </Button>
        </section>
      </Shell>
    );
  }

  const handleExamine = async () => {
    setBusyAction('examine');
    setError('');
    setNotice('');
    setConfirmCancel(false);

    try {
      const updated = await bookingsApi.markExamined(booking.id);
      setBooking(updated);
      setNotice('تم تأكيد إتمام الكشف بنجاح.');
    } catch (err) {
      setError(
        err instanceof ApiError ? err.message : 'تعذر تأكيد الكشف حاليًا.'
      );
    } finally {
      setBusyAction(null);
    }
  };

  const handleCancel = async () => {
    setBusyAction('cancel');
    setError('');
    setNotice('');

    try {
      const updated = await bookingsApi.cancelBooking(booking.id);
      setBooking(updated);
      setConfirmCancel(false);
      setNotice('تم إلغاء الحجز بنجاح.');
    } catch (err) {
      setError(
        err instanceof ApiError ? err.message : 'تعذر إلغاء الحجز حاليًا.'
      );
    } finally {
      setBusyAction(null);
    }
  };

  const badge = statusLabel[booking.status];

  return (
    <Shell>
      <section className={`${card} mt-4 space-y-6`}>
        <div className="flex flex-wrap items-start justify-between gap-3 border-b border-line pb-5">
          <div>
            <h1 className="text-3xl font-bold text-ink">
              تفاصيل الكشف — {booking.childName}
            </h1>
            <p className="mt-1 text-ink-soft">
              {ageText(booking.childBirthDate)}
            </p>
          </div>

          <span className={`rounded-full px-4 py-1.5 text-sm font-bold ${badge.cls}`}>
            {badge.text}
          </span>
        </div>

        {notice && (
          <p
            role="status"
            className="rounded-2xl bg-success-tint px-4 py-3 text-sm font-bold text-success-ink"
          >
            {notice}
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

        <dl className="grid gap-4 sm:grid-cols-2">
          <div className="rounded-2xl bg-cream p-4">
            <dt className="flex items-center gap-1.5 text-xs font-semibold text-ink-soft">
              <CalendarClockIcon className="h-4 w-4 text-primary" aria-hidden="true" />
              موعد الحجز
            </dt>
            <dd className="mt-1 font-bold text-ink">
              {longDate(booking.date)} — {booking.slot}
            </dd>
          </div>

          <div className="rounded-2xl bg-cream p-4">
            <dt className="flex items-center gap-1.5 text-xs font-semibold text-ink-soft">
              <UserRoundIcon className="h-4 w-4 text-primary" aria-hidden="true" />
              ولي الأمر
            </dt>
            <dd className="mt-1 font-bold text-ink">
              {booking.parentName}
              {booking.parentPhone && (
                <span className="mt-1 flex items-center gap-1 text-sm font-normal text-ink-soft">
                  <PhoneIcon className="h-3.5 w-3.5 text-primary" aria-hidden="true" />
                  <a dir="ltr" href={`tel:${booking.parentPhone}`} className="hover:underline">
                    {booking.parentPhone}
                  </a>
                </span>
              )}
            </dd>
          </div>

          <div className="rounded-2xl bg-cream p-4">
            <dt className="flex items-center gap-1.5 text-xs font-semibold text-ink-soft">
              <MapPinIcon className="h-4 w-4 text-primary" aria-hidden="true" />
              العيادة
            </dt>
            <dd className="mt-1 font-bold text-ink">
              {booking.clinicName || 'عيادة خاصة'}
              {booking.clinicAddress && (
                <span className="mt-0.5 block text-sm font-normal text-ink-soft">
                  {booking.clinicAddress}
                </span>
              )}
            </dd>
          </div>

          <div className="rounded-2xl bg-cream p-4">
            <dt className="flex items-center gap-1.5 text-xs font-semibold text-ink-soft">
              <WalletIcon className="h-4 w-4 text-primary" aria-hidden="true" />
              سعر الكشف
            </dt>
            <dd className="mt-1 font-bold text-ink">
              {toArabicDigits(booking.price)} ج.م
            </dd>
          </div>

          {booking.notes && (
            <div className="rounded-2xl bg-cream p-4 sm:col-span-2">
              <dt className="text-xs font-semibold text-ink-soft">ملاحظات ولي الأمر</dt>
              <dd className="mt-1 leading-relaxed text-ink">{booking.notes}</dd>
            </div>
          )}
        </dl>

        {booking.status === 'confirmed' ? (
          <div className="space-y-4 border-t border-line pt-5">
            <div className="flex flex-wrap items-center gap-3">
              <Button
                type="button"
                variant="accent"
                size="lg"
                disabled={busyAction !== null}
                onClick={handleExamine}
              >
                <CheckCircle2Icon className="h-5 w-5" aria-hidden="true" />
                {busyAction === 'examine' ? 'جاري تأكيد الكشف…' : 'تأكيد إتمام الكشف'}
              </Button>

              {!confirmCancel && (
                <Button
                  type="button"
                  variant="secondary"
                  size="lg"
                  disabled={busyAction !== null}
                  onClick={() => setConfirmCancel(true)}
                >
                  <XCircleIcon className="h-5 w-5 text-error" aria-hidden="true" />
                  إلغاء الحجز
                </Button>
              )}
            </div>

            {confirmCancel && (
              <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-error/30 bg-error-tint p-4">
                <p className="text-sm font-bold text-error">
                  هل أنت متأكد من إلغاء هذا الحجز؟ لن يمكن التراجع عن الإلغاء.
                </p>
                <div className="flex flex-wrap gap-2">
                  <Button
                    type="button"
                    variant="primary"
                    disabled={busyAction !== null}
                    onClick={handleCancel}
                  >
                    {busyAction === 'cancel' ? 'جاري الإلغاء…' : 'تأكيد الإلغاء'}
                  </Button>
                  <Button
                    type="button"
                    variant="ghost"
                    disabled={busyAction !== null}
                    onClick={() => setConfirmCancel(false)}
                  >
                    تراجع
                  </Button>
                </div>
              </div>
            )}
          </div>
        ) : (
          <div className="flex flex-wrap items-center justify-between gap-4 border-t border-line pt-5">
            <p className="flex items-center gap-2 font-bold text-ink">
              {booking.status === 'examined' ? (
                <>
                  <CheckCircle2Icon className="h-5 w-5 text-success" aria-hidden="true" />
                  تم تأكيد الكشف على هذه الحالة.
                </>
              ) : (
                <>
                  <XCircleIcon className="h-5 w-5 text-error" aria-hidden="true" />
                  هذا الحجز ملغي
                  {booking.cancelledAt
                    ? ` (${longDate(booking.cancelledAt.slice(0, 10))})`
                    : '.'}
                </>
              )}
            </p>

            <Button to="/doctor" variant="accent">
              العودة لحجوزات العيادة
            </Button>
          </div>
        )}
      </section>
    </Shell>
  );
}
