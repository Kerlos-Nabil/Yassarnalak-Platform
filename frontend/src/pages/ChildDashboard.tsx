import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  AwardIcon,
  BookOpenCheckIcon,
  CheckCircle2Icon,
  CrownIcon,
  FlameIcon,
  PlayCircleIcon,
  RefreshCwIcon,
  SparklesIcon,
  StarIcon,
  TrophyIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import {
  assignmentsApi,
  leaderboardApi,
  type ChildAssignmentItem,
  type LeaderboardResponse,
} from '../api/leaderboard';
import { ApiError } from '../api/client';
import { mascotName, mascotUrl } from '../data/exercise';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const levelLabels: Record<string, { label: string; cls: string }> = {
  easy: { label: 'سهل', cls: 'bg-success-tint text-success-ink' },
  medium: { label: 'متوسط', cls: 'bg-warning-tint text-warning-ink' },
  hard: { label: 'صعب', cls: 'bg-error-tint text-error' },
};

export function ChildDashboard() {
  const { user, refreshProfile } = useAuth();
  const [assignments, setAssignments] = useState<ChildAssignmentItem[]>([]);
  const [leaderboard, setLeaderboard] = useState<LeaderboardResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadChildData = useCallback(async () => {
    if (!user?.id) return;
    setLoading(true);
    setError('');

    try {
      const [list, lb] = await Promise.all([
        assignmentsApi.getForChild(user.id),
        leaderboardApi.getLeaderboard(20),
      ]);
      setAssignments(list);
      setLeaderboard(lb);
      await refreshProfile().catch(() => null);
    } catch (err) {
      setError(
        err instanceof ApiError
          ? err.message
          : 'تعذر تحميل بياناتك الآن. حاول مرة أخرى.'
      );
    } finally {
      setLoading(false);
    }
  }, [user?.id, refreshProfile]);

  useEffect(() => {
    void loadChildData();
  }, [loadChildData]);

  if (!user) return null;

  const firstName = user.name.trim().split(' ')[0] || 'بطل';
  const myEntry = leaderboard?.myChildren?.[0] ?? null;
  const points = myEntry?.points ?? user.childAccount?.points ?? 0;
  const currentStreak = myEntry?.currentStreak ?? user.childAccount?.currentStreak ?? 0;
  const longestStreak = myEntry?.longestStreak ?? user.childAccount?.longestStreak ?? 0;
  const rank = myEntry?.rank ?? null;
  const totalRanked = leaderboard?.totalRankedChildren ?? 0;

  const pendingAssignments = assignments.filter((a) => a.status !== 'completed');
  const completedAssignments = assignments.filter((a) => a.status === 'completed');

  return (
    <div dir="rtl" lang="ar" className="min-h-screen w-full bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-[1100px] space-y-8 px-6 py-8 md:py-10">
        {/* Hero Banner */}
        <section className="rounded-[32px] border border-line bg-gradient-to-l from-[#FFF8E1] via-surface to-[#EAF6F2] p-6 shadow-card md:p-8">
          <div className="flex flex-wrap items-center justify-between gap-6">
            <div className="flex items-center gap-4">
              <img
                src={mascotUrl}
                alt={`${mascotName} ترحّب بك`}
                className="h-20 w-20 shrink-0 rounded-full object-cover ring-4 ring-white shadow-soft"
              />
              <div>
                <div className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun px-3 py-0.5 text-xs font-extrabold text-ink">
                  <SparklesIcon className="h-3.5 w-3.5" aria-hidden="true" />
                  <span>بطل القراءة</span>
                </div>
                <h1 className="mt-2 text-3xl font-extrabold text-ink md:text-4xl">
                  أهلًا يا {firstName}!
                </h1>
                <p className="mt-1 text-base text-ink-soft">
                  {pendingAssignments.length > 0
                    ? `لديك ${toArabicDigits(pendingAssignments.length)} تمارين ممتعة بانتظارك اليوم. كل تمرين يمنحك +٣ نقاط!`
                    : 'أحسنت! أنجزت كل تمارينك الحالية. يمكنك مراجعة تمارينك أو لعب تمرين تدريبي.'}
                </p>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-3">
              <Button
                type="button"
                variant="secondary"
                onClick={loadChildData}
                disabled={loading}
              >
                <RefreshCwIcon
                  className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`}
                  aria-hidden="true"
                />
                تحديث
              </Button>
              <Button to="/child/exercises" variant="accent">
                <BookOpenCheckIcon className="h-4 w-4" aria-hidden="true" />
                عرض كل التمارين ({toArabicDigits(assignments.length)})
              </Button>
            </div>
          </div>

          {/* Stats Cards */}
          <div className="mt-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="flex items-center gap-2 text-xs font-bold text-ink-soft">
                <TrophyIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                ترتيبك الحالي
              </p>
              <p className="mt-1.5 text-3xl font-extrabold text-primary">
                {rank ? `#${toArabicDigits(rank)}` : '—'}
              </p>
              <p className="text-xs text-ink-soft">
                {totalRanked > 0
                  ? `من أصل ${toArabicDigits(totalRanked)} بطل`
                  : 'أكمل تمرينًا لتظهر في الترتيب'}
              </p>
            </div>

            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="flex items-center gap-2 text-xs font-bold text-ink-soft">
                <StarIcon className="h-4 w-4 fill-kid-sun text-[#E59E1B]" aria-hidden="true" />
                مجموع نقاطك
              </p>
              <p className="mt-1.5 text-3xl font-extrabold text-ink">
                {toArabicDigits(points)}
              </p>
              <p className="text-xs text-ink-soft">نقطة (+٣ لكل تمرين)</p>
            </div>

            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="flex items-center gap-2 text-xs font-bold text-ink-soft">
                <FlameIcon className="h-4 w-4 fill-[#F97316] text-[#EA580C]" aria-hidden="true" />
                سلسلتك اليومية
              </p>
              <p className="mt-1.5 text-3xl font-extrabold text-[#C2410C]">
                {toArabicDigits(currentStreak)} يوم
              </p>
              <p className="text-xs text-ink-soft">
                أطول سلسلة: {toArabicDigits(longestStreak)} يوم
              </p>
            </div>

            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="flex items-center gap-2 text-xs font-bold text-ink-soft">
                <BookOpenCheckIcon className="h-4 w-4 text-success-ink" aria-hidden="true" />
                التمارين المنجزة
              </p>
              <p className="mt-1.5 text-3xl font-extrabold text-ink">
                {toArabicDigits(completedAssignments.length)}
              </p>
              <p className="text-xs text-ink-soft">
                متبقي {toArabicDigits(pendingAssignments.length)} تمرين
              </p>
            </div>
          </div>
        </section>

        {error && (
          <p role="alert" className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        <div className="grid gap-6 lg:grid-cols-[1.5fr_0.9fr]">
          {/* Assigned Exercises */}
          <section
            aria-labelledby="child-tasks-title"
            className="rounded-card border border-line bg-surface p-6 shadow-soft"
          >
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2
                  id="child-tasks-title"
                  className="flex items-center gap-2 text-2xl font-extrabold text-ink"
                >
                  <PlayCircleIcon className="h-6 w-6 text-primary" aria-hidden="true" />
                  تماريني من الأخصائي
                </h2>
                <p className="mt-0.5 text-sm text-ink-soft">
                  اختر تمرينًا وابدأ الاستماع والإجابة لتحصل على ٣ نقاط جديدة.
                </p>
              </div>
              <div className="flex flex-wrap items-center gap-2">
                <Button to="/child/exercises" variant="secondary">
                  عرض الكل ({toArabicDigits(assignments.length)})
                </Button>
                <Button to="/exercise" variant="secondary">
                  تمرين تدريبي سريع
                </Button>
              </div>
            </div>

            {loading ? (
              <div className="mt-5 space-y-3">
                {[0, 1, 2].map((n) => (
                  <div key={n} className="h-24 animate-pulse rounded-2xl bg-cream" />
                ))}
              </div>
            ) : pendingAssignments.length === 0 ? (
              <div className="mt-5 rounded-2xl border border-dashed border-line bg-cream/60 p-8 text-center">
                <AwardIcon className="mx-auto h-12 w-12 text-primary" aria-hidden="true" />
                <p className="mt-3 text-xl font-bold text-ink">
                  أنهيت كل التمارين المكلّفة لك الآن!
                </p>
                <p className="mt-1 text-sm text-ink-soft">
                  عندما يرسل لك الأخصائي تمارين جديدة ستظهر هنا مباشرة. يمكنك التدرب الآن
                  عبر التمرين التدريبي السريع.
                </p>
                <Button to="/exercise" variant="accent" className="mt-4">
                  <PlayCircleIcon className="h-4 w-4" aria-hidden="true" />
                  ابدأ التمرين التدريبي
                </Button>
              </div>
            ) : (
              <ul className="mt-5 space-y-3">
                {pendingAssignments.map((task) => {
                  const lvl = task.level ? levelLabels[task.level.toLowerCase()] : null;
                  return (
                    <li
                      key={task.assignmentId}
                      className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border-2 border-line bg-cream/60 p-4 transition-colors hover:border-primary/50"
                    >
                      <div className="space-y-1.5">
                        <div className="flex flex-wrap items-center gap-2">
                          <h3 className="text-lg font-extrabold text-ink">
                            {task.title}
                          </h3>
                          {lvl && (
                            <span className={`rounded-full px-2.5 py-0.5 text-xs font-bold ${lvl.cls}`}>
                              {lvl.label}
                            </span>
                          )}
                          <span className="rounded-full bg-kid-sun/70 px-2.5 py-0.5 text-xs font-extrabold text-ink">
                            +٣ نقاط
                          </span>
                        </div>
                        <p className="text-xs text-ink-soft">
                          تاريخ التكليف: {longDate(task.assignedAt.slice(0, 10))}
                          {typeof task.questionCount === 'number' && task.questionCount > 0
                            ? ` · ${toArabicDigits(task.questionCount)} أسئلة`
                            : ''}
                        </p>
                      </div>

                      <Button
                        to={`/exercise?assignmentId=${encodeURIComponent(task.assignmentId)}`}
                        variant="accent"
                        size="lg"
                      >
                        <PlayCircleIcon className="h-5 w-5" aria-hidden="true" />
                        ابدأ التمرين
                      </Button>
                    </li>
                  );
                })}
              </ul>
            )}

            {completedAssignments.length > 0 && (
              <div className="mt-7 border-t border-line pt-5">
                <h3 className="flex items-center gap-2 text-lg font-bold text-ink">
                  <CheckCircle2Icon className="h-5 w-5 text-success" aria-hidden="true" />
                  تمارين أنجزتها ({toArabicDigits(completedAssignments.length)})
                </h3>
                <ul className="mt-3 space-y-2">
                  {completedAssignments.map((task) => (
                    <li
                      key={task.assignmentId}
                      className="flex flex-wrap items-center justify-between gap-2 rounded-2xl bg-cream px-4 py-3 text-sm"
                    >
                      <div>
                        <span className="font-bold text-ink">{task.title}</span>
                        {task.completedAt && (
                          <span className="ms-2 text-xs text-ink-soft">
                            ({longDate(task.completedAt.slice(0, 10))})
                          </span>
                        )}
                      </div>
                      <div className="flex items-center gap-2">
                        <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-3 py-1 text-xs font-bold text-success-ink">
                          <CheckCircle2Icon className="h-3.5 w-3.5" aria-hidden="true" />
                          مكتمل (+٣ نقاط)
                        </span>
                        <Link
                          to={`/exercise?assignmentId=${encodeURIComponent(task.assignmentId)}`}
                          className="rounded-full border border-line bg-white px-3 py-1 text-xs font-bold text-primary hover:bg-primary-light"
                        >
                          إعادة
                        </Link>
                      </div>
                    </li>
                  ))}
                </ul>
              </div>
            )}
          </section>

          {/* Mini Top 3 Champions Card */}
          <aside className="rounded-card border border-line bg-surface p-6 shadow-soft space-y-5 h-fit">
            <div className="flex items-center justify-between gap-2">
              <h2 className="flex items-center gap-2 text-xl font-extrabold text-ink">
                <CrownIcon className="h-5 w-5 text-[#E59E1B]" aria-hidden="true" />
                أبطال الصدارة
              </h2>
              <Link
                to="/leaderboard"
                className="text-sm font-bold text-primary hover:underline"
              >
                عرض الكل
              </Link>
            </div>

            {leaderboard && leaderboard.topThree.length > 0 ? (
              <ul className="space-y-3">
                {leaderboard.topThree.map((entry) => (
                  <li
                    key={entry.childId}
                    className={`flex items-center justify-between gap-3 rounded-2xl border p-3.5 ${
                      entry.isMine
                        ? 'border-primary bg-primary-light/40'
                        : 'border-line bg-cream/60'
                    }`}
                  >
                    <div className="flex items-center gap-3 min-w-0">
                      <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-kid-sun text-sm font-extrabold text-ink">
                        #{toArabicDigits(entry.rank)}
                      </span>
                      <div className="min-w-0">
                        <p className="truncate font-bold text-ink">
                          {entry.displayName}
                          {entry.isMine ? ' (أنت)' : ''}
                        </p>
                        <p className="text-xs text-ink-soft">
                          سلسلة {toArabicDigits(entry.currentStreak)} يوم
                        </p>
                      </div>
                    </div>
                    <span className="shrink-0 rounded-full bg-white px-3 py-1 text-xs font-extrabold text-ink shadow-xs">
                      {toArabicDigits(entry.points)} نقطة
                    </span>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="text-sm text-ink-soft">
                أكمل أول تمرين لك لتبدأ المنافسة على المراكز الأولى!
              </p>
            )}

            <Button to="/leaderboard" variant="primary" fullWidth>
              <TrophyIcon className="h-4 w-4" aria-hidden="true" />
              شاهد ترتيب أعلى ٢٠ بطل
            </Button>
          </aside>
        </div>
      </main>
    </div>
  );
}
