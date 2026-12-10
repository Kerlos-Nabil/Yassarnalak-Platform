import { useState } from 'react';
import {
  CheckCircle2Icon,
  ClockIcon,
  RefreshCwIcon,
  ShieldCheckIcon,
  XCircleIcon,
} from 'lucide-react';
import { Navigate } from 'react-router-dom';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { homePathFor, useAuth } from '../auth/AuthContext';
import { toArabicDigits } from '../utils/numbers';

const steps = [
  { label: 'تم استلام طلبك', done: true },
  { label: 'مراجعة البيانات من الإدارة', done: false, current: true },
  { label: 'تفعيل الحساب بشارة "موثّق"', done: false },
];

export function PendingReview() {
  const { user, refreshProfile } = useAuth();
  const [checking, setChecking] = useState(false);
  const [checkMessage, setCheckMessage] = useState('');

  if (!user) return null;
  if (user.status === 'approved') return <Navigate to={homePathFor(user)} replace />;

  const isDoctor = user.role === 'doctor';
  const isRejected = user.status === 'rejected';

  const handleRefreshStatus = async () => {
    setChecking(true);
    setCheckMessage('');
    try {
      const updated = await refreshProfile();
      if (updated && updated.status === 'pending') {
        setCheckMessage('طلبك ما زال قيد المراجعة من إدارة المنصة.');
      } else if (updated && updated.status === 'rejected') {
        setCheckMessage('تم رفض الطلب من إدارة المنصة.');
      }
    } catch {
      setCheckMessage('تعذر تحديث حالة الطلب حاليًا. حاول مرة أخرى.');
    } finally {
      setChecking(false);
    }
  };

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[760px] space-y-6 px-6 py-10">
        <section
          aria-labelledby="pending-title"
          className="rounded-card border border-line bg-surface p-6 shadow-soft md:p-10"
        >
          <span
            className={`flex h-16 w-16 items-center justify-center rounded-full ${
              isRejected
                ? 'bg-error-tint text-error'
                : 'bg-warning-tint text-warning-ink'
            }`}
          >
            {isRejected ? (
              <XCircleIcon className="h-8 w-8" aria-hidden="true" />
            ) : (
              <ClockIcon className="h-8 w-8" aria-hidden="true" />
            )}
          </span>

          <h1 id="pending-title" className="mt-5 text-3xl font-bold text-ink">
            {isRejected ? 'لم يتم اعتماد الطلب' : 'طلبك تحت المراجعة'}
          </h1>

          <p className="mt-2 text-ink-soft">
            {isRejected
              ? `أهلًا ${isDoctor ? 'د. ' : ''}${user.name.split(' ')[0]}، تم رفض طلب توثيق حسابك من قبل إدارة المنصة. يمكنك التواصل مع الإدارة لمراجعة السبب.`
              : `أهلًا ${isDoctor ? 'د. ' : ''}${user.name.split(' ')[0]}، فريق الإدارة هيتأكد من بياناتك ويفعّل حسابك من لوحة الإدارة، وبعد الاعتماد هتتفتح لك كل صلاحيات ${isDoctor ? 'الحجوزات والعيادة' : 'المتابعة والتمارين'}.`}
          </p>

          {!isRejected && (
            <ol className="mt-8 space-y-4" aria-label="مراحل الطلب">
              {steps.map((s) => (
                <li
                  key={s.label}
                  className="flex items-center gap-3"
                  aria-current={s.current ? 'step' : undefined}
                >
                  <span
                    className={`flex h-9 w-9 items-center justify-center rounded-full ${
                      s.done
                        ? 'bg-success text-white'
                        : s.current
                          ? 'bg-accent text-ink'
                          : 'border border-line bg-cream text-ink-soft'
                    }`}
                  >
                    {s.done ? (
                      <CheckCircle2Icon className="h-5 w-5" aria-hidden="true" />
                    ) : (
                      <span aria-hidden="true" className="h-2.5 w-2.5 rounded-full bg-current" />
                    )}
                  </span>
                  <span
                    className={`text-lg ${
                      s.current
                        ? 'font-bold text-ink'
                        : s.done
                          ? 'font-semibold text-ink'
                          : 'text-ink-soft'
                    }`}
                  >
                    {s.label}
                  </span>
                </li>
              ))}
            </ol>
          )}

          <div className="mt-8 flex flex-wrap items-center gap-3">
            <Button
              type="button"
              variant="accent"
              onClick={handleRefreshStatus}
              disabled={checking}
            >
              <RefreshCwIcon
                className={`h-4 w-4 ${checking ? 'animate-spin' : ''}`}
                aria-hidden="true"
              />
              {checking ? 'جارٍ التحقق...' : 'تحديث حالة الطلب'}
            </Button>
          </div>

          {checkMessage && (
            <p
              role="status"
              className="mt-4 rounded-2xl bg-cream px-4 py-3 text-sm font-semibold text-ink-soft"
            >
              {checkMessage}
            </p>
          )}
        </section>

        {user.pro && (
          <section
            aria-labelledby="docs-title"
            className="rounded-card border border-line bg-surface p-6 shadow-soft"
          >
            <h2 id="docs-title" className="text-xl font-bold text-ink">
              البيانات المرسلة
            </h2>
            <dl className="mt-4 grid gap-3 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-ink-soft">التخصص</dt>
                <dd className="font-bold text-ink">{user.pro.specialty}</dd>
              </div>
              {user.pro.licenseNo && (
                <div>
                  <dt className="text-sm text-ink-soft">رقم القيد بالنقابة</dt>
                  <dd dir="ltr" className="text-end font-bold text-ink">
                    {user.pro.licenseNo}
                  </dd>
                </div>
              )}
              {user.pro.workplace && (
                <div>
                  <dt className="text-sm text-ink-soft">العيادة / المركز</dt>
                  <dd className="font-bold text-ink">{user.pro.workplace}</dd>
                </div>
              )}
              {user.pro.experienceYears !== undefined && (
                <div>
                  <dt className="text-sm text-ink-soft">سنوات الخبرة</dt>
                  <dd className="font-bold text-ink">
                    {toArabicDigits(user.pro.experienceYears)} سنة
                  </dd>
                </div>
              )}
              {user.pro.price !== undefined && (
                <div>
                  <dt className="text-sm text-ink-soft">سعر الكشف</dt>
                  <dd className="font-bold text-ink">
                    {toArabicDigits(user.pro.price)} ج.م
                  </dd>
                </div>
              )}
              {user.pro.clinicAddress && (
                <div className="sm:col-span-2">
                  <dt className="text-sm text-ink-soft">عنوان العيادة</dt>
                  <dd className="font-bold text-ink">{user.pro.clinicAddress}</dd>
                </div>
              )}
              {user.pro.bio && (
                <div className="sm:col-span-2">
                  <dt className="text-sm text-ink-soft">النبذة التعريفية</dt>
                  <dd className="leading-relaxed text-ink">{user.pro.bio}</dd>
                </div>
              )}
            </dl>
            <p className="mt-5 flex items-start gap-2 text-sm text-ink-soft">
              <ShieldCheckIcon className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
              البيانات بتتشاف بس من فريق المراجعة.
            </p>
          </section>
        )}
      </main>
    </div>
  );
}
