import { CheckCircle2Icon, ClockIcon, GlobeIcon, LockIcon } from 'lucide-react';
import type { QuestionStatus } from '../../types/community';

export function QuestionStatusBadge({ status }: { status: QuestionStatus }) {
  if (status === 'published') {
    return (
      <span className="inline-flex items-center gap-1.5 rounded-full bg-success-tint px-3 py-1 text-sm font-bold text-success-ink">
        <GlobeIcon className="h-4 w-4" aria-hidden="true" />
        منشور في المجتمع
      </span>
    );
  }

  if (status === 'answered') {
    return (
      <span className="inline-flex items-center gap-1.5 rounded-full bg-primary-light px-3 py-1 text-sm font-bold text-primary">
        <CheckCircle2Icon className="h-4 w-4" aria-hidden="true" />
        تمت الإجابة (خاص)
      </span>
    );
  }

  return (
    <span className="inline-flex items-center gap-1.5 rounded-full bg-warning-tint px-3 py-1 text-sm font-bold text-warning-ink">
      <ClockIcon className="h-4 w-4" aria-hidden="true" />
      بانتظار الإجابة
    </span>
  );
}

export function VisibilityBadge({ isPublished }: { isPublished: boolean }) {
  return isPublished ? (
    <span className="inline-flex items-center gap-1 rounded-full bg-success-tint/70 px-2.5 py-0.5 text-xs font-bold text-success-ink">
      <GlobeIcon className="h-3.5 w-3.5" aria-hidden="true" />
      عام في المجتمع
    </span>
  ) : (
    <span className="inline-flex items-center gap-1 rounded-full bg-cream px-2.5 py-0.5 text-xs font-bold text-ink-soft">
      <LockIcon className="h-3.5 w-3.5" aria-hidden="true" />
      خاص
    </span>
  );
}
