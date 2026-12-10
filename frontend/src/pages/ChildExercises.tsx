import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  BookOpenCheckIcon,
  CheckCircle2Icon,
  ClockIcon,
  PlayCircleIcon,
  RefreshCwIcon,
  RotateCcwIcon,
  SearchIcon,
  SparklesIcon,
  StarIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import {
  assignmentsApi,
  type ChildAssignmentItem,
} from '../api/leaderboard';
import { ApiError } from '../api/client';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

type StatusFilter = 'all' | 'assigned' | 'completed';

const levelLabels: Record<string, { label: string; cls: string }> = {
  easy: { label: 'سهل', cls: 'bg-success-tint text-success-ink' },
  medium: { label: 'متوسط', cls: 'bg-warning-tint text-warning-ink' },
  hard: { label: 'صعب', cls: 'bg-error-tint text-error' },
};

const skillLabels: Record<string, string> = {
  reading: 'القراءة والوعي الصوتي',
  spelling: 'الإملاء والتهجئة',
};

export function ChildExercises() {
  const { user } = useAuth();
  const [assignments, setAssignments] = useState<ChildAssignmentItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [statusFilter, setStatusFilter] = useState<StatusFilter>('all');
  const [levelFilter, setLevelFilter] = useState<string>('all');
  const [search, setSearch] = useState('');

  const loadAssignments = useCallback(async () => {
    if (!user?.id) return;
    setLoading(true);
    setError('');
    try {
      const list = await assignmentsApi.getForChild(user.id);
      setAssignments(list);
    } catch (err) {
      setError(
        err instanceof ApiError
          ? err.message
          : 'تعذر تحميل قائمة التمارين المكلّفة الآن.'
      );
    } finally {
      setLoading(false);
    }
  }, [user?.id]);

  useEffect(() => {
    void loadAssignments();
  }, [loadAssignments]);

  const pendingCount = useMemo(
    () => assignments.filter((a) => a.status !== 'completed').length,
    [assignments]
  );
  const completedCount = assignments.length - pendingCount;
  const completionPct =
    assignments.length > 0
      ? Math.round((completedCount / assignments.length) * 100)
      : 0;

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase();
    return assignments.filter((item) => {
      if (statusFilter === 'assigned' && item.status === 'completed') {
        return false;
      }
      if (statusFilter === 'completed' && item.status !== 'completed') {
        return false;
      }
      if (
        levelFilter !== 'all' &&
        (item.level ?? '').toLowerCase() !== levelFilter
      ) {
        return false;
      }
      if (term && !item.title.toLowerCase().includes(term)) {
        return false;
      }
      return true;
    });
  }, [assignments, statusFilter, levelFilter, search]);

  if (!user) return null;

  return (
    <div dir="rtl" lang="ar" className="min-h-screen w-full bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-[1100px] space-y-6 px-6 py-8 md:py-10">
        <section className="rounded-[32px] border border-line bg-gradient-to-l from-[#FFF8E1] via-surface to-[#EAF6F2] p-6 shadow-card md:p-8">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div>
              <div className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun px-3 py-0.5 text-xs font-extrabold text-ink">
                <SparklesIcon className="h-3.5 w-3.5" aria-hidden="true" />
                <span>خطة التدريب الخاصة بك</span>
              </div>
              <h1 className="mt-2 text-3xl font-extrabold text-ink">
                جميع تماريني المكلّفة
              </h1>
              <p className="mt-1 text-base text-ink-soft">
                هنا تجد كل التمارين التي أرسلها لك الأخصائي، ويمكنك حلها بالترتيب أو
                إعادة التدرب عليها.
              </p>
            </div>

            <div className="flex flex-wrap items-center gap-3">
              <Button
                type="button"
                variant="secondary"
                onClick={loadAssignments}
                disabled={loading}
              >
                <RefreshCwIcon
                  className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`}
                  aria-hidden="true"
                />
                تحديث القائمة
              </Button>
              <Button to="/exercise" variant="accent">
                <PlayCircleIcon className="h-4 w-4" aria-hidden="true" />
                تمرين تدريبي سريع
              </Button>
            </div>
          </div>

          <div className="mt-6 grid gap-4 sm:grid-cols-3">
            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="text-xs font-bold text-ink-soft">إجمالي التمارين</p>
              <p className="mt-1 text-2xl font-extrabold text-ink">
                {toArabicDigits(assignments.length)} تمرين
              </p>
            </div>
            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="text-xs font-bold text-ink-soft">بانتظار الحل</p>
              <p className="mt-1 text-2xl font-extrabold text-primary">
                {toArabicDigits(pendingCount)} تمرين
              </p>
            </div>
            <div className="rounded-2xl border border-line/70 bg-white/90 p-4 shadow-xs">
              <p className="text-xs font-bold text-ink-soft">تم إنجازها</p>
              <p className="mt-1 text-2xl font-extrabold text-success-ink">
                {toArabicDigits(completedCount)} تمرين
              </p>
            </div>
          </div>

          {assignments.length > 0 && (
            <div className="mt-5">
              <div className="mb-1.5 flex items-center justify-between text-xs font-bold text-ink-soft">
                <span>نسبة إنجاز التمارين المكلّفة</span>
                <span>
                  {toArabicDigits(completedCount)} من{' '}
                  {toArabicDigits(assignments.length)} ({toArabicDigits(completionPct)}٪)
                </span>
              </div>
              <div className="h-3 w-full overflow-hidden rounded-full bg-white/90 ring-1 ring-line/60">
                <div
                  className="h-full rounded-full bg-primary transition-all duration-300"
                  style={{ width: `${completionPct}%` }}
                />
              </div>
            </div>
          )}
        </section>

        {error && (
          <p
            role="alert"
            className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error"
          >
            {error}
          </p>
        )}

        <section className="rounded-card border border-line bg-surface p-6 shadow-soft space-y-5">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div className="flex flex-wrap gap-2">
              {(
                [
                  { id: 'all', label: `الكل (${toArabicDigits(assignments.length)})` },
                  { id: 'assigned', label: `قيد التنفيذ (${toArabicDigits(pendingCount)})` },
                  { id: 'completed', label: `مكتملة (${toArabicDigits(completedCount)})` },
                ] as const
              ).map((tab) => (
                <button
                  key={tab.id}
                  type="button"
                  onClick={() => setStatusFilter(tab.id)}
                  className={`min-h-[42px] rounded-full px-4 text-sm font-bold transition-colors ${
                    statusFilter === tab.id
                      ? 'bg-primary text-white'
                      : 'border border-line bg-cream text-ink hover:bg-primary-light hover:text-primary'
                  }`}
                >
                  {tab.label}
                </button>
              ))}
            </div>

            <div className="flex flex-wrap items-center gap-3">
              <select
                aria-label="تصفية حسب المستوى"
                value={levelFilter}
                onChange={(e) => setLevelFilter(e.target.value)}
                className="h-11 rounded-xl border border-line bg-white px-3 text-sm font-semibold text-ink focus:border-primary focus:outline-none"
              >
                <option value="all">كل المستويات</option>
                <option value="easy">سهل</option>
                <option value="medium">متوسط</option>
                <option value="hard">صعب</option>
              </select>

              <div className="relative">
                <SearchIcon
                  className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-ink-soft"
                  aria-hidden="true"
                />
                <input
                  type="search"
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                  placeholder="ابحث باسم التمرين..."
                  className="h-11 w-56 rounded-xl border border-line bg-white pe-3 ps-9 text-sm text-ink placeholder:text-ink-soft/70 focus:border-primary focus:outline-none"
                />
              </div>
            </div>
          </div>

          {loading ? (
            <div className="space-y-3">
              {[0, 1, 2, 3].map((n) => (
                <div key={n} className="h-24 animate-pulse rounded-2xl bg-cream" />
              ))}
            </div>
          ) : filtered.length === 0 ? (
            <div className="rounded-2xl border border-dashed border-line bg-cream/60 p-10 text-center">
              <BookOpenCheckIcon
                className="mx-auto h-12 w-12 text-primary"
                aria-hidden="true"
              />
              <p className="mt-3 text-xl font-bold text-ink">
                {assignments.length === 0
                  ? 'لا توجد تمارين مكلّفة لك بعد.'
                  : 'لا توجد تمارين مطابقة للبحث أو التصفية الحالية.'}
              </p>
              <p className="mt-1 text-sm text-ink-soft">
                {assignments.length === 0
                  ? 'عندما يضيف لك الأخصائي تمارين ستظهر هنا مباشرة.'
                  : 'جرّب اختيار "الكل" أو مسح عبارة البحث.'}
              </p>
              {assignments.length > 0 && (
                <Button
                  type="button"
                  variant="secondary"
                  className="mt-4"
                  onClick={() => {
                    setStatusFilter('all');
                    setLevelFilter('all');
                    setSearch('');
                  }}
                >
                  عرض جميع التمارين
                </Button>
              )}
            </div>
          ) : (
            <ul className="space-y-3">
              {filtered.map((task, idx) => {
                const isDone = task.status === 'completed';
                const lvl = task.level
                  ? levelLabels[task.level.toLowerCase()]
                  : null;
                const skillLabel = task.skillArea
                  ? skillLabels[task.skillArea.toLowerCase()] ?? task.skillArea
                  : null;

                return (
                  <li
                    key={task.assignmentId}
                    className={`flex flex-wrap items-center justify-between gap-4 rounded-2xl border-2 p-4 transition-colors ${
                      isDone
                        ? 'border-line/70 bg-cream/40'
                        : 'border-line bg-cream/80 hover:border-primary/50'
                    }`}
                  >
                    <div className="flex items-start gap-3.5 min-w-0">
                      <span
                        className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl text-sm font-extrabold ${
                          isDone
                            ? 'bg-success-tint text-success-ink'
                            : 'bg-kid-sun text-ink'
                        }`}
                      >
                        {toArabicDigits(idx + 1)}
                      </span>

                      <div className="space-y-1.5 min-w-0">
                        <div className="flex flex-wrap items-center gap-2">
                          <h2 className="text-lg font-extrabold text-ink">
                            {task.title}
                          </h2>

                          {isDone ? (
                            <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-2.5 py-0.5 text-xs font-bold text-success-ink">
                              <CheckCircle2Icon className="h-3.5 w-3.5" aria-hidden="true" />
                              مكتمل (+٣ نقاط)
                            </span>
                          ) : (
                            <span className="inline-flex items-center gap-1 rounded-full bg-kid-sun/80 px-2.5 py-0.5 text-xs font-extrabold text-ink">
                              <ClockIcon className="h-3.5 w-3.5" aria-hidden="true" />
                              قيد التنفيذ (+٣ نقاط)
                            </span>
                          )}

                          {lvl && (
                            <span
                              className={`rounded-full px-2.5 py-0.5 text-xs font-bold ${lvl.cls}`}
                            >
                              {lvl.label}
                            </span>
                          )}

                          {skillLabel && (
                            <span className="rounded-full bg-primary-light px-2.5 py-0.5 text-xs font-bold text-primary">
                              {skillLabel}
                            </span>
                          )}
                        </div>

                        <p className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-ink-soft">
                          <span>
                            تاريخ التكليف: {longDate(task.assignedAt.slice(0, 10))}
                          </span>
                          {typeof task.questionCount === 'number' &&
                            task.questionCount > 0 && (
                              <span>
                                · {toArabicDigits(task.questionCount)} أسئلة
                              </span>
                            )}
                          {isDone && task.completedAt && (
                            <span>
                              · تم الإنجاز: {longDate(task.completedAt.slice(0, 10))}
                            </span>
                          )}
                        </p>
                      </div>
                    </div>

                    <Button
                      to={`/exercise?assignmentId=${encodeURIComponent(task.assignmentId)}`}
                      variant={isDone ? 'secondary' : 'accent'}
                      size="lg"
                    >
                      {isDone ? (
                        <>
                          <RotateCcwIcon className="h-4 w-4" aria-hidden="true" />
                          أعد التدريب
                        </>
                      ) : (
                        <>
                          <PlayCircleIcon className="h-5 w-5" aria-hidden="true" />
                          ابدأ التمرين
                        </>
                      )}
                    </Button>
                  </li>
                );
              })}
            </ul>
          )}

          {!loading && pendingCount > 0 && (
            <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl bg-primary-light/50 px-4 py-3 text-sm">
              <span className="flex items-center gap-2 font-bold text-primary">
                <StarIcon className="h-4 w-4 fill-kid-sun text-[#E59E1B]" aria-hidden="true" />
                أكمل {toArabicDigits(pendingCount)} تمارين متبقية واجمع{' '}
                {toArabicDigits(pendingCount * 3)} نقطة إضافية!
              </span>
            </div>
          )}
        </section>
      </main>
    </div>
  );
}
