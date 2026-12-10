import { useEffect, useState } from 'react';
import { motion, useReducedMotion } from 'framer-motion';
import { ArrowLeftIcon, FlameIcon, RotateCcwIcon, StarIcon, TrophyIcon } from 'lucide-react';
import { Button } from '../ui/Button';
import { CelebrationBurst } from './CelebrationBurst';
import { mascotName, mascotUrl } from '../../data/exercise';
import { toArabicDigits } from '../../utils/numbers';

interface ResultScreenProps {
  stars: number;
  firstTryCount: number;
  total: number;
  streak?: number | null;
  awardedServerPoints?: number | null;
  totalServerPoints?: number | null;
  isAssignedExercise?: boolean;
  submittingTask?: boolean;
  submissionError?: string | null;
  homeTo?: string;
  homeLabel?: string;
  nextTo?: string;
  nextLabel?: string;
  onNext: () => void;
  onRestart: () => void;
}

const messages: Record<number, {title: string;body: string;}> = {
  3: { title: 'عمل رائع يا بطل!', body: 'سمعت الكلمات بوضوح واخترتها بثقة.' },
  2: { title: 'أحسنت!', body: 'أنت تتحسّن مع كل تمرين. استمر هكذا.' },
  1: { title: 'بداية جميلة!', body: 'كل محاولة تقرّبك أكثر. نحن فخورون بك.' }
};

const ease = [0.23, 1, 0.32, 1] as const;

