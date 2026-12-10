import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  ClipboardListIcon,
  MessageCircleIcon,
  MessageSquarePlusIcon,
  ShieldCheckIcon,
  SparklesIcon,
  StethoscopeIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import { communityApi } from '../api/community';
import { ApiError } from '../api/client';
import type { CommunitySummary } from '../types/community';
import { communityCategories, getCategoryMeta } from '../components/community/categoryMeta';
import { toArabicDigits } from '../utils/numbers';

export function Communities() {
  const { user } = useAuth();
  const [communities, setCommunities] = useState<CommunitySummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    setLoading(true);
    setError('');
    communityApi
      .getCommunities()
      .then((data) => {
        if (active) setCommunities(data);
      })
      .catch((err) => {
        if (!active) return;
        setError(err instanceof ApiError ? err.message : 'تعذر تحميل أقسام المجتمع.');
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  const allowedKeys = new Set(communityCategories.map((c) => c.key.toLowerCase()));
  const filteredCommunities = communities.filter((c) =>
    allowedKeys.has(c.key.toLowerCase())
  );

  const items =
    filteredCommunities.length > 0
      ? filteredCommunities
      : communityCategories.map((c) => ({
          key: c.key,
          label: c.label,
          blurb: c.blurb,
          publishedCount: 0,
        }));

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[1100px] px-6 py-10">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h1 className="text-4xl font-bold text-ink">مجتمع يَسَّرْنَالَك</h1>
            <p className="mt-1 max-w-[640px] text-ink-soft">
              أسئلة أهالي حقيقية وإجابات موثّقة من أخصائيي المنصة حول عُسر القراءة والاستشارات العامة، مع حماية كاملة لخصوصية الأسرة.
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-3">
            {user?.role === 'parent' && (
              <>
                <Button to="/community/ask" variant="accent">
                  <MessageSquarePlusIcon aria-hidden="true" />
                  اسأل أخصائي
                </Button>
                <Button to="/community/my-questions" variant="secondary">
                  <ClipboardListIcon aria-hidden="true" />
                  أسئلتي
                </Button>
              </>
            )}
            {user?.role === 'specialist' && user.status === 'approved' && (
              <Button to="/specialist/questions" variant="primary">
                <StethoscopeIcon aria-hidden="true" />
                إدارة أسئلة الأخصائي
              </Button>
            )}
            <Button to="/community/feed" variant="ghost">
              <SparklesIcon aria-hidden="true" />
              كل الإجابات المنشورة
            </Button>
          </div>
        </div>

        <p className="mt-5 flex items-start gap-2 rounded-2xl border border-line bg-surface p-4 text-sm text-ink-soft">
          <ShieldCheckIcon className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
          كل سؤال يبدأ خاصًا بينك وبين الأخصائيين الموثّقين، ولا يظهر في المجتمع العام إلا بعد إجابة الأخصائي ونشره بدون أي بيانات شخصية لولي الأمر أو الطفل.
        </p>

        {error && (
          <p role="alert" className="mt-6 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loading ? (
          <div className="mt-8 grid gap-5 md:grid-cols-2">
            {[1, 2, 3, 4].map((n) => (
              <div
                key={n}
                className="h-44 animate-pulse rounded-card border border-line bg-surface p-6"
              />
            ))}
          </div>
        ) : (
          <ul className="mt-8 grid gap-5 md:grid-cols-2">
            {items.map((c) => {
              const meta = getCategoryMeta(c.key);
              const Icon = meta.icon;
              return (
                <li key={c.key}>
                  <Link
                    to={`/community/${c.key}`}
                    className="flex h-full flex-col rounded-card border border-line bg-surface p-6 shadow-soft transition-[transform,border-color] duration-200 hover:-translate-y-1 hover:border-primary"
                  >
                    <div className="flex items-start justify-between gap-3">
                      <span className="flex h-14 w-14 items-center justify-center rounded-2xl bg-primary-light text-primary">
                        <Icon className="h-7 w-7" aria-hidden="true" />
                      </span>
                      <span className="rounded-full bg-success-tint px-3 py-1 text-sm font-bold text-success-ink">
                        إجابات موثّقة
                      </span>
                    </div>
                    <h2 className="mt-4 text-2xl font-bold text-ink">{c.label || meta.label}</h2>
                    <p className="mt-1 flex-1 text-ink-soft">{c.blurb || meta.blurb}</p>
                    <p className="mt-4 flex items-center gap-2 text-sm font-semibold text-ink-soft">
                      <MessageCircleIcon className="h-4 w-4 text-primary" aria-hidden="true" />
                      {toArabicDigits(c.publishedCount)} سؤال وإجابة منشورة
                    </p>
                  </Link>
                </li>
              );
            })}
          </ul>
        )}
      </main>
    </div>
  );
}
