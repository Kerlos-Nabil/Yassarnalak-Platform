import { useEffect, useState } from 'react';
import {
  ArchiveIcon,
  CopyIcon,
  PlusIcon,
  Trash2Icon,
} from 'lucide-react';
import { SpecialistLayout } from '../components/dashboard/SpecialistLayout';
import { Button } from '../components/ui/Button';
import {
  exercisesApi,
  ExerciseStatus,
  SkillLevel,
  type ExerciseListItemDto,
} from '../api/exercises';

const statusLabels: Record<ExerciseStatus, string> = {
  [ExerciseStatus.Published]: 'منشور',
  [ExerciseStatus.Draft]: 'مسودة',
  [ExerciseStatus.Archived]: 'مؤرشف',
};

const statusClasses: Record<ExerciseStatus, string> = {
  [ExerciseStatus.Published]: 'bg-emerald-50 text-emerald-700 border-emerald-200',
  [ExerciseStatus.Draft]: 'bg-amber-50 text-amber-700 border-amber-200',
  [ExerciseStatus.Archived]: 'bg-slate-100 text-slate-600 border-slate-200',
};

const levelLabels: Record<SkillLevel, string> = {
  [SkillLevel.Easy]: 'سهل',
  [SkillLevel.Medium]: 'متوسط',
  [SkillLevel.Hard]: 'صعب',
};

export function ExerciseLibrary() {
  const [items, setItems] = useState<ExerciseListItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState<ExerciseStatus | 'all'>('all');
  const [busyId, setBusyId] = useState<string | null>(null);

  const load = async (filter: ExerciseStatus | 'all' = statusFilter) => {
    try {
      setLoading(true);
      setError(null);
      const res = await exercisesApi.getExercises({
        status: filter === 'all' ? undefined : filter,
        page: 1,
        pageSize: 50,
      });
      setItems(res.items ?? []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تحميل مكتبة التمارين.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load(statusFilter);
  }, [statusFilter]);

  const handleDuplicate = async (id: string) => {
    try {
      setBusyId(id);
      await exercisesApi.duplicateExercise(id);
      await load(statusFilter);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر نسخ التمرين.');
    } finally {
      setBusyId(null);
    }
  };

  const handleArchive = async (id: string) => {
    try {
      setBusyId(id);
      await exercisesApi.archiveExercise(id);
      await load(statusFilter);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر أرشفة التمرين.');
    } finally {
      setBusyId(null);
    }
  };

  const handleDelete = async (id: string) => {
    try {
      setBusyId(id);
      await exercisesApi.deleteExercise(id);
      await load(statusFilter);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر حذف التمرين.');
    } finally {
      setBusyId(null);
    }
  };

  return (
    <SpecialistLayout>
      <main className="mx-auto max-w-[1280px] space-y-6 px-6 py-8 md:px-10">
        <header className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold text-ink">مكتبة التمارين</h1>
            <p className="text-base text-ink-soft">
              استعرضي التمارين المنشورة والمسودات، وانسخيها أو أرشيفيها بسهولة.
            </p>
          </div>
          <Button variant="accent" to="/studio">
            <PlusIcon aria-hidden="true" />
            تمرين جديد
          </Button>
        </header>

        <div className="flex flex-wrap gap-2">
          {(
            [
              { id: 'all', label: 'الكل' },
              { id: ExerciseStatus.Published, label: 'منشور' },
              { id: ExerciseStatus.Draft, label: 'مسودة' },
              { id: ExerciseStatus.Archived, label: 'مؤرشف' },
            ] as const
          ).map((tab) => (
            <button
              key={tab.id}
              type="button"
              onClick={() => setStatusFilter(tab.id)}
              className={`min-h-[40px] rounded-full px-4 text-sm font-semibold transition-colors ${
                statusFilter === tab.id
                  ? 'bg-primary text-white'
                  : 'border border-line bg-surface text-ink-soft hover:text-primary'
              }`}
            >
              {tab.label}
            </button>
          ))}
        </div>

        {error && (
          <p className="rounded-xl border border-error/30 bg-red-50 px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loading ? (
          <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
            جاري تحميل التمارين...
          </div>
        ) : items.length === 0 ? (
          <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
            لا توجد تمارين مطابقة للفلتر الحالي.
          </div>
        ) : (
          <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
            {items.map((item) => (
              <article
                key={item.id}
                className="flex flex-col justify-between rounded-card border border-line bg-surface p-5 shadow-soft"
              >
                <div>
                  <div className="flex items-start justify-between gap-2">
                    <h2 className="text-lg font-bold text-ink">{item.title}</h2>
                    <span
                      className={`shrink-0 rounded-full border px-2.5 py-0.5 text-xs font-semibold ${
                        statusClasses[item.status]
                      }`}
                    >
                      {statusLabels[item.status]}
                    </span>
                  </div>
                  <p className="mt-2 text-sm text-ink-soft">
                    المستوى: {item.level ? levelLabels[item.level] : 'غير محدد'}
                  </p>
                </div>

                <div className="mt-4 flex items-center gap-2 border-t border-line pt-3">
                  <button
                    type="button"
                    disabled={busyId === item.id}
                    onClick={() => void handleDuplicate(item.id)}
                    className="inline-flex items-center gap-1.5 rounded-lg border border-line px-3 py-1.5 text-xs font-semibold text-ink hover:bg-cream disabled:opacity-50"
                  >
                    <CopyIcon className="h-3.5 w-3.5" aria-hidden="true" />
                    نسخ
                  </button>
                  {item.status !== ExerciseStatus.Archived && (
                    <button
                      type="button"
                      disabled={busyId === item.id}
                      onClick={() => void handleArchive(item.id)}
                      className="inline-flex items-center gap-1.5 rounded-lg border border-line px-3 py-1.5 text-xs font-semibold text-ink-soft hover:bg-cream disabled:opacity-50"
                    >
                      <ArchiveIcon className="h-3.5 w-3.5" aria-hidden="true" />
                      أرشفة
                    </button>
                  )}
                  <button
                    type="button"
                    disabled={busyId === item.id}
                    onClick={() => void handleDelete(item.id)}
                    className="inline-flex items-center gap-1.5 rounded-lg border border-error/30 px-3 py-1.5 text-xs font-semibold text-error hover:bg-red-50 disabled:opacity-50"
                  >
                    <Trash2Icon className="h-3.5 w-3.5" aria-hidden="true" />
                    حذف
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </main>
    </SpecialistLayout>
  );
}
