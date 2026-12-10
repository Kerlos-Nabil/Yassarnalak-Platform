import { useEffect, useState } from 'react';
import {
  ArchiveIcon,
  CopyIcon,
  PencilIcon,
  PlusIcon,
  SendIcon,
  Trash2Icon,
  XIcon,
} from 'lucide-react';
import { SpecialistLayout } from '../components/dashboard/SpecialistLayout';
import { Button } from '../components/ui/Button';
import {
  AudioSource,
  exercisesApi,
  ExerciseStatus,
  LearningDifficulty,
  SkillLevel,
  type ExerciseDto,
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
  const [editing, setEditing] = useState<ExerciseDto | null>(null);
  const [editSaving, setEditSaving] = useState(false);
  const [editError, setEditError] = useState<string | null>(null);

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

  const openEdit = async (id: string) => {
    try {
      setBusyId(id);
      setEditError(null);
      const full = await exercisesApi.getExerciseById(id);
      setEditing(full);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تحميل تفاصيل التمرين.');
    } finally {
      setBusyId(null);
    }
  };

  const saveEdit = async (andPublish: boolean) => {
    if (!editing) return;
    try {
      setEditSaving(true);
      setEditError(null);
      await exercisesApi.updateExercise(editing.id, {
        templateId: editing.templateId,
        title: editing.title.trim(),
        learningDifficulty:
          editing.learningDifficulty ?? LearningDifficulty.Dyslexia,
        skillArea: editing.skillArea ?? 'reading',
        level: editing.level ?? SkillLevel.Easy,
        questions: editing.questions,
        audioText: editing.audioText ?? '',
        privateNote: editing.privateNote ?? null,
      });
      if (andPublish && editing.status !== ExerciseStatus.Published) {
        await exercisesApi.publishExercise(editing.id, {
          audioSource: editing.audioFileId
            ? AudioSource.Upload
            : AudioSource.None,
        });
      }
      setEditing(null);
      await load(statusFilter);
    } catch (err) {
      setEditError(err instanceof Error ? err.message : 'تعذر حفظ التعديلات.');
    } finally {
      setEditSaving(false);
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

                <div className="mt-4 flex flex-wrap items-center gap-2 border-t border-line pt-3">
                  {item.status !== ExerciseStatus.Archived && (
                    <button
                      type="button"
                      disabled={busyId === item.id}
                      onClick={() => void openEdit(item.id)}
                      className="inline-flex items-center gap-1.5 rounded-lg border border-primary/30 px-3 py-1.5 text-xs font-semibold text-primary hover:bg-primary/5 disabled:opacity-50"
                    >
                      <PencilIcon className="h-3.5 w-3.5" aria-hidden="true" />
                      تعديل
                    </button>
                  )}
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

        {editing && (
          <div
            role="dialog"
            aria-modal="true"
            className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4"
          >
            <div className="max-h-[90vh] w-full max-w-xl overflow-y-auto rounded-card border border-line bg-surface p-6 shadow-xl">
              <div className="flex items-center justify-between border-b border-line pb-3">
                <h2 className="text-xl font-bold text-ink">تعديل التمرين</h2>
                <button
                  type="button"
                  onClick={() => setEditing(null)}
                  className="rounded-lg p-1.5 text-ink-soft hover:bg-cream"
                  aria-label="إغلاق"
                >
                  <XIcon className="h-5 w-5" />
                </button>
              </div>

              <div className="mt-4 space-y-4">
                <div>
                  <label className="mb-1 block text-sm font-bold text-ink">
                    عنوان التمرين
                  </label>
                  <input
                    type="text"
                    value={editing.title}
                    onChange={(e) =>
                      setEditing({ ...editing, title: e.target.value })
                    }
                    className="h-11 w-full rounded-xl border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                  />
                </div>

                <div className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <label className="mb-1 block text-sm font-bold text-ink">
                      مستوى الصعوبة
                    </label>
                    <select
                      value={editing.level ?? SkillLevel.Easy}
                      onChange={(e) =>
                        setEditing({
                          ...editing,
                          level: e.target.value as SkillLevel,
                        })
                      }
                      className="h-11 w-full rounded-xl border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                    >
                      <option value={SkillLevel.Easy}>سهل</option>
                      <option value={SkillLevel.Medium}>متوسط</option>
                      <option value={SkillLevel.Hard}>صعب</option>
                    </select>
                  </div>

                  <div>
                    <label className="mb-1 block text-sm font-bold text-ink">
                      صعوبة التعلّم
                    </label>
                    <select
                      value={
                        editing.learningDifficulty ?? LearningDifficulty.Dyslexia
                      }
                      onChange={(e) =>
                        setEditing({
                          ...editing,
                          learningDifficulty: e.target
                            .value as LearningDifficulty,
                        })
                      }
                      className="h-11 w-full rounded-xl border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                    >
                      <option value={LearningDifficulty.Dyslexia}>
                        عسر القراءة (Dyslexia)
                      </option>
                    </select>
                  </div>
                </div>

                <div>
                  <label className="mb-1 block text-sm font-bold text-ink">
                    النص المسموع
                  </label>
                  <input
                    type="text"
                    value={editing.audioText ?? ''}
                    onChange={(e) =>
                      setEditing({ ...editing, audioText: e.target.value })
                    }
                    className="h-11 w-full rounded-xl border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                  />
                </div>

                {editing.questions[0] && (
                  <div className="space-y-3 rounded-xl border border-line bg-cream/50 p-4">
                    <div>
                      <label className="mb-1 block text-sm font-bold text-ink">
                        نص السؤال
                      </label>
                      <input
                        type="text"
                        value={editing.questions[0].question}
                        onChange={(e) => {
                          const next = [...editing.questions];
                          next[0] = { ...next[0], question: e.target.value };
                          setEditing({ ...editing, questions: next });
                        }}
                        className="h-10 w-full rounded-lg border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                      />
                    </div>

                    <div className="space-y-2">
                      <p className="text-xs font-bold text-ink-soft">
                        الخيارات (حددي الإجابة الصحيحة):
                      </p>
                      {editing.questions[0].options.map((opt, idx) => (
                        <div key={opt.id} className="flex items-center gap-2">
                          <input
                            type="radio"
                            name="edit-correct-opt"
                            checked={
                              editing.questions[0].correctOptionId === opt.id
                            }
                            onChange={() => {
                              const next = [...editing.questions];
                              next[0] = {
                                ...next[0],
                                correctOptionId: opt.id,
                              };
                              setEditing({ ...editing, questions: next });
                            }}
                            className="h-4 w-4 accent-primary"
                          />
                          <input
                            type="text"
                            value={opt.text}
                            onChange={(e) => {
                              const next = [...editing.questions];
                              const opts = [...next[0].options];
                              opts[idx] = { ...opts[idx], text: e.target.value };
                              next[0] = { ...next[0], options: opts };
                              setEditing({ ...editing, questions: next });
                            }}
                            className="h-9 flex-1 rounded-lg border border-line bg-white px-3 text-sm text-ink focus:border-primary focus:outline-none"
                          />
                        </div>
                      ))}
                    </div>
                  </div>
                )}

                {editError && (
                  <p className="rounded-lg bg-red-50 px-3 py-2 text-xs font-semibold text-error">
                    {editError}
                  </p>
                )}

                <div className="flex flex-wrap justify-end gap-2 border-t border-line pt-4">
                  <button
                    type="button"
                    disabled={editSaving}
                    onClick={() => void saveEdit(false)}
                    className="rounded-xl border border-line bg-white px-4 py-2 text-sm font-bold text-ink hover:bg-cream disabled:opacity-50"
                  >
                    حفظ التعديلات
                  </button>
                  {editing.status !== ExerciseStatus.Published && (
                    <button
                      type="button"
                      disabled={editSaving}
                      onClick={() => void saveEdit(true)}
                      className="inline-flex items-center gap-1.5 rounded-xl bg-accent px-4 py-2 text-sm font-bold text-ink hover:opacity-90 disabled:opacity-50"
                    >
                      <SendIcon className="h-4 w-4" aria-hidden="true" />
                      نشر التمرين
                    </button>
                  )}
                </div>
              </div>
            </div>
          </div>
        )}
      </main>
    </SpecialistLayout>
  );
}
