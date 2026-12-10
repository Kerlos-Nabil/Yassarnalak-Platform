import { useCallback, useEffect, useState } from 'react';
import {
  AwardIcon,
  CrownIcon,
  FlameIcon,
  MedalIcon,
  RefreshCwIcon,
  SparklesIcon,
  StarIcon,
  TrophyIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import { leaderboardApi, type LeaderboardEntry, type LeaderboardResponse } from '../api/leaderboard';
import { toArabicDigits } from '../utils/numbers';

interface PodiumStyle {
  badgeBg: string;
  border: string;
  cardBg: string;
  ring: string;
  label: string;
  orderClass: string;
  elevateClass: string;
}

const PODIUM_STYLES: Record<number, PodiumStyle> = {
  1: {
    badgeBg: 'bg-gradient-to-br from-[#F7C948] to-[#E59E1B] text-[#3B2500]',
    border: 'border-[#F2B729]',
    cardBg: 'bg-gradient-to-b from-[#FFF9E6] to-white',
    ring: 'ring-2 ring-[#F2B729]/30',
    label: 'المركز الأول',
    orderClass: 'order-1 md:order-2',
    elevateClass: 'md:-translate-y-4',
  },
  2: {
    badgeBg: 'bg-gradient-to-br from-[#E2E8F0] to-[#94A3B8] text-[#1E293B]',
    border: 'border-[#CBD5E1]',
    cardBg: 'bg-gradient-to-b from-[#F8FAFC] to-white',
    ring: '',
    label: 'المركز الثاني',
    orderClass: 'order-2 md:order-1',
    elevateClass: '',
  },
  3: {
    badgeBg: 'bg-gradient-to-br from-[#F1C39B] to-[#C87D4B] text-[#3D1D08]',
    border: 'border-[#E2A87E]',
    cardBg: 'bg-gradient-to-b from-[#FDF5EE] to-white',
    ring: '',
    label: 'المركز الثالث',
    orderClass: 'order-3 md:order-3',
    elevateClass: '',
  },
};

function PodiumIcon({ rank }: { rank: number }) {
  if (rank === 1) return <CrownIcon className="h-6 w-6" aria-hidden="true" />;
  if (rank === 2) return <AwardIcon className="h-5 w-5" aria-hidden="true" />;
  return <MedalIcon className="h-5 w-5" aria-hidden="true" />;
}

function ChildAvatar({ name, avatar, size = 'md' }: { name: string; avatar: string | null; size?: 'md' | 'lg' }) {
  const dims = size === 'lg' ? 'h-16 w-16 text-2xl' : 'h-11 w-11 text-lg';
  if (avatar) {
    return (
      <img
        src={avatar}
        alt={name}
        className={`${dims} rounded-2xl border border-line object-cover`}
      />
    );
  }
  return (
    <span
      aria-hidden="true"
      className={`flex ${dims} items-center justify-center rounded-2xl bg-kid-sun/70 font-bold text-ink`}
    >
      {name.trim().charAt(0) || '؟'}
    </span>
  );
}

function PodiumCard({ entry, isChildViewer }: { entry: LeaderboardEntry; isChildViewer: boolean }) {
  const style = PODIUM_STYLES[entry.rank] ?? PODIUM_STYLES[3];

  return (
    <article
      className={`relative flex flex-col items-center rounded-[28px] border-2 p-6 text-center shadow-soft transition-transform ${style.cardBg} ${style.border} ${style.ring} ${style.orderClass} ${style.elevateClass}`}
    >
      <div
        className={`inline-flex items-center gap-1.5 rounded-full px-3.5 py-1 text-xs font-extrabold shadow-sm ${style.badgeBg}`}
      >
        <PodiumIcon rank={entry.rank} />
        <span>{style.label}</span>
      </div>

      <div className="mt-4 relative">
        <ChildAvatar name={entry.displayName} avatar={entry.avatar} size="lg" />
        <span className="absolute -bottom-2 -left-2 flex h-7 w-7 items-center justify-center rounded-full border-2 border-white bg-ink text-xs font-extrabold text-white">
          {toArabicDigits(entry.rank)}
        </span>
      </div>

      <h3 className="mt-4 text-lg font-extrabold text-ink line-clamp-1">
        {entry.displayName}
      </h3>

      {entry.isMine && (
        <span className="mt-1 inline-flex items-center gap-1 rounded-full bg-primary-light px-2.5 py-0.5 text-xs font-bold text-primary">
          <SparklesIcon className="h-3.5 w-3.5" aria-hidden="true" />
          {isChildViewer ? 'أنت هنا!' : 'من أبطالك'}
        </span>
      )}

      <div className="mt-4 flex flex-wrap items-center justify-center gap-2">
        <span className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun px-3.5 py-1 text-sm font-extrabold text-ink">
          <StarIcon className="h-4 w-4 fill-ink" aria-hidden="true" />
          {toArabicDigits(entry.points)} نقطة
        </span>
        <span className="inline-flex items-center gap-1 rounded-full bg-[#FFF0E6] px-3 py-1 text-xs font-bold text-[#C2410C]">
          <FlameIcon className="h-3.5 w-3.5 fill-[#F97316] text-[#EA580C]" aria-hidden="true" />
          {toArabicDigits(entry.currentStreak)} يوم
        </span>
      </div>
    </article>
  );
}

export function Leaderboard() {
  const { user } = useAuth();
  const isChildViewer = user?.role === 'child';
  const [data, setData] = useState<LeaderboardResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadLeaderboard = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const result = await leaderboardApi.getLeaderboard(20);
      setData(result);
    } catch {
      setError('تعذر تحميل لوحة المتصدرين الآن.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadLeaderboard();
  }, [loadLeaderboard]);

  return (
    <div dir="rtl" lang="ar" className="min-h-screen bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-5xl px-4 py-8 md:py-10">
        <section className="rounded-[32px] border border-line bg-gradient-to-l from-[#FFF8E1] via-surface to-[#EAF6F2] p-6 shadow-card md:p-8">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div className="flex items-center gap-4">
              <span className="flex h-16 w-16 shrink-0 items-center justify-center rounded-2xl bg-kid-sun text-ink shadow-sm">
                <TrophyIcon className="h-8 w-8" aria-hidden="true" />
              </span>
              <div>
                <h1 className="text-2xl font-extrabold text-ink md:text-3xl">
                  لوحة المتصدرين
                </h1>
                <p className="mt-1 text-sm text-ink-soft md:text-base">
                  كل مهمة ينجزها البطل تمنحه <strong className="text-ink">+٣ نقاط</strong> وتحافظ على سلسلته اليومية
                  {data && data.totalRankedChildren > 0
                    ? ` — بمشاركة ${toArabicDigits(data.totalRankedChildren)} بطل`
                    : ''}
                </p>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-2.5">
              <Button variant="secondary" size="md" onClick={loadLeaderboard} disabled={loading}>
                <RefreshCwIcon className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} aria-hidden="true" />
                تحديث
              </Button>
              <Button variant="primary" size="md" to={isChildViewer ? '/child' : '/exercise'}>
                {isChildViewer ? 'تماريني' : 'ابدأ تمريناً (+٣ نقاط)'}
              </Button>
            </div>
          </div>
        </section>

        {loading && (
          <div className="mt-8 space-y-6">
            <div className="grid gap-4 md:grid-cols-3">
              {[0, 1, 2].map((i) => (
                <div key={i} className="h-56 animate-pulse rounded-[28px] border border-line bg-surface p-6" />
              ))}
            </div>
            <div className="h-72 animate-pulse rounded-card border border-line bg-surface p-6" />
          </div>
        )}

        {!loading && error && (
          <section className="mt-8 rounded-card border border-line bg-surface p-8 text-center shadow-card">
            <p className="text-lg font-bold text-ink">{error}</p>
            <Button variant="primary" className="mt-4" onClick={loadLeaderboard}>
              إعادة المحاولة
            </Button>
          </section>
        )}

        {!loading && !error && data && (
          <>
            {data.myChildren.length > 0 && (
              <section className="mt-6 rounded-card border border-primary/30 bg-primary-light/40 p-5 shadow-soft">
                <div className="flex items-center gap-2 text-sm font-extrabold text-primary">
                  <SparklesIcon className="h-4 w-4" aria-hidden="true" />
                  <span>{isChildViewer ? 'ترتيبك الحالي' : 'ترتيب أطفالك الحالي'}</span>
                </div>
                <div className="mt-3 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                  {data.myChildren.map((child) => (
                    <div
                      key={child.childId}
                      className="flex items-center justify-between gap-3 rounded-2xl border border-primary/20 bg-white px-4 py-3"
                    >
                      <div className="flex items-center gap-3 min-w-0">
                        <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-primary text-sm font-extrabold text-white">
                          #{toArabicDigits(child.rank)}
                        </span>
                        <div className="min-w-0">
                          <p className="truncate font-bold text-ink">{child.displayName}</p>
                          <p className="text-xs text-ink-soft">
                            أطول سلسلة: {toArabicDigits(child.longestStreak)} يوم
                          </p>
                        </div>
                      </div>
                      <div className="text-left shrink-0">
                        <p className="text-sm font-extrabold text-ink">
                          {toArabicDigits(child.points)} نقطة
                        </p>
                        <p className="inline-flex items-center gap-1 text-xs font-bold text-[#C2410C]">
                          <FlameIcon className="h-3.5 w-3.5 fill-[#F97316] text-[#EA580C]" aria-hidden="true" />
                          {toArabicDigits(child.currentStreak)} يوم
                        </p>
                      </div>
                    </div>
                  ))}
                </div>
              </section>
            )}

            {data.topThree.length > 0 && (
              <section aria-labelledby="podium-heading" className="mt-8">
                <div className="mb-6 flex items-center justify-between">
                  <h2 id="podium-heading" className="text-xl font-extrabold text-ink">
                    منصة التتويج — الثلاثة الأوائل
                  </h2>
                </div>
                <div className="grid gap-4 md:grid-cols-3 md:items-end pt-2">
                  {data.topThree.map((entry) => (
                    <PodiumCard key={entry.childId} entry={entry} isChildViewer={isChildViewer} />
                  ))}
                </div>
              </section>
            )}

            <section aria-labelledby="top20-heading" className="mt-8 rounded-card border border-line bg-surface p-6 shadow-card">
              <div className="flex flex-wrap items-center justify-between gap-2">
                <h2 id="top20-heading" className="text-xl font-extrabold text-ink">
                  أفضل {toArabicDigits(20)} بطل
                </h2>
                <span className="rounded-full bg-cream px-3.5 py-1 text-xs font-bold text-ink-soft">
                  الترتيب حسب النقاط ثم السلسلة اليومية
                </span>
              </div>

              {data.entries.length === 0 ? (
                <div className="mt-6 rounded-2xl border border-dashed border-line p-8 text-center text-ink-soft">
                  لا يوجد أطفال مسجلون في لوحة المتصدرين حتى الآن.
                </div>
              ) : (
                <div className="mt-5 divide-y divide-line">
                  {data.entries.map((entry) => {
                    const isTopThree = entry.rank <= 3;
                    const rankBadgeClass =
                      entry.rank === 1
                        ? 'bg-[#F7C948] text-[#3B2500]'
                        : entry.rank === 2
                          ? 'bg-[#CBD5E1] text-[#1E293B]'
                          : entry.rank === 3
                            ? 'bg-[#E2A87E] text-[#3D1D08]'
                            : 'bg-cream text-ink-soft';

                    return (
                      <div
                        key={entry.childId}
                        className={`flex flex-wrap items-center justify-between gap-3 py-3.5 px-3 rounded-2xl transition-colors ${
                          entry.isMine ? 'bg-primary-light/35' : 'hover:bg-cream/60'
                        }`}
                      >
                        <div className="flex items-center gap-3 min-w-0">
                          <span
                            className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-xl text-sm font-extrabold ${rankBadgeClass}`}
                          >
                            {isTopThree ? (
                              <PodiumIcon rank={entry.rank} />
                            ) : (
                              toArabicDigits(entry.rank)
                            )}
                          </span>

                          <ChildAvatar name={entry.displayName} avatar={entry.avatar} />

                          <div className="min-w-0">
                            <div className="flex items-center gap-2">
                              <p className="truncate text-base font-bold text-ink">
                                {entry.displayName}
                              </p>
                              {entry.isMine && (
                                <span className="rounded-full bg-primary px-2.5 py-0.5 text-[11px] font-bold text-white">
                                  {isChildViewer ? 'أنت' : 'طفلك'}
                                </span>
                              )}
                            </div>
                            <p className="text-xs text-ink-soft">
                              المركز #{toArabicDigits(entry.rank)} · أطول سلسلة {toArabicDigits(entry.longestStreak)} يوم
                            </p>
                          </div>
                        </div>

                        <div className="flex items-center gap-2.5">
                          <span className="inline-flex items-center gap-1 rounded-full bg-[#FFF0E6] px-3 py-1 text-xs font-bold text-[#C2410C]">
                            <FlameIcon className="h-3.5 w-3.5 fill-[#F97316] text-[#EA580C]" aria-hidden="true" />
                            {toArabicDigits(entry.currentStreak)} يوم
                          </span>
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun/70 px-3.5 py-1 text-sm font-extrabold text-ink">
                            <StarIcon className="h-4 w-4 fill-ink" aria-hidden="true" />
                            {toArabicDigits(entry.points)} نقطة
                          </span>
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </section>
          </>
        )}
      </main>
    </div>
  );
}
