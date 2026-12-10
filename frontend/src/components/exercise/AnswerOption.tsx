import type { CSSProperties } from 'react';
import { motion, useReducedMotion } from 'framer-motion';
import { CheckIcon, RotateCcwIcon, SparklesIcon } from 'lucide-react';
import type { AnswerState, KidAccent } from '../../types/exercise';

interface AnswerOptionProps {
  label: string;
  state: AnswerState;
  accent: KidAccent;
  onSelect: () => void;
  size?: 'lg' | 'md';
  isPlaceholder?: boolean;
}

const stateClasses: Record<AnswerState, string> = {
  idle: 'bg-white text-ink',
  correct: 'bg-success-tint text-success-ink',
  wrong: 'bg-notice text-warning-ink',
  muted: 'bg-white text-ink opacity-50',
};

const sparkleAngles = [-55, -20, 20, 55];

export function AnswerOption({
  label,
  state,
  accent,
  onSelect,
  size = 'lg',
  isPlaceholder,
}: AnswerOptionProps) {
  const reduceMotion = useReducedMotion();
  const isLocked = state !== 'idle';
  const edge =
    state === 'correct' ? '#3E9B6B' : state === 'wrong' ? '#E0A030' : accent.edge;
  const border =
    state === 'correct' ? '#3E9B6B' : state === 'wrong' ? '#E0A030' : accent.tint;
  const srSuffix =
    state === 'correct'
      ? '، إجابة صحيحة'
      : state === 'wrong'
        ? '، حاول مرة أخرى'
        : '';

  const animation = reduceMotion
    ? {}
    : state === 'correct'
      ? {
          scale: [1, 1.06, 1],
          transition: { duration: 0.42, ease: [0.22, 1, 0.36, 1] as const },
        }
      : state === 'wrong'
        ? {
            x: [0, -8, 8, -5, 5, 0],
            transition: { duration: 0.36, ease: 'easeInOut' as const },
          }
        : {};

  return (
    <motion.button
      type="button"
      onClick={onSelect}
      disabled={isLocked}
      aria-label={`${label}${srSuffix}`}
      animate={animation}
      whileHover={isLocked || reduceMotion ? undefined : { y: -2 }}
      whileTap={isLocked || reduceMotion ? undefined : { y: 3, scale: 0.98 }}
      style={{ '--edge': edge, borderColor: border } as CSSProperties}
      className={[
        'relative flex w-full items-center justify-center gap-3 overflow-visible rounded-[24px] border-[3px] font-bold',
        'shadow-[0_6px_0_var(--edge)] transition-[box-shadow,background-color] duration-150 ease-out',
        size === 'lg'
          ? 'min-h-[96px] px-4 text-[32px] md:min-h-[112px] md:text-[36px]'
          : 'min-h-[64px] px-3 text-[24px]',
        isLocked ? 'cursor-default' : 'active:shadow-[0_2px_0_var(--edge)]',
        stateClasses[state],
      ].join(' ')}
    >
      {state === 'correct' && !reduceMotion && (
        <>
          <motion.span
            aria-hidden="true"
            initial={{ scale: 0.92, opacity: 0.85 }}
            animate={{ scale: 1.12, opacity: 0 }}
            transition={{ duration: 0.55, ease: 'easeOut' }}
            className="pointer-events-none absolute inset-0 rounded-[24px] border-4 border-success"
          />
          {sparkleAngles.map((deg, idx) => (
            <motion.span
              key={deg}
              aria-hidden="true"
              initial={{ opacity: 1, y: 0, x: 0, scale: 0.4 }}
              animate={{
                opacity: 0,
                y: -26 - idx * 4,
                x: Math.sin((deg * Math.PI) / 180) * 42,
                scale: 1,
                rotate: deg,
              }}
              transition={{ duration: 0.6, ease: 'easeOut', delay: idx * 0.04 }}
              className="pointer-events-none absolute -top-2 text-[#E9B84A]"
            >
              <SparklesIcon className="h-5 w-5 fill-kid-sun" />
            </motion.span>
          ))}
        </>
      )}

      {state === 'correct' && (
        <motion.span
          initial={reduceMotion ? false : { scale: 0, rotate: -35 }}
          animate={{ scale: 1, rotate: 0 }}
          transition={{ type: 'spring', stiffness: 420, damping: 18 }}
          className="inline-flex shrink-0"
        >
          <CheckIcon className="h-7 w-7" strokeWidth={3} aria-hidden="true" />
        </motion.span>
      )}
      {state === 'wrong' && (
        <RotateCcwIcon className="h-6 w-6 shrink-0" aria-hidden="true" />
      )}
      <span className={isPlaceholder ? 'text-lg font-semibold text-ink-soft' : ''}>
        {label}
      </span>
    </motion.button>
  );
}
