import { useEffect, useMemo, useRef, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { AnimatePresence, motion } from 'framer-motion';
import { ExerciseHeader } from '../components/exercise/ExerciseHeader';
import { AudioButton } from '../components/exercise/AudioButton';
import { AnswerOption } from '../components/exercise/AnswerOption';
import { FeedbackPanel } from '../components/exercise/FeedbackPanel';
import { ResultScreen } from '../components/exercise/ResultScreen';
import { useAuth } from '../auth/AuthContext';
import {
  assignmentsApi,
  type ChildAssignmentDetail,
  type ChildAssignmentItem,
  type SubmitAssignmentResult,
} from '../api/leaderboard';
import { ApiError } from '../api/client';
import { useExercise } from '../hooks/useExercise';
import { useSpeech } from '../hooks/useSpeech';
import { exerciseQuestions, kidAccents } from '../data/exercise';
import type { ExerciseQuestion } from '../types/exercise';

export function ChildExercise() {
  const { user, refreshProfile } = useAuth();
  const [searchParams] = useSearchParams();
  const assignmentId = searchParams.get('assignmentId');

  const [assignmentDetail, setAssignmentDetail] =
    useState<ChildAssignmentDetail | null>(null);
  const [loadingAssignment, setLoadingAssignment] = useState(Boolean(assignmentId));
  const [loadError, setLoadError] = useState('');

  useEffect(() => {
    if (!assignmentId) {
      setAssignmentDetail(null);
      setLoadingAssignment(false);
      setLoadError('');
      return;
    }

    let active = true;
    setLoadingAssignment(true);
    setLoadError('');

    assignmentsApi
      .getDetail(assignmentId)
      .then((detail) => {
        if (active) setAssignmentDetail(detail);
      })
      .catch((err) => {
        if (!active) return;
        setLoadError(
          err instanceof ApiError
            ? err.message
            : 'تعذر تحميل التمرين المطلوب.'
        );
      })
      .finally(() => {
        if (active) setLoadingAssignment(false);
      });

    return () => {
      active = false;
    };
  }, [assignmentId]);

  const activeQuestions = useMemo<ExerciseQuestion[]>(() => {
    if (!assignmentId) return exerciseQuestions;
    if (!assignmentDetail) return [];

    const mapped = assignmentDetail.questions
      .filter((q) => q.options.length > 0)
      .map((q, idx) => {
        const correctIdx = q.options.findIndex((o) => o.id === q.correctOptionId);
        return {
          id: `${assignmentDetail.exerciseId}-${idx}`,
          prompt: q.question || assignmentDetail.title,
          spokenWord:
            assignmentDetail.audioText?.trim() ||
            q.question?.trim() ||
            assignmentDetail.title,
          options: q.options.map((o) => o.text),
          correctIndex: correctIdx >= 0 ? correctIdx : 0,
        };
      });

    return mapped;
  }, [assignmentId, assignmentDetail]);

  const exercise = useExercise(
    activeQuestions,
    assignmentDetail ? assignmentDetail.assignmentId : 'demo'
  );
  const { speak, isPlaying } = useSpeech();
  const playWord = () => {
    if (exercise.question) {
      speak(exercise.question.spokenWord);
    }
  };

  const [submission, setSubmission] = useState<SubmitAssignmentResult | null>(null);
  const [nextAssignment, setNextAssignment] = useState<ChildAssignmentItem | null>(null);
  const [submittingTask, setSubmittingTask] = useState(false);
  const [submissionError, setSubmissionError] = useState('');
  const submittedRef = useRef<string | null>(null);

  const exitPath =
    user?.role === 'child'
      ? (assignmentId ? '/child/exercises' : '/child')
      : user?.role === 'parent'
        ? '/profile'
        : '/';

  const homeLabel =
    user?.role === 'child'
      ? 'العودة لقائمة التمارين'
      : user?.role === 'parent'
        ? 'العودة لحسابي'
        : undefined;

  useEffect(() => {
    if (!exercise.isFinished || !assignmentId) return;
    if (submittedRef.current === assignmentId) return;
    submittedRef.current = assignmentId;
    setSubmittingTask(true);
    setSubmissionError('');
    setNextAssignment(null);
    assignmentsApi
      .submit(assignmentId)
      .then(async (res) => {
        setSubmission(res);
        if (user?.role === 'child' && user.id) {
          const pending = await assignmentsApi
            .getForChild(user.id, 'assigned')
            .catch(() => [] as ChildAssignmentItem[]);
          const next = pending.find((t) => t.assignmentId !== assignmentId) ?? null;
          setNextAssignment(next);
        }
        await refreshProfile().catch(() => null);
      })
      .catch((err) => {
        setSubmissionError(
          err instanceof Error
            ? err.message
            : 'تعذر حفظ نتيجة المهمة على السيرفر.'
        );
      })
      .finally(() => setSubmittingTask(false));
  }, [exercise.isFinished, assignmentId, refreshProfile, user?.id, user?.role]);

  const handleRestart = () => {
    setSubmission(null);
    setNextAssignment(null);
    setSubmissionError('');
    submittedRef.current = null;
    exercise.restart();
  };

  if (loadingAssignment) {
    return (
      <div className="min-h-screen w-full bg-cream" dir="rtl">
        <main className="mx-auto flex min-h-screen max-w-2xl flex-col justify-center px-5 py-6 md:px-8">
          <div className="space-y-4 rounded-[32px] border border-line bg-surface p-8 shadow-soft">
            <div className="h-8 w-48 animate-pulse rounded-xl bg-cream" />
            <div className="h-28 animate-pulse rounded-2xl bg-cream" />
            <div className="grid grid-cols-2 gap-4">
              <div className="h-20 animate-pulse rounded-2xl bg-cream" />
              <div className="h-20 animate-pulse rounded-2xl bg-cream" />
            </div>
          </div>
        </main>
      </div>
    );
  }

  if (assignmentId && (loadError || activeQuestions.length === 0)) {
    return (
      <div className="min-h-screen w-full bg-cream" dir="rtl">
        <main className="mx-auto flex min-h-screen max-w-2xl flex-col justify-center px-5 py-6 md:px-8">
          <section className="rounded-[32px] border border-line bg-surface p-8 text-center shadow-soft space-y-4">
            <h1 className="text-2xl font-bold text-ink">
              {loadError || 'هذا التمرين لا يحتوي على أسئلة جاهزة بعد.'}
            </h1>
            <Link
              to={exitPath}
              className="inline-flex min-h-[48px] items-center justify-center rounded-full bg-primary px-6 font-bold text-white hover:opacity-90"
            >
              {homeLabel || 'العودة'}
            </Link>
          </section>
        </main>
      </div>
    );
  }

  return (
    <div className="min-h-screen w-full bg-cream">
      <main className="mx-auto flex min-h-screen max-w-2xl flex-col px-5 py-6 md:px-8 md:py-10">
        {exercise.isFinished ? (
          <ResultScreen
            stars={exercise.stars}
            firstTryCount={exercise.firstTryCount}
            total={exercise.total}
            streak={submission?.currentStreak ?? null}
            awardedServerPoints={submission?.pointsAwarded ?? null}
            totalServerPoints={submission?.totalPoints ?? null}
            isAssignedExercise={Boolean(assignmentId)}
            submittingTask={submittingTask}
            submissionError={submissionError || null}
            homeTo={user?.role === 'child' || user?.role === 'parent' ? exitPath : undefined}
            homeLabel={homeLabel}
            nextTo={
              nextAssignment
                ? `/exercise?assignmentId=${encodeURIComponent(nextAssignment.assignmentId)}`
                : undefined
            }
            nextLabel={
              nextAssignment
                ? `التمرين التالي: ${nextAssignment.title}`
                : undefined
            }
            onNext={handleRestart}
            onRestart={handleRestart}
          />
        ) : (
          <>
            <ExerciseHeader
              current={exercise.index + 1}
              total={exercise.total}
              progress={exercise.progress}
              title={assignmentDetail?.title}
              exitTo={exitPath}
            />
            <AnimatePresence mode="wait">
              <motion.section
                key={exercise.question.id}
                aria-labelledby="question-title"
                initial={{ opacity: 0, x: -16 }}
                animate={{ opacity: 1, x: 0 }}
                exit={{ opacity: 0, x: 16 }}
                transition={{ duration: 0.22, ease: [0.23, 1, 0.32, 1] }}
                className="mt-10 flex flex-1 flex-col"
              >
                <div className="flex flex-col items-center text-center">
                  <h1 id="question-title" className="text-3xl font-bold text-ink md:text-4xl">
                    {exercise.question.prompt || 'اختر الكلمة الصحيحة'}
                  </h1>
                  <p className="mt-2 text-ink-soft">اضغط «استمع»، ثم اختر الإجابة الصحيحة.</p>
                  <div className="mt-8">
                    <AudioButton onPlay={playWord} isPlaying={isPlaying} />
                  </div>
                </div>

                <div role="group" aria-label="الخيارات" className="mt-10 grid grid-cols-2 gap-4 md:gap-6">
                  {exercise.question.options.map((option, i) => (
                    <AnswerOption
                      key={`${exercise.question.id}-${i}`}
                      label={option}
                      state={exercise.getOptionState(i)}
                      accent={kidAccents[i % kidAccents.length]}
                      onSelect={() => exercise.select(i)}
                    />
                  ))}
                </div>

                <div className="mt-8">
                  <FeedbackPanel
                    status={exercise.status}
                    isLast={exercise.isLast}
                    onNext={exercise.next}
                    onReplay={playWord}
                  />
                </div>
              </motion.section>
            </AnimatePresence>
          </>
        )}
      </main>
    </div>
  );
}
