import { BadgeCheckIcon, HeartIcon, MessageSquareQuoteIcon } from 'lucide-react';
import type { CommunityQuestionFeedItem } from '../../types/community';
import { formatArabicDate, getCategoryMeta } from './categoryMeta';
import { toArabicDigits } from '../../utils/numbers';

interface CommunityBubbleCardProps {
  item: CommunityQuestionFeedItem;
  canLike: boolean;
  likePending?: boolean;
  onToggleLike: (questionId: string) => void;
}

export function CommunityBubbleCard({
  item,
  canLike,
  likePending = false,
  onToggleLike,
}: CommunityBubbleCardProps) {
  const category = getCategoryMeta(item.category);
  const CategoryIcon = category.icon;

  return (
    <li className="rounded-card border border-line bg-surface p-6 shadow-soft transition-[border-color,box-shadow] duration-200 hover:border-primary/40">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <span className="inline-flex items-center gap-2 rounded-full bg-primary-light px-3.5 py-1 text-sm font-bold text-primary">
          <CategoryIcon className="h-4 w-4" aria-hidden="true" />
          {category.label}
        </span>
        <span className="text-sm text-ink-soft">
          نُشر في {formatArabicDate(item.publishedAt)}
        </span>
      </div>

      <h2 className="mt-4 text-xl font-bold leading-snug text-ink">{item.title}</h2>
      <p className="mt-2 whitespace-pre-wrap leading-relaxed text-ink-soft">{item.body}</p>

      <div className="mt-5 rounded-2xl border border-primary/15 bg-cream/80 p-4">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <span className="inline-flex items-center gap-2 font-bold text-ink">
            <span
              aria-hidden="true"
              className="flex h-8 w-8 items-center justify-center rounded-full bg-primary text-sm font-bold text-white"
            >
              {item.answer.specialistName.trim().charAt(0)}
            </span>
            <span>{item.answer.specialistName}</span>
            <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-2.5 py-0.5 text-xs font-bold text-success-ink">
              <BadgeCheckIcon className="h-3.5 w-3.5" aria-hidden="true" />
              أخصائي موثّق
            </span>
          </span>
          <span className="inline-flex items-center gap-1 text-xs font-semibold text-ink-soft">
            <MessageSquareQuoteIcon className="h-4 w-4 text-primary" aria-hidden="true" />
            إجابة الأخصائي
          </span>
        </div>
        <p className="mt-3 whitespace-pre-wrap leading-relaxed text-ink">
          {item.answer.body}
        </p>
      </div>

      <div className="mt-4 flex items-center justify-between border-t border-line pt-3">
        {canLike ? (
          <button
            type="button"
            disabled={likePending}
            aria-pressed={item.likedByMe}
            onClick={() => onToggleLike(item.id)}
            className={`inline-flex min-h-[44px] items-center gap-2 rounded-full px-4 font-bold transition-colors duration-200 disabled:opacity-60 ${
              item.likedByMe
                ? 'bg-error-tint text-error'
                : 'text-ink-soft hover:bg-primary-light hover:text-primary'
            }`}
          >
            <HeartIcon
              className={`h-5 w-5 ${item.likedByMe ? 'fill-current' : ''}`}
              aria-hidden="true"
            />
            <span>{toArabicDigits(item.likeCount)}</span>
            <span className="text-sm">{item.likedByMe ? 'أعجبني' : 'إعجاب'}</span>
          </button>
        ) : (
          <span className="inline-flex min-h-[44px] items-center gap-2 px-2 text-sm font-bold text-ink-soft">
            <HeartIcon className="h-5 w-5 text-primary" aria-hidden="true" />
            <span>{toArabicDigits(item.likeCount)} إعجاب</span>
          </span>
        )}
        <span className="text-xs text-ink-soft">توجيه إرشادي من متخصص</span>
      </div>
    </li>
  );
}
