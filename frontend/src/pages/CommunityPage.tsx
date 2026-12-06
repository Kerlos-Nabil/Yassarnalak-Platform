import { useCallback, useEffect, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import {
  ArrowRightIcon,
  ClipboardListIcon,
  MessageSquarePlusIcon,
  SparklesIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import { communityApi } from '../api/community';
import { ApiError } from '../api/client';
import type { CommunityQuestionFeedItem, PagedResult } from '../types/community';
import { communityCategories, getCategoryMeta } from '../components/community/categoryMeta';
import { CommunityBubbleCard } from '../components/community/CommunityBubbleCard';
import { Pagination } from '../components/community/Pagination';

const PAGE_SIZE = 12;

export function CommunityPage() {
  const { key = 'feed' } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();

  const isAllFeed = key === 'feed';
  const validCategory = communityCategories.find((c) => c.key === key);

  const [page, setPage] = useState(1);
  const [feed, setFeed] = useState<PagedResult<CommunityQuestionFeedItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [likingId, setLikingId] = useState<string | null>(null);

  const selectedCategory = isAllFeed ? '' : validCategory?.key ?? '';

  useEffect(() => {
    setPage(1);
  }, [selectedCategory]);

  const loadFeed = useCallback(async () => {
    if (!isAllFeed && !validCategory) return;
    setLoading(true);
    setError('');
    try {
      const data = await communityApi.getPublicQuestions(selectedCategory, page, PAGE_SIZE);
      setFeed(data);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل منشورات المجتمع.');
    } finally {
      setLoading(false);
    }
  }, [isAllFeed, validCategory, selectedCategory, page]);

  useEffect(() => {
    loadFeed();
  }, [loadFeed]);

  if (!isAllFeed && !validCategory) {
    return <Navigate to="/community" replace />;
  }
  if (!user) return null;

  const canLike = user.role === 'parent';
  const meta = validCategory ? getCategoryMeta(validCategory.key) : null;
  const Icon = meta?.icon ?? SparklesIcon;

  const handleToggleLike = async (questionId: string) => {
    if (!canLike || likingId) return;
    setLikingId(questionId);
    try {
      const res = await communityApi.toggleLike(questionId);
      setFeed((prev) =>
        prev
          ? {
              ...prev,
              items: prev.items.map((item) =>
                item.id === questionId
                  ? { ...item, likedByMe: res.liked, likeCount: res.likeCount }
                  : item
              ),
            }
          : prev
      );
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحديث الإعجاب.');
    } finally {
      setLikingId(null);
    }
  };

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[820px] px-6 py-10">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <Link
            to="/community"
            className="inline-flex min-h-[44px] items-center gap-2 font-bold text-primary hover:underline"
          >
            <ArrowRightIcon className="h-5 w-5" aria-hidden="true" />
            كل أقسام المجتمع
          </Link>

          {user.role === 'parent' && (
            <div className="flex flex-wrap items-center gap-2">
              <Button to="/community/my-questions" variant="secondary">
                <ClipboardListIcon aria-hidden="true" />
                أسئلتي
              </Button>
              <Button to="/community/ask" variant="accent">
                <MessageSquarePlusIcon aria-hidden="true" />
                اسأل أخصائي
              </Button>
            </div>
          )}
        </div>

        <header className="mt-4 flex items-center gap-4">
          <span className="flex h-16 w-16 shrink-0 items-center justify-center rounded-2xl bg-primary-light text-primary">
            <Icon className="h-8 w-8" aria-hidden="true" />
          </span>
          <div>
            <h1 className="text-3xl font-bold text-ink">
              {meta ? `مجتمع ${meta.label}` : 'المجتمع العام — كل الإجابات المنشورة'}
            </h1>
            <p className="text-ink-soft">
              {meta?.blurb ?? 'تصفّح الأسئلة والإجابات التي نشرها الأخصائيون الموثّقون لمساعدة جميع الأهالي.'}
            </p>
          </div>
        </header>

        <div className="mt-6 flex flex-wrap gap-2" role="navigation" aria-label="تصفية حسب القسم">
          <button
            type="button"
            onClick={() => navigate('/community/feed')}
            className={`min-h-[40px] rounded-full px-4 text-sm font-bold transition-colors ${
              isAllFeed
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
            }`}
          >
            الكل
          </button>
          {communityCategories.map((c) => (
            <button
              key={c.key}
              type="button"
              onClick={() => navigate(`/community/${c.key}`)}
              className={`min-h-[40px] rounded-full px-4 text-sm font-bold transition-colors ${
                selectedCategory === c.key
                  ? 'bg-primary text-white'
                  : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
              }`}
            >
              {c.label}
            </button>
          ))}
        </div>

        <p className="mt-5 rounded-2xl border border-line bg-surface p-4 text-sm text-ink-soft">
          هذه الإجابات إرشادية من أخصائيي المنصة وليست بديلًا عن التقييم الفردي المباشر. لا يتم عرض أي معلومات شخصية عن ولي الأمر أو الطفل.
        </p>

        {error && (
          <p role="alert" className="mt-6 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loading ? (
          <div className="mt-6 space-y-5">
            {[1, 2, 3].map((n) => (
              <div
                key={n}
                className="h-52 animate-pulse rounded-card border border-line bg-surface p-6"
              />
            ))}
          </div>
        ) : !feed || feed.items.length === 0 ? (
          <div className="mt-8 rounded-card border border-line bg-surface p-8 text-center shadow-soft">
            <p className="text-lg font-bold text-ink">لا توجد أسئلة منشورة في هذا القسم حتى الآن.</p>
            <p className="mt-1 text-ink-soft">
              يمكنك إرسال سؤالك الخاص للأخصائيين وسيردّون عليك في قسم «أسئلتي».
            </p>
            {user.role === 'parent' && (
              <Button to="/community/ask" variant="accent" className="mt-5">
                <MessageSquarePlusIcon aria-hidden="true" />
                أرسل سؤالًا جديدًا
              </Button>
            )}
          </div>
        ) : (
          <>
            <ul className="mt-6 space-y-5">
              {feed.items.map((item) => (
                <CommunityBubbleCard
                  key={item.id}
                  item={item}
                  canLike={canLike}
                  likePending={likingId === item.id}
                  onToggleLike={handleToggleLike}
                />
              ))}
            </ul>
            <Pagination
              page={feed.page}
              totalPages={feed.totalPages}
              onPageChange={(nextPage) => setPage(nextPage)}
            />
          </>
        )}
      </main>
    </div>
  );
}
