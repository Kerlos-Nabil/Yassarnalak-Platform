import { useEffect, useState } from 'react';
import { CheckCircle2Icon, ClockIcon, PlusIcon } from 'lucide-react';
import { SpecialistLayout } from '../components/dashboard/SpecialistLayout';
import { Button } from '../components/ui/Button';
import { childrenApi, type ChildDto } from '../api/children';
import {
  assignmentsApi,
  type ChildAssignmentItem,
} from '../api/leaderboard';

export function SpecialistEvaluations() {
  const [children, setChildren] = useState<ChildDto[]>([]);
  const [selectedChildId, setSelectedChildId] = useState<string>('');
  const [assignments, setAssignments] = useState<ChildAssignmentItem[]>([]);
  const [loadingChildren, setLoadingChildren] = useState(true);
  const [loadingAssignments, setLoadingAssignments] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    childrenApi
      .getManagedChildren()
      .then((list) => {
        if (!active) return;
        setChildren(list);
        if (list.length > 0) {
          setSelectedChildId(list[0].id);
        }
      })
      .catch((err) => {
        if (active) {
          setError(
            err instanceof Error ? err.message : 'تعذر تحميل قائمة الأطفال.'
          );
        }
      })
      .finally(() => {
        if (active) setLoadingChildren(false);
      });
    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    if (!selectedChildId) {
      setAssignments([]);
      return;
    }
    let active = true;
    setLoadingAssignments(true);
    setError(null);
    assignmentsApi
      .getForChild(selectedChildId)
      .then((list) => {
        if (active) setAssignments(list);
      })
      .catch((err) => {
        if (active) {
          setError(
            err instanceof Error ? err.message : 'تعذر تحميل تقييمات الطفل.'
          );
        }
      })
      .finally(() => {
        if (active) setLoadingAssignments(false);
      });
    return () => {
      active = false;
    };
  }, [selectedChildId]);

  const completedCount = assignments.filter(
    (a) => a.status === 'completed'
  ).length;
  const pendingCount = assignments.length - completedCount;
  const completionRate =
    assignments.length > 0
      ? Math.round((completedCount / assignments.length) * 100)
      : 0;
  const selectedChild = children.find((c) => c.id === selectedChildId) ?? null;

  return (
    <SpecialistLayout>
      <main className="mx-auto max-w-[1280px] space-y-6 px-6 py-8 md:px-10">
        <header className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold text-ink">التقييمات والمتابعة</h1>
            <p className="text-base text-ink-soft">
              تابعي حالة التمارين المكلّفة لكل طفل ونسبة الإنجاز.
            </p>
          </div>
          <Button variant="accent" to="/studio">
            <PlusIcon aria-hidden="true" />
            تعيين تمرين جديد
          </Button>
        </header>

        {error && (
          <p className="rounded-xl border border-error/30 bg-red-50 px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loadingChildren ? (
          <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
            جاري تحميل الأطفال المرتبطين...
          </div>
        ) : children.length === 0 ? (
          <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
            لا يوجد أطفال مرتبطون بك حاليًا.
          </div>
        ) : (
          <>
            <div className="flex flex-wrap items-center gap-3">
              <label
                htmlFor="eval-child-select"
                className="text-sm font-bold text-ink"
              >
                اختاري الطفل:
              </label>
              <select
                id="eval-child-select"
                value={selectedChildId}
                onChange={(e) => setSelectedChildId(e.target.value)}
                className="h-11 rounded-xl border border-line bg-white px-4 text-sm font-semibold text-ink focus:border-primary focus:outline-none"
              >
                {children.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name || c.username}
                  </option>
                ))}
              </select>
            </div>

            {selectedChild && (
              <section className="grid gap-4 rounded-card border border-line bg-surface p-5 shadow-soft sm:grid-cols-2 lg:grid-cols-5">
                <div>
                  <p className="text-xs font-semibold text-ink-soft">الطفل</p>
                  <p className="mt-1 text-base font-bold text-ink">
                    {selectedChild.name || selectedChild.username}
                  </p>
                  <p className="text-xs text-ink-soft">
                    {selectedChild.ageText || 'غير محدد'}
                  </p>
                </div>
                <div>
                  <p className="text-xs font-semibold text-ink-soft">
                    صعوبة التعلّم
                  </p>
                  <p className="mt-1 text-base font-bold text-ink">
                    {selectedChild.learningDifficulty === 'dyslexia'
                      ? 'عسر القراءة'
                      : selectedChild.learningDifficulty}
                  </p>
                </div>
                <div>
                  <p className="text-xs font-semibold text-ink-soft">النقاط</p>
                  <p className="mt-1 text-base font-bold text-primary">
                    {selectedChild.points} نقطة
                  </p>
                </div>
                <div>
                  <p className="text-xs font-semibold text-ink-soft">
                    السلسلة اليومية
                  </p>
                  <p className="mt-1 text-base font-bold text-ink">
                    {selectedChild.currentStreak} يوم (الأطول:{' '}
                    {selectedChild.longestStreak})
                  </p>
                </div>
                <div>
                  <p className="text-xs font-semibold text-ink-soft">
                    نسبة الإنجاز
                  </p>
                  <p className="mt-1 text-base font-bold text-emerald-700">
                    {completionRate}%
                  </p>
                </div>
              </section>
            )}

            <div className="grid gap-4 sm:grid-cols-3">
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">
                  إجمالي التمارين المكلّفة
                </p>
                <p className="mt-1 text-3xl font-bold text-ink">
                  {assignments.length}
                </p>
              </div>
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">مكتملة</p>
                <p className="mt-1 text-3xl font-bold text-emerald-700">
                  {completedCount}
                </p>
              </div>
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">
                  قيد الانتظار
                </p>
                <p className="mt-1 text-3xl font-bold text-amber-700">
                  {pendingCount}
                </p>
              </div>
            </div>

            <section className="rounded-card border border-line bg-surface shadow-soft">
              {loadingAssignments ? (
                <p className="p-6 text-center text-ink-soft">
                  جاري تحميل التمارين المكلّفة...
                </p>
              ) : assignments.length === 0 ? (
                <p className="p-6 text-center text-ink-soft">
                  لا توجد تمارين مكلّفة لهذا الطفل بعد.
                </p>
              ) : (
                <ul className="divide-y divide-line">
                  {assignments.map((a) => (
                    <li
                      key={a.assignmentId}
                      className="flex flex-wrap items-center justify-between gap-3 px-6 py-4"
                    >
                      <div>
                        <p className="font-bold text-ink">{a.title}</p>
                        <p className="text-xs text-ink-soft">
                          تاريخ التكليف:{' '}
                          {new Date(a.assignedAt).toLocaleDateString('ar-EG')}
                          {a.completedAt && (
                            <>
                              {' '}
                              — تاريخ الإكمال:{' '}
                              {new Date(a.completedAt).toLocaleDateString(
                                'ar-EG'
                              )}
                            </>
                          )}
                        </p>
                      </div>
                      <span
                        className={`inline-flex items-center gap-1.5 rounded-full px-3 py-1 text-xs font-semibold ${
                          a.status === 'completed'
                            ? 'bg-emerald-50 text-emerald-700'
                            : 'bg-amber-50 text-amber-700'
                        }`}
                      >
                        {a.status === 'completed' ? (
                          <>
                            <CheckCircle2Icon
                              className="h-3.5 w-3.5"
                              aria-hidden="true"
                            />
                            مكتمل
                          </>
                        ) : (
                          <>
                            <ClockIcon
                              className="h-3.5 w-3.5"
                              aria-hidden="true"
                            />
                            قيد الانتظار
                          </>
                        )}
                      </span>
                    </li>
                  ))}
                </ul>
              )}
            </section>
          </>
        )}
      </main>
    </SpecialistLayout>
  );
}
