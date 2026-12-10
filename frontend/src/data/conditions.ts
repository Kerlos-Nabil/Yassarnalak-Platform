import { BookOpenIcon } from 'lucide-react';
import type { DifficultyKey } from '../types/dashboard';

export const conditions: {
  key: DifficultyKey;
  label: string;
  blurb: string;
  icon: typeof BookOpenIcon;
}[] = [
  {
    key: 'dyslexia',
    label: 'عُسر القراءة',
    blurb: 'أهالي أطفال عندهم صعوبة في القراءة والتهجي. تجارب وأسئلة ونصايح من البيت.',
    icon: BookOpenIcon,
  },
];

export const conditionLabel = (k?: DifficultyKey) =>
  conditions.find((c) => c.key === k)?.label ?? 'عُسر القراءة';

export const severityLabels = { mild: 'خفيف', moderate: 'متوسط', severe: 'شديد' } as const;
