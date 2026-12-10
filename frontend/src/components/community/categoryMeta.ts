import {
  BookOpenIcon,
  MessageCircleQuestionIcon,
} from 'lucide-react';
import type { LucideIcon } from 'lucide-react';

export interface CategoryMeta {
  key: string;
  label: string;
  blurb: string;
  icon: LucideIcon;
}

export const communityCategories: CategoryMeta[] = [
  {
    key: 'dyslexia',
    label: 'عُسر القراءة',
    blurb: 'أهالي أطفال عندهم صعوبة في القراءة والتهجي. أسئلة وإجابات موثّقة من الأخصائيين.',
    icon: BookOpenIcon,
  },
  {
    key: 'general',
    label: 'استشارات عامة',
    blurb: 'أسئلة عامة حول دعم الطفل والتعلّم والتعامل الأسري اليومي.',
    icon: MessageCircleQuestionIcon,
  },
];

export function getCategoryMeta(key: string): CategoryMeta {
  return (
    communityCategories.find((c) => c.key.toLowerCase() === key.toLowerCase()) ?? {
      key,
      label: key,
      blurb: '',
      icon: MessageCircleQuestionIcon,
    }
  );
}

export function formatArabicDate(iso?: string | null): string {
  if (!iso) return '';
  return new Date(iso).toLocaleDateString('ar-EG', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  });
}
