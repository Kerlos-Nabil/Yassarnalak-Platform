 
import { useEffect, useState } from 'react';
import {
  BookOpenIcon,
  MessageSquareTextIcon,
  PencilIcon,
  PlusIcon,
  UsersIcon,
} from 'lucide-react';
import { SpecialistLayout } from '../components/dashboard/SpecialistLayout';
import { StatCards } from '../components/dashboard/StatCards';
import { CaseloadTable } from '../components/dashboard/CaseloadTable';
import { ProgressChart } from '../components/dashboard/ProgressChart';
import { WeakAreasPanel } from '../components/dashboard/WeakAreasPanel';
import { Button } from '../components/ui/Button';
import { caseload } from '../data/dashboard';
import { useAuth } from '../auth/AuthContext';
import { usePlatform } from '../store/platform';
import { conditionLabel, severityLabels } from '../data/conditions';
import { ageText, longDate } from '../utils/dates';
import { exercisesApi, ExerciseStatus } from '../api/exercises';
import { communityApi } from '../api/community';
import { childrenApi } from '../api/children';
import type { ChildCase, DifficultyKey, StatCard } from '../types/dashboard';

export function SpecialistDashboard() {
  const { user } = useAuth();
  const { cases } = usePlatform();

  const referred = cases
    .filter((c) => c.confirmed && c.specialistId === user?.id)
    .sort((a, b) => b.createdAt.localeCompare(a.createdAt));

  const greeting = `${user?.role === 'doctor' ? 'د. ' : ''}${user?.name.split(' ')[0] ?? ''}`;

  const [managedCases, setManagedCases] = useState<ChildCase[]>([]);
  const [selectedId, setSelectedId] = useState('');
  const selectedChild =
    managedCases.find((c) => c.id === selectedId) ??
    managedCases[0] ??
    caseload[0];

  const [publishedCount, setPublishedCount] = useState(0);
  const [draftCount, setDraftCount] = useState(0);
  const [openQuestionsCount, setOpenQuestionsCount] = useState(0);

  useEffect(() => {
    let active = true;
    Promise.allSettled([
      exercisesApi.getExercises({ page: 1, pageSize: 50 }),
      communityApi.getOpenQuestions('', 1, 1),
      childrenApi.getManagedChildren(),
    ]).then(([exRes, qRes, chRes]) => {
      if (!active) return;
      if (exRes.status === 'fulfilled') {
        const items = exRes.value?.items ?? [];
        setPublishedCount(
          items.filter((e) => e.status === ExerciseStatus.Published).length
        );
        setDraftCount(
          items.filter((e) => e.status === ExerciseStatus.Draft).length
        );
      }
      if (qRes.status === 'fulfilled') {
        setOpenQuestionsCount(qRes.value?.totalCount ?? 0);
      }
      if (chRes.status === 'fulfilled') {
        const mapped: ChildCase[] = (chRes.value ?? []).map((c) => {
          const difficulty: DifficultyKey =
            c.learningDifficulty === 'dysgraphia' ||
            c.learningDifficulty === 'dyscalculia' ||
            c.learningDifficulty === 'attention'
              ? c.learningDifficulty
              : 'dyslexia';
          const mastery = Math.min(100, c.points ?? 0);
          return {
            id: c.id,
            nickname: c.name || c.username,
            ageGroup: c.ageText || 'غير محدد',
            difficulty,
            lastActivity: 'نشط',
            mastery,
            status: 'progressing',
            progress: [{ label: 'أسبوع ١', score: mastery }],
            weakAreas: [],
          };
        });
        setManagedCases(mapped);
        if (mapped.length > 0) {
          setSelectedId(mapped[0].id);
        }
      }
    });
    return () => {
      active = false;
    };
  }, []);

  const realStatCards: StatCard[] = [
    {
      id: 'published',
      label: 'تمارين منشورة',
      value: String(publishedCount),
      note: 'جاهزة للتكليف',
      icon: BookOpenIcon,
    },
    {
      id: 'drafts',
      label: 'مسودات التمارين',
      value: String(draftCount),
      note: 'أكمل النشر من الاستوديو',
      icon: PencilIcon,
      isActionable: draftCount > 0,
    },
    {
      id: 'questions',
      label: 'أسئلة الأهالي المفتوحة',
      value: String(openQuestionsCount),
      note: 'بانتظار الرد',
      icon: MessageSquareTextIcon,
    },
    {
      id: 'referred',
      label: 'الحالات المحوّلة',
      value: String(referred.length),
      note: 'من الأطباء',
      icon: UsersIcon,
    },
  ];

  return (
    <SpecialistLayout>
      <main className="mx-auto max-w-[1280px] space-y-8 px-10 py-8">
        <header className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold text-ink">
              مرحبًا، {greeting}
            </h1>

            <p className="text-base text-ink-soft">
              لديك {publishedCount} تمارين منشورة، و{draftCount} مسودات، و{openQuestionsCount} أسئلة مفتوحة من الأهالي.
            </p>
          </div>

          <div className="flex flex-wrap gap-3">
            <Button variant="secondary" to="/specialist/questions">
              <MessageSquareTextIcon aria-hidden="true" />
              أسئلة الأهالي
            </Button>

            <Button variant="secondary" to="/change-password">
              تغيير كلمة المرور
            </Button>

            <Button variant="accent" to="/studio">
              <PlusIcon aria-hidden="true" />
              تمرين جديد
            </Button>
          </div>
        </header>

        <section
          aria-labelledby="ref-title"
          className="rounded-card border border-line bg-surface p-6 shadow-soft"
        >
          <h2 id="ref-title" className="text-2xl font-bold text-ink">
            حالات محوّلة إليك
          </h2>

          {referred.length === 0 ? (
            <p className="mt-3 text-ink-soft">
              لسه مفيش حالات محوّلة. لما دكتور يؤكد تشخيص طفل ويختارك للمتابعة، هيظهر هنا.
            </p>
          ) : (
            <ul className="mt-4 divide-y divide-line">
              {referred.map((c) => (
                <li key={c.id} className="py-4">
                  <p className="text-lg font-bold text-ink">
                    {c.childName}{' '}
                    <span className="text-base font-normal text-ink-soft">
                      ({ageText(c.childBirth)})
                    </span>
                  </p>

                  <p className="text-ink-soft">
                    {conditionLabel(c.condition)} —{' '}
                    {c.severity ? severityLabels[c.severity] : ''} — من{' '}
                    {c.doctorName} ({longDate(c.createdAt.slice(0, 10))})
                  </p>

                  <p className="mt-1 text-ink-soft">
                    <strong className="text-ink">توصيات الدكتور:</strong>{' '}
                    {c.recommendations}
                  </p>

                  {c.prescription && (
                    <p className="mt-1 text-sm font-semibold text-primary">
                      الروشتة:{' '}
                      {c.prescription.dataUrl ? (
                        <a
                          className="underline"
                          href={c.prescription.dataUrl}
                          download={c.prescription.name}
                        >
                          {c.prescription.name}
                        </a>
                      ) : (
                        c.prescription.name
                      )}
                    </p>
                  )}
                </li>
              ))}
            </ul>
          )}
        </section>

        <StatCards cards={realStatCards} />

        <CaseloadTable
          cases={managedCases}
          selectedId={selectedId}
          onSelect={setSelectedId}
        />

        <div className="grid gap-6 xl:grid-cols-3">
          <div className="xl:col-span-2">
            <ProgressChart child={selectedChild} />
          </div>

          <WeakAreasPanel child={selectedChild} />
        </div>
      </main>
    </SpecialistLayout>
  );
}
