import { useCallback, useEffect, useState } from 'react';
import {
  CheckCircle2Icon,
  GlobeIcon,
  InboxIcon,
  MessageSquareTextIcon,
  SendIcon,
  ShieldAlertIcon,
} from 'lucide-react';
import { SpecialistLayout } from '../components/dashboard/SpecialistLayout';
import { Button } from '../components/ui/Button';
import { inputClass } from '../components/signup/Field';
import { communityApi } from '../api/community';
import { ApiError } from '../api/client';
import type { PagedResult, QuestionDetails, SpecialistQuestion } from '../types/community';
import {
  communityCategories,
  formatArabicDate,
  getCategoryMeta,
} from '../components/community/categoryMeta';
import { QuestionStatusBadge, VisibilityBadge } from '../components/community/QuestionStatusBadge';
import { Pagination } from '../components/community/Pagination';
import { toArabicDigits } from '../utils/numbers';

type Tab = 'open' | 'answered';
const PAGE_SIZE = 12;

export function SpecialistQuestionsPage() {
  const [tab, setTab] = useState<Tab>('open');
  const [categoryFilter, setCategoryFilter] = useState('');
  const [openPage, setOpenPage] = useState(1);
  const [answeredPage, setAnsweredPage] = useState(1);

  const [openData, setOpenData] = useState<PagedResult<SpecialistQuestion> | null>(null);
  const [answeredData, setAnsweredData] = useState<PagedResult<SpecialistQuestion> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');

  // Detail & Answer state
  const [selectedQuestion, setSelectedQuestion] = useState<QuestionDetails | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [answerBody, setAnswerBody] = useState('');
  const [answerError, setAnswerError] = useState('');
  const [answering, setAnswering] = useState(false);

  // Publish confirmation dialog state
  const [confirmPublishTarget, setConfirmPublishTarget] = useState<SpecialistQuestion | null>(null);
  const [publishingId, setPublishingId] = useState<string | null>(null);

  const loadOpen = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await communityApi.getOpenQuestions(categoryFilter, openPage, PAGE_SIZE);
      setOpenData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل الأسئلة الواردة.');
    } finally {
      setLoading(false);
    }
  }, [categoryFilter, openPage]);

  const loadAnswered = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await communityApi.getMyAnsweredQuestions(answeredPage, PAGE_SIZE);
      setAnsweredData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل الأسئلة المُجاب عنها.');
    } finally {
      setLoading(false);
    }
  }, [answeredPage]);

  useEffect(() => {
    if (tab === 'open') {
      loadOpen();
    } else {
      loadAnswered();
    }
  }, [tab, loadOpen, loadAnswered]);

  const openDetails = async (id: string) => {
    setDetailLoading(true);
    setAnswerBody('');
    setAnswerError('');
    setNotice('');
    try {
      const details = await communityApi.getQuestionDetails(id);
      setSelectedQuestion(details);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر فتح تفاصيل السؤال.');
    } finally {
      setDetailLoading(false);
    }
  };

  const handleAnswerSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedQuestion) return;

    const trimmed = answerBody.trim();
    if (trimmed.length < 5 || trimmed.length > 3000) {
      setAnswerError('الإجابة يجب أن تكون بين 5 و 3000 حرف.');
      return;
    }

    setAnswering(true);
    setAnswerError('');
    try {
      const updated = await communityApi.submitAnswer(selectedQuestion.id, trimmed);
      setSelectedQuestion(updated);
      setAnswerBody('');
      setNotice('تم حفظ إجابتك بنجاح. السؤال ما زال خاصًا حتى تختار «نشر في المجتمع».');
      // Remove from pending list locally and refresh answered list
      setOpenData((prev) =>
        prev
          ? {
              ...prev,
              totalCount: Math.max(0, prev.totalCount - 1),
              items: prev.items.filter((q) => q.id !== updated.id),
            }
          : prev
      );
    } catch (err) {
      setAnswerError(err instanceof ApiError ? err.message : 'تعذر إرسال الإجابة.');
    } finally {
      setAnswering(false);
    }
  };

  const confirmAndPublish = async () => {
    if (!confirmPublishTarget) return;
    const targetId = confirmPublishTarget.id;
    setPublishingId(targetId);
    setError('');
    try {
      const published = await communityApi.publishQuestion(targetId);
      setConfirmPublishTarget(null);
      setNotice('تم نشر السؤال والإجابة في المجتمع العام بنجاح.');

      if (selectedQuestion?.id === targetId) {
        setSelectedQuestion(published);
      }

      setAnsweredData((prev) =>
        prev
          ? {
              ...prev,
              items: prev.items.map((q) => (q.id === targetId ? published : q)),
            }
          : prev
      );
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر نشر السؤال في المجتمع.');
      setConfirmPublishTarget(null);
    } finally {
      setPublishingId(null);
    }
  };

  return (
    <SpecialistLayout>
      <main className="mx-auto max-w-[1280px] space-y-6 px-10 py-8">
        <header className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold text-ink">أسئلة الأهالي والمجتمع</h1>
            <p className="mt-1 text-ink-soft">
              راجع الأسئلة الخاصة الواردة من الأهالي، قدّم إجابتك المهنية، واختر نشر الإجابات المفيدة للمجتمع العام.
            </p>
          </div>
          <Button to="/community/feed" variant="secondary">
            <GlobeIcon aria-hidden="true" />
            عرض المجتمع العام
          </Button>
        </header>

        <div className="flex flex-wrap items-center gap-3 border-b border-line pb-4">
          <button
            type="button"
            onClick={() => {
              setTab('open');
              setNotice('');
            }}
            className={`inline-flex min-h-[44px] items-center gap-2 rounded-full px-5 font-bold transition-colors ${
              tab === 'open'
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
            }`}
          >
            <InboxIcon className="h-5 w-5" aria-hidden="true" />
            الأسئلة الواردة
            {openData && (
              <span className="rounded-full bg-white/20 px-2 py-0.5 text-xs">
                {toArabicDigits(openData.totalCount)}
              </span>
            )}
          </button>

          <button
            type="button"
            onClick={() => {
              setTab('answered');
              setNotice('');
            }}
            className={`inline-flex min-h-[44px] items-center gap-2 rounded-full px-5 font-bold transition-colors ${
              tab === 'answered'
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
            }`}
          >
            <MessageSquareTextIcon className="h-5 w-5" aria-hidden="true" />
            أسئلتي المُجاب عنها
          </button>
        </div>

        {notice && (
          <p role="status" className="rounded-2xl bg-success-tint px-4 py-3 text-sm font-bold text-success-ink">
            {notice}
          </p>
        )}

        {error && (
          <p role="alert" className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {tab === 'open' && (
          <div className="flex flex-wrap items-center gap-2">
            <span className="text-sm font-bold text-ink-soft">تصفية بالتصنيف:</span>
            <button
              type="button"
              onClick={() => {
                setCategoryFilter('');
                setOpenPage(1);
              }}
              className={`min-h-[38px] rounded-full px-4 text-sm font-bold transition-colors ${
                categoryFilter === ''
                  ? 'bg-primary text-white'
                  : 'border border-line bg-surface text-ink hover:border-primary'
              }`}
            >
              الكل
            </button>
            {communityCategories.map((c) => (
              <button
                key={c.key}
                type="button"
                onClick={() => {
                  setCategoryFilter(c.key);
                  setOpenPage(1);
                }}
                className={`min-h-[38px] rounded-full px-4 text-sm font-bold transition-colors ${
                  categoryFilter === c.key
                    ? 'bg-primary text-white'
                    : 'border border-line bg-surface text-ink hover:border-primary'
                }`}
              >
                {c.label}
              </button>
            ))}
          </div>
        )}

        <div className="grid gap-6 lg:grid-cols-[1.15fr_0.85fr]">
          {/* Left column: Questions list */}
          <section aria-label={tab === 'open' ? 'قائمة الأسئلة الواردة' : 'الأسئلة المُجاب عنها'}>
            {loading ? (
              <div className="space-y-4">
                {[1, 2, 3].map((n) => (
                  <div key={n} className="h-36 animate-pulse rounded-card border border-line bg-surface p-6" />
                ))}
              </div>
            ) : tab === 'open' ? (
              !openData || openData.items.length === 0 ? (
                <div className="rounded-card border border-line bg-surface p-8 text-center shadow-soft">
                  <p className="text-lg font-bold text-ink">لا توجد أسئلة بانتظار الإجابة حاليًا.</p>
                  <p className="mt-1 text-ink-soft">عندما يرسل أولياء الأمور أسئلة جديدة ستظهر هنا.</p>
                </div>
              ) : (
                <>
                  <ul className="space-y-4">
                    {openData.items.map((q) => {
                      const cat = getCategoryMeta(q.category);
                      const isSelected = selectedQuestion?.id === q.id;
                      return (
                        <li
                          key={q.id}
                          className={`rounded-card border bg-surface p-5 shadow-soft transition-colors ${
                            isSelected ? 'border-primary ring-2 ring-primary/15' : 'border-line'
                          }`}
                        >
                          <div className="flex flex-wrap items-center justify-between gap-2">
                            <span className="rounded-full bg-primary-light px-3 py-1 text-xs font-bold text-primary">
                              {cat.label}
                            </span>
                            <span className="text-xs text-ink-soft">
                              {formatArabicDate(q.createdAt)}
                            </span>
                          </div>
                          <h2 className="mt-3 text-lg font-bold text-ink">{q.title}</h2>
                          <p className="mt-1 line-clamp-2 text-sm text-ink-soft">{q.body}</p>
                          <div className="mt-4 flex items-center justify-between">
                            <QuestionStatusBadge status={q.status} />
                            <Button
                              type="button"
                              variant={isSelected ? 'primary' : 'secondary'}
                              onClick={() => openDetails(q.id)}
                            >
                              عرض والرد
                            </Button>
                          </div>
                        </li>
                      );
                    })}
                  </ul>
                  <Pagination
                    page={openData.page}
                    totalPages={openData.totalPages}
                    onPageChange={setOpenPage}
                  />
                </>
              )
            ) : !answeredData || answeredData.items.length === 0 ? (
              <div className="rounded-card border border-line bg-surface p-8 text-center shadow-soft">
                <p className="text-lg font-bold text-ink">لم تجب على أي أسئلة بعد.</p>
                <p className="mt-1 text-ink-soft">اختر سؤالًا من «الأسئلة الواردة» لإرسال إجابتك الأولى.</p>
              </div>
            ) : (
              <>
                <ul className="space-y-4">
                  {answeredData.items.map((q) => {
                    const cat = getCategoryMeta(q.category);
                    const isSelected = selectedQuestion?.id === q.id;
                    return (
                      <li
                        key={q.id}
                        className={`rounded-card border bg-surface p-5 shadow-soft transition-colors ${
                          isSelected ? 'border-primary ring-2 ring-primary/15' : 'border-line'
                        }`}
                      >
                        <div className="flex flex-wrap items-center justify-between gap-2">
                          <div className="flex flex-wrap items-center gap-2">
                            <span className="rounded-full bg-primary-light px-3 py-1 text-xs font-bold text-primary">
                              {cat.label}
                            </span>
                            <QuestionStatusBadge status={q.status} />
                            <VisibilityBadge isPublished={q.isPublished} />
                          </div>
                          <span className="text-xs text-ink-soft">
                            {formatArabicDate(q.createdAt)}
                          </span>
                        </div>
                        <h2 className="mt-3 text-lg font-bold text-ink">{q.title}</h2>
                        <p className="mt-1 line-clamp-2 text-sm text-ink-soft">{q.body}</p>
                        {q.answer && (
                          <p className="mt-3 rounded-xl bg-cream/80 p-3 text-sm text-ink">
                            <strong>إجابتك:</strong> {q.answer.body}
                          </p>
                        )}
                        <div className="mt-4 flex flex-wrap items-center justify-between gap-2">
                          <Button type="button" variant="ghost" onClick={() => openDetails(q.id)}>
                            التفاصيل
                          </Button>
                          {!q.isPublished && q.status === 'answered' ? (
                            <Button
                              type="button"
                              variant="accent"
                              disabled={publishingId === q.id}
                              onClick={() => setConfirmPublishTarget(q)}
                            >
                              <GlobeIcon aria-hidden="true" />
                              نشر في المجتمع
                            </Button>
                          ) : (
                            <span className="inline-flex items-center gap-1 text-sm font-bold text-success-ink">
                              <CheckCircle2Icon className="h-4 w-4" aria-hidden="true" />
                              منشور {q.publishedAt ? `(${formatArabicDate(q.publishedAt)})` : ''}
                            </span>
                          )}
                        </div>
                      </li>
                    );
                  })}
                </ul>
                <Pagination
                  page={answeredData.page}
                  totalPages={answeredData.totalPages}
                  onPageChange={setAnsweredPage}
                />
              </>
            )}
          </section>

          {/* Right column: Question detail & Answer / Publish panel */}
          <aside className="rounded-card border border-line bg-surface p-6 shadow-soft self-start sticky top-6">
            {detailLoading ? (
              <div className="h-56 animate-pulse rounded-2xl bg-cream" />
            ) : !selectedQuestion ? (
              <div className="py-12 text-center text-ink-soft">
                <p className="font-bold text-ink">اختر سؤالًا لعرض التفاصيل</p>
                <p className="mt-1 text-sm">
                  يمكنك قراءة السؤال كاملًا وكتابة الإجابة المهنية أو نشره للمجتمع بعد الإجابة.
                </p>
              </div>
            ) : (
              <div>
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <span className="rounded-full bg-primary-light px-3 py-1 text-xs font-bold text-primary">
                    {getCategoryMeta(selectedQuestion.category).label}
                  </span>
                  <QuestionStatusBadge status={selectedQuestion.status} />
                </div>

                <h2 className="mt-4 text-xl font-bold text-ink">{selectedQuestion.title}</h2>
                <p className="mt-1 text-xs text-ink-soft">
                  تاريخ الإرسال: {formatArabicDate(selectedQuestion.createdAt)} · هوية ولي الأمر مخفية لحماية الخصوصية
                </p>
                <p className="mt-3 whitespace-pre-wrap leading-relaxed text-ink-soft">
                  {selectedQuestion.body}
                </p>

                {selectedQuestion.answer ? (
                  <div className="mt-5 space-y-4 border-t border-line pt-4">
                    <div className="rounded-2xl bg-cream/80 p-4">
                      <p className="text-xs font-bold text-primary">الإجابة المسجلة ({selectedQuestion.answer.specialistName})</p>
                      <p className="mt-2 whitespace-pre-wrap text-ink">{selectedQuestion.answer.body}</p>
                    </div>

                    {selectedQuestion.status === 'answered' && !selectedQuestion.isPublished ? (
                      <div className="rounded-2xl border border-primary/20 bg-primary-light/40 p-4">
                        <p className="text-sm font-bold text-ink">هل ترغب في مشاركة هذه الإجابة مع باقي الأهالي؟</p>
                        <p className="mt-1 text-xs text-ink-soft">
                          النشر اختياري وصريح: عند النشر سيظهر السؤال وإجابتك في المجتمع العام بدون أي بيانات لولي الأمر.
                        </p>
                        <Button
                          type="button"
                          variant="accent"
                          fullWidth
                          className="mt-3"
                          disabled={publishingId === selectedQuestion.id}
                          onClick={() => setConfirmPublishTarget(selectedQuestion)}
                        >
                          <GlobeIcon aria-hidden="true" />
                          نشر في المجتمع
                        </Button>
                      </div>
                    ) : (
                      <p className="inline-flex items-center gap-2 text-sm font-bold text-success-ink">
                        <CheckCircle2Icon className="h-5 w-5" aria-hidden="true" />
                        هذا السؤال منشور حاليًا في المجتمع العام.
                      </p>
                    )}
                  </div>
                ) : (
                  <form onSubmit={handleAnswerSubmit} noValidate className="mt-5 space-y-3 border-t border-line pt-4">
                    <label htmlFor="specialist-answer" className="block text-base font-bold text-ink">
                      اكتب إجابتك المهنية
                    </label>
                    <textarea
                      id="specialist-answer"
                      className={`${inputClass} min-h-[150px] py-3`}
                      value={answerBody}
                      onChange={(e) => {
                        setAnswerBody(e.target.value);
                        setAnswerError('');
                      }}
                      placeholder="قدّم توجيهًا عمليًا وواضحًا لولي الأمر..."
                    />
                    {answerError && (
                      <p role="alert" className="text-sm font-semibold text-error">
                        {answerError}
                      </p>
                    )}
                    <p className="text-xs text-ink-soft">
                      ملاحظة: إرسال الإجابة يحفظها بشكل خاص لولي الأمر فقط ولا ينشرها تلقائيًا في المجتمع.
                    </p>
                    <Button type="submit" variant="primary" fullWidth disabled={answering}>
                      <SendIcon aria-hidden="true" />
                      {answering ? 'جاري حفظ الإجابة…' : 'إرسال الإجابة'}
                    </Button>
                  </form>
                )}
              </div>
            )}
          </aside>
        </div>

        {/* Publish confirmation dialog */}
        {confirmPublishTarget && (
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="publish-dialog-title"
            className="fixed inset-0 z-50 flex items-center justify-center bg-ink/40 p-4 backdrop-blur-sm"
          >
            <div className="w-full max-w-[480px] rounded-card border border-line bg-surface p-6 shadow-xl">
              <div className="flex items-center gap-3">
                <span className="flex h-12 w-12 items-center justify-center rounded-2xl bg-warning-tint text-warning-ink">
                  <ShieldAlertIcon className="h-6 w-6" aria-hidden="true" />
                </span>
                <h3 id="publish-dialog-title" className="text-xl font-bold text-ink">
                  تأكيد النشر في المجتمع
                </h3>
              </div>
              <p className="mt-4 text-ink-soft">
                هل أنت متأكد من نشر السؤال <strong>«{confirmPublishTarget.title}»</strong> وإجابتك في المجتمع العام؟
              </p>
              <p className="mt-2 rounded-xl bg-cream p-3 text-sm text-ink-soft">
                سيصبح السؤال والإجابة مرئيين لجميع أولياء الأمور في قسم <strong>{getCategoryMeta(confirmPublishTarget.category).label}</strong>، مع إخفاء بيانات ولي الأمر والطفل بالكامل.
              </p>
              <div className="mt-6 flex flex-wrap justify-end gap-3">
                <Button
                  type="button"
                  variant="ghost"
                  disabled={publishingId === confirmPublishTarget.id}
                  onClick={() => setConfirmPublishTarget(null)}
                >
                  إلغاء
                </Button>
                <Button
                  type="button"
                  variant="accent"
                  disabled={publishingId === confirmPublishTarget.id}
                  onClick={confirmAndPublish}
                >
                  <GlobeIcon aria-hidden="true" />
                  {publishingId === confirmPublishTarget.id ? 'جاري النشر…' : 'تأكيد النشر'}
                </Button>
              </div>
            </div>
          </div>
        )}
      </main>
    </SpecialistLayout>
  );
}