function useAnimatedNumber(target: number | null | undefined, disabled: boolean): number | null {
  const [displayValue, setDisplayValue] = useState<number | null>(target ?? null);

  useEffect(() => {
    if (typeof target !== 'number') {
      setDisplayValue(null);
      return;
    }
    if (disabled || target <= 0) {
      setDisplayValue(target);
      return;
    }

    let rafId = 0;
    const duration = 650;
    const startValue = Math.max(0, target - 12);
    const startTime = performance.now();

    const step = (now: number) => {
      const elapsed = now - startTime;
      const progress = Math.min(elapsed / duration, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      setDisplayValue(Math.round(startValue + (target - startValue) * eased));
      if (progress < 1) {
        rafId = requestAnimationFrame(step);
      }
    };

    setDisplayValue(startValue);
    rafId = requestAnimationFrame(step);
    return () => cancelAnimationFrame(rafId);
  }, [target, disabled]);

  return displayValue;
}

export function ResultScreen({
  stars,
  streak,
  awardedServerPoints,
  totalServerPoints,
  isAssignedExercise = false,
  submittingTask,
  submissionError,
  homeTo,
  homeLabel,
  nextTo,
  nextLabel,
  firstTryCount,
  total,
  onNext,
  onRestart
}: ResultScreenProps) {
  const reduceMotion = useReducedMotion();
  const message = messages[stars];
  const animatedAwarded = useAnimatedNumber(
    isAssignedExercise && !submittingTask ? (awardedServerPoints ?? 3) : null,
    Boolean(reduceMotion)
  );
  const animatedTotal = useAnimatedNumber(
    isAssignedExercise && !submittingTask ? totalServerPoints : null,
    Boolean(reduceMotion)
  );

  return (
    <motion.section
      aria-labelledby="result-title"
      initial={reduceMotion ? false : { opacity: 0, scale: 0.94, y: 12 }}
      animate={{ opacity: 1, scale: 1, y: 0 }}
      transition={{ duration: 0.35, ease }}
      className="relative my-auto flex flex-col items-center overflow-hidden rounded-[32px] border border-line bg-white px-6 py-10 text-center shadow-soft md:px-12">

      <CelebrationBurst stars={stars} />

      <div className="relative z-10 flex flex-col items-center">
        <div className="relative flex items-center justify-center">
          {!reduceMotion && (
            <motion.span
              aria-hidden="true"
              initial={{ opacity: 0.35, scale: 0.9 }}
              animate={{ opacity: [0.3, 0.65, 0.3], scale: [0.96, 1.12, 0.96] }}
              transition={{ duration: 2.4, repeat: Infinity, ease: 'easeInOut' }}
              className="absolute -inset-2.5 rounded-full bg-kid-sun/45 blur-md"
            />
          )}
          <motion.img
            src={mascotUrl}
            alt={`${mascotName} سعيدة بإنجازك`}
            initial={reduceMotion ? false : { scale: 0.7, rotate: -8 }}
            animate={
              reduceMotion
                ? { scale: 1 }
                : { scale: 1, rotate: 0, y: [0, -6, 0] }
            }
            transition={{
              scale: { type: 'spring', stiffness: 320, damping: 16 },
              rotate: { type: 'spring', stiffness: 280, damping: 18 },
              y: { duration: 2.2, repeat: Infinity, ease: 'easeInOut', delay: 0.35 }
            }}
            className="relative h-28 w-28 rounded-full border-4 border-kid-sun/70 bg-cream object-cover shadow-soft"
          />
        </div>

        <div className="mt-6 flex items-end gap-3" role="img" aria-label={`حصلت على ${toArabicDigits(stars)} من ٣ نجوم`}>
          {[0, 1, 2].map((i) => {
            const isEarned = i < stars;
            return (
              <motion.span
                key={i}
                initial={reduceMotion ? false : { opacity: 0, scale: 0, rotate: -20, y: 12 }}
                animate={
                  reduceMotion
                    ? { opacity: 1, scale: 1, y: 0 }
                    : {
                        opacity: 1,
                        scale: isEarned ? [0, 1.35, 1] : 1,
                        rotate: isEarned ? [-20, 8, 0] : 0,
                        y: 0,
                      }
                }
                transition={
                  reduceMotion
                    ? { duration: 0.15 }
                    : {
                        duration: 0.45,
                        delay: 0.15 + i * 0.14,
                        ease: [0.22, 1, 0.36, 1],
                      }
                }
                className={`relative inline-flex items-center justify-center ${i === 1 ? 'mb-3' : ''}`}>
                {isEarned && !reduceMotion && (
                  <motion.span
                    aria-hidden="true"
                    initial={{ scale: 0.5, opacity: 0 }}
                    animate={{ scale: [0.6, 1.45, 1.2], opacity: [0, 0.55, 0] }}
                    transition={{ duration: 0.65, delay: 0.22 + i * 0.14 }}
                    className="absolute inset-0 rounded-full bg-kid-sun/50 blur-sm"
                  />
                )}
                <StarIcon
                  className={`relative h-14 w-14 ${isEarned ? 'fill-kid-sun text-[#E9B84A] drop-shadow-sm' : 'fill-transparent text-line'}`}
                  strokeWidth={1.75}
                  aria-hidden="true" />
              </motion.span>
            );
          })}
        </div>

        <motion.h1
          id="result-title"
          initial={reduceMotion ? false : { opacity: 0, y: 8 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.3, delay: reduceMotion ? 0 : 0.25, ease }}
          className="mt-6 text-3xl font-bold text-ink md:text-4xl">
          {message.title}
        </motion.h1>
        <motion.p
          initial={reduceMotion ? false : { opacity: 0, y: 6 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.3, delay: reduceMotion ? 0 : 0.32, ease }}
          className="mt-2 text-lg text-ink-soft">
          {message.body}
        </motion.p>

        <motion.div
          initial={reduceMotion ? false : { opacity: 0, scale: 0.95 }}
          animate={{ opacity: 1, scale: 1 }}
          transition={{ duration: 0.3, delay: reduceMotion ? 0 : 0.38, ease }}
          className="mt-6 flex flex-wrap items-center justify-center gap-3">
          {isAssignedExercise ? (
            <>
              <motion.span
                initial={reduceMotion ? false : { scale: 0.85 }}
                animate={{ scale: 1 }}
                transition={{ type: 'spring', stiffness: 380, damping: 18, delay: reduceMotion ? 0 : 0.42 }}
                className="inline-flex items-center gap-2 rounded-full bg-kid-sun px-5 py-2 text-xl font-bold text-ink shadow-sm">
                <StarIcon className="h-5 w-5 fill-ink" aria-hidden="true" />
                {submittingTask
                  ? 'جاري احتساب النقاط...'
                  : awardedServerPoints === 0
                    ? 'مكتمل مسبقًا (٠ نقاط إضافية)'
                    : `+${toArabicDigits(animatedAwarded ?? awardedServerPoints ?? 3)} نقاط`}
              </motion.span>
              {typeof totalServerPoints === 'number' && (
                <span className="inline-flex items-center gap-1.5 rounded-full bg-primary-light px-4 py-2 text-base font-bold text-primary">
                  مجموعك الآن: {toArabicDigits(animatedTotal ?? totalServerPoints)} نقطة
                </span>
              )}
            </>
          ) : (
            <span className="inline-flex items-center gap-2 rounded-full border border-line bg-cream px-5 py-2 text-base font-bold text-ink-soft">
              <StarIcon className="h-4 w-4 text-ink-soft" aria-hidden="true" />
              تمرين تدريبي (النقاط تُحتسب للتمارين المكلّفة فقط)
            </span>
          )}
          {typeof streak === 'number' && streak > 0 && (
            <span className="inline-flex items-center gap-1.5 rounded-full bg-[#FFF0E6] px-4 py-2 text-base font-bold text-[#C2410C]">
              <motion.span
                aria-hidden="true"
                animate={reduceMotion ? undefined : { scale: [1, 1.2, 1], rotate: [0, -6, 6, 0] }}
                transition={{ duration: 1.4, repeat: Infinity, ease: 'easeInOut' }}
                className="inline-flex">
                <FlameIcon className="h-4 w-4 fill-[#F97316] text-[#EA580C]" />
              </motion.span>
              سلسلة {toArabicDigits(streak)} يوم
            </span>
          )}
          <span className="text-base text-ink-soft">
            {submittingTask
              ? 'جاري تسجيل النقاط...'
              : `${toArabicDigits(firstTryCount)} من ${toArabicDigits(total)} من أول محاولة`}
          </span>
        </motion.div>

        {submissionError && (
          <p role="alert" className="mt-4 rounded-xl bg-error-tint px-4 py-2 text-sm font-semibold text-error">
            {submissionError}
          </p>
        )}

        <motion.div
          initial={reduceMotion ? false : { opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.3, delay: reduceMotion ? 0 : 0.48, ease }}
          className="mt-10 flex w-full max-w-sm flex-col gap-3">
          {nextTo && (
            <Button variant="accent" size="xl" fullWidth to={nextTo}>
              {nextLabel || 'التمرين المكلّف التالي'}
              <ArrowLeftIcon aria-hidden="true" />
            </Button>
          )}
          {homeTo ? (
            <Button variant={nextTo ? 'secondary' : 'accent'} size={nextTo ? 'lg' : 'xl'} fullWidth to={homeTo}>
              {homeLabel || 'العودة للوحة التمارين'}
              {!nextTo && <ArrowLeftIcon aria-hidden="true" />}
            </Button>
          ) : !nextTo ? (
            <Button variant="accent" size="xl" fullWidth onClick={onNext}>
              التمرين التالي
              <ArrowLeftIcon aria-hidden="true" />
            </Button>
          ) : null}
          <Button variant="secondary" to="/leaderboard" fullWidth>
            <TrophyIcon aria-hidden="true" />
            شاهد لوحة المتصدرين
          </Button>
          <Button variant="ghost" fullWidth onClick={onRestart}>
            <RotateCcwIcon aria-hidden="true" />
            أعد التمرين
          </Button>
        </motion.div>
      </div>
    </motion.section>);

}