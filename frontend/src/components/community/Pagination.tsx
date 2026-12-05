import { ChevronLeftIcon, ChevronRightIcon } from 'lucide-react';
import { toArabicDigits } from '../../utils/numbers';

interface PaginationProps {
  page: number;
  totalPages: number;
  onPageChange: (nextPage: number) => void;
}

export function Pagination({ page, totalPages, onPageChange }: PaginationProps) {
  if (totalPages <= 1) return null;

  const pages = Array.from({ length: totalPages }, (_, i) => i + 1);

  return (
    <nav aria-label="ترقيم الصفحات" className="mt-8 flex items-center justify-center gap-2">
      <button
        type="button"
        disabled={page <= 1}
        onClick={() => onPageChange(page - 1)}
        className="inline-flex min-h-[44px] items-center gap-1 rounded-full border border-line bg-surface px-4 text-sm font-bold text-ink transition-colors hover:border-primary hover:text-primary disabled:pointer-events-none disabled:opacity-45"
      >
        <ChevronRightIcon className="h-4 w-4" aria-hidden="true" />
        السابق
      </button>

      <div className="flex items-center gap-1">
        {pages.map((p) => (
          <button
            key={p}
            type="button"
            aria-current={p === page ? 'page' : undefined}
            onClick={() => onPageChange(p)}
            className={`flex h-11 min-w-[44px] items-center justify-center rounded-full px-3 text-sm font-bold transition-colors ${
              p === page
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
            }`}
          >
            {toArabicDigits(p)}
          </button>
        ))}
      </div>

      <button
        type="button"
        disabled={page >= totalPages}
        onClick={() => onPageChange(page + 1)}
        className="inline-flex min-h-[44px] items-center gap-1 rounded-full border border-line bg-surface px-4 text-sm font-bold text-ink transition-colors hover:border-primary hover:text-primary disabled:pointer-events-none disabled:opacity-45"
      >
        التالي
        <ChevronLeftIcon className="h-4 w-4" aria-hidden="true" />
      </button>
    </nav>
  );
}
