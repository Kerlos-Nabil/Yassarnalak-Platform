import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  ArrowRightIcon,
  BadgeCheckIcon,
  EyeIcon,
  MessageSquarePlusIcon,
  MessageSquareQuoteIcon,
  XIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { communityApi } from '../api/community';
import { ApiError } from '../api/client';
import type { MyQuestion, PagedResult, QuestionDetails } from '../types/community';
import { formatArabicDate, getCategoryMeta } from '../components/community/categoryMeta';
import { QuestionStatusBadge, VisibilityBadge } from '../components/community/QuestionStatusBadge';
import { Pagination } from '../components/community/Pagination';

const PAGE_SIZE = 12;

export function MyQuestionsPage() {
  const [page, setPage] = useState(1);
  const [data, setData] = useState<PagedResult<MyQuestion> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [selectedDetails, setSelectedDetails] = useState<QuestionDetails | null>(null);
  const [loadingDetails, setLoadingDetails] = useState(false);

  const openQuestionDetails = async (questionId: string) => {
    setLoadingDetails(true);
    setError('');
    try {
      const details = await communityApi.getQuestionDetails(questionId);
      setSelectedDetails(details);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل تفاصيل السؤال.');
    } finally {
      setLoadingDetails(false);
    }
  };

  const loadQuestions = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await communityApi.getMyQuestions(page, PAGE_SIZE);
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل أسئلتك.');
    } finally {
      setLoading(false);
    }
  }, [page]);

  useEffect(() => {
    loadQuestions();
  }, [loadQuestions]);

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[880px] px-6 py-10">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <Link
            to="/community"
            className="inline-flex min-h-[44px] items-center gap-2 font-bold text-primary hover:underline"
          >
            <ArrowRightIcon className="h-5 w-5" aria-hidden="true" />
            العودة إلى المجتمع
          </Link>
          <Button to="/community/ask" variant="accent">
            <MessageSquarePlusIcon aria-hidden="true" />
            سؤال جديد
          </Button>
        </div>

        <header className="mt-4">
          <h1 className="text-3xl font-bold text-ink">أسئلتي</h1>
          <p className="mt-1 text-ink-soft">
            تابع أسئلتك الخاصة وردود الأخصائيين وحالة نشر كل سؤال في المجتمع.
          </p>
        </header>

        {error && (
          <p role="alert" className="mt-6 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loading ? (
          <div className="mt-6 space-y-4">
            {[1, 2, 3].map((n) => (
              <div
                key={n}
                className="h-44 animate-pulse rounded-card border border-line bg-surface p-6"
              />
            ))}
          </div>
        ) : !data || data.items.length === 0 ? (
          <div className="mt-8 rounded-card border border-line bg-surface p-8 text-center shadow-soft">
            <p className="text-lg font-bold text-ink">لم ترسل أي أسئلة حتى الآن.</p>
            <p className="mt-1 text-ink-soft">
              أرسل أول سؤال للأخصائيين الموثّقين وسيصل الرد هنا بشكل خاص.
            </p>
            <Button to="/community/ask" variant="accent" className="mt-5">
              <MessageSquarePlusIcon aria-hidden="true" />
              اسأل أخصائي الآن
            </Button>
          </div>
        ) : (
          <>
            <ul className="mt-6 space-y-5">
              {data.items.map((q) => {
                const cat = getCategoryMeta(q.category);
                const CatIcon = cat.icon;
                return (
                  <li
                    key={q.id}
                    className="rounded-card border border-line bg-surface p-6 shadow-soft"
                  >
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="inline-flex items-center gap-1.5 rounded-full bg-primary-light px-3 py-1 text-sm font-bold text-primary">
                          <CatIcon className="h-4 w-4" aria-hidden="true" />
                          {cat.label}
                        </span>
                        <QuestionStatusBadge status={q.status} />
                        <VisibilityBadge isPublished={q.isPublished} />
                      </div>
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="text-sm text-ink-soft">
                          أُرسل في {formatArabicDate(q.createdAt)}
                        </span>
                        <button
                          type="button"
                          onClick={() => openQuestionDetails(q.id)}
                          disabled={loadingDetails}
                          className="inline-flex min-h-[36px] items-center gap-1 rounded-full border border-line bg-cream px-3 text-xs font-bold text-ink transition-colors hover:border-primary hover:text-primary disabled:opacity-50"
                        >
                          <EyeIcon className="h-3.5 w-3.5" aria-hidden="true" />
                          التفاصيل
                        </button>
                      </div>
                    </div>

                    <h2 className="mt-4 text-xl font-bold text-ink">{q.title}</h2>
                    <p className="mt-2 whitespace-pre-wrap leading-relaxed text-ink-soft">
                      {q.body}
                    </p>

                    {q.answer ? (
                      <div className="mt-5 rounded-2xl border border-primary/15 bg-cream/80 p-4">
                        <div className="flex flex-wrap items-center justify-between gap-2">
                          <span className="inline-flex items-center gap-2 font-bold text-ink">
                            <span>{q.answer.specialistName}</span>
                            <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-2.5 py-0.5 text-xs font-bold text-success-ink">
                              <BadgeCheckIcon className="h-3.5 w-3.5" aria-hidden="true" />
                              أخصائي موثّق
                            </span>
                          </span>
                          <span className="inline-flex items-center gap-1 text-xs text-ink-soft">
                            <MessageSquareQuoteIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                            تمت الإجابة في {formatArabicDate(q.answer.createdAt)}
                          </span>
                        </div>
                        <p className="mt-3 whitespace-pre-wrap leading-relaxed text-ink">
                          {q.answer.body}
                        </p>
                      </div>
                    ) : (
                      <p className="mt-4 rounded-2xl bg-cream/70 px-4 py-3 text-sm text-ink-soft">
                        سؤالك قيد المراجعة من الأخصائيين الموثّقين، وسيظهر الرد هنا فور إضافته.
                      </p>
                    )}

                    {q.isPublished && q.publishedAt && (
                      <div className="mt-3 flex items-center justify-between text-xs text-ink-soft">
                        <span>نُشر في المجتمع العام بتاريخ {formatArabicDate(q.publishedAt)} دون إظهار بياناتك.</span>
                        <Link
                          to={`/community/${q.category}`}
                          className="font-bold text-primary hover:underline"
                        >
                          عرض في المجتمع
                        </Link>
                      </div>
                    )}
                  </li>
                );
              })}
            </ul>
            <Pagination
              page={data.page}
              totalPages={data.totalPages}
              onPageChange={(nextPage) => setPage(nextPage)}
            />
          </>
        )}
      </main>

      {selectedDetails && (
        <div
          role="dialog"
          aria-modal="true"
          aria-labelledby="my-question-detail-title"
          className="fixed inset-0 z-50 flex items-center justify-center bg-ink/40 p-4 backdrop-blur-sm"
          onClick={() => setSelectedDetails(null)}
        >
          <div
            className="w-full max-w-xl rounded-card border border-line bg-surface p-6 shadow-xl"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="flex items-start justify-between gap-3">
              <div className="flex flex-wrap items-center gap-2">
                <span className="rounded-full bg-primary-light px-3 py-1 text-xs font-bold text-primary">
                  {getCategoryMeta(selectedDetails.category).label}
                </span>
                <QuestionStatusBadge status={selectedDetails.status} />
                <VisibilityBadge isPublished={selectedDetails.isPublished} />
              </div>
              <button
                type="button"
                onClick={() => setSelectedDetails(null)}
                className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                aria-label="إغلاق"
              >
                <XIcon className="h-5 w-5" />
              </button>
            </div>

            <h2 id="my-question-detail-title" className="mt-4 text-2xl font-bold text-ink">
              {selectedDetails.title}
            </h2>
            <p className="mt-1 text-xs text-ink-soft">
              تاريخ الإرسال: {formatArabicDate(selectedDetails.createdAt)}
            </p>
            <p className="mt-3 whitespace-pre-wrap leading-relaxed text-ink-soft">
              {selectedDetails.body}
            </p>

            {selectedDetails.answer ? (
              <div className="mt-5 rounded-2xl border border-primary/15 bg-cream/80 p-4">
                <p className="text-xs font-bold text-primary">
                  رد الأخصائي: {selectedDetails.answer.specialistName}
                </p>
                <p className="mt-2 whitespace-pre-wrap leading-relaxed text-ink">
                  {selectedDetails.answer.body}
                </p>
              </div>
            ) : (
              <p className="mt-5 rounded-2xl bg-cream/70 px-4 py-3 text-sm text-ink-soft">
                بانتظار رد الأخصائي.
              </p>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
