import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  CheckCircle2Icon,
  ClockIcon,
  LogOutIcon,
  PlayIcon,
  TrophyIcon,
} from 'lucide-react';
import { useAuth } from '../auth/AuthContext';
import {
  assignmentsApi,
  leaderboardApi,
  type ChildAssignmentItem,
  type LeaderboardEntry,
} from '../api/leaderboard';
import { Logo } from '../components/ui/Logo';

type Tab = 'exercises' | 'leaderboard';

export function ChildDashboard() {
  const { user, logout } = useAuth();
  const [tab, setTab] = useState<Tab>('exercises');
  const [assignments, setAssignments] = useState<ChildAssignmentItem[]>([]);
  const [leaderboard, setLeaderboard] = useState<LeaderboardEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!user?.id) return;
    let active = true;
    setLoading(true);
    setError(null);
    Promise.allSettled([
      assignmentsApi.getForChild(user.id),
      leaderboardApi.getLeaderboard(),
    ])
      .then(([aRes, lRes]) => {
        if (!active) return;
        if (aRes.status === 'fulfilled') {
          setAssignments(aRes.value ?? []);
        }
        if (lRes.status === 'fulfilled') {
          setLeaderboard(lRes.value?.entries ?? []);
        }
        if (aRes.status === 'rejected' && lRes.status === 'rejected') {
          setError('تعذر تحميل بياناتك الآن.');
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [user?.id]);

  const myRankIndex = leaderboard.findIndex((e) => e.childId === user?.id);
  const myEntry = myRankIndex >= 0 ? leaderboard[myRankIndex] : null;
  const myRank = myRankIndex >= 0 ? myRankIndex + 1 : null;

  return (
    <div className="min-h-screen w-full bg-cream">
      <header className="border-b border-line bg-surface px-6 py-4">
        <div className="mx-auto flex max-w-4xl items-center justify-between gap-4">
          <Logo />
          <div className="flex items-center gap-3">
            <span className="text-sm font-bold text-ink">
              مرحبًا، {user?.name}
            </span>
            <button
              type="button"
              onClick={logout}
              className="inline-flex items-center gap-1.5 rounded-xl border border-line px-3 py-1.5 text-sm font-semibold text-ink-soft hover:bg-cream"
            >
              <LogOutIcon className="h-4 w-4" aria-hidden="true" />
              خروج
            </button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-4xl space-y-6 px-6 py-8">
        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={() => setTab('exercises')}
            className={`min-h-[44px] rounded-full px-5 text-sm font-bold transition-colors ${
              tab === 'exercises'
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink-soft hover:text-primary'
            }`}
          >
            تماريني ({assignments.length})
          </button>
          <button
            type="button"
            onClick={() => setTab('leaderboard')}
            className={`inline-flex min-h-[44px] items-center gap-2 rounded-full px-5 text-sm font-bold transition-colors ${
              tab === 'leaderboard'
                ? 'bg-primary text-white'
                : 'border border-line bg-surface text-ink-soft hover:text-primary'
            }`}
          >
            <TrophyIcon className="h-4 w-4" aria-hidden="true" />
            ترتيبي في لوحة المتصدرين
          </button>
        </div>

        {error && (
          <p className="rounded-xl border border-error/30 bg-red-50 px-4 py-3 text-sm font-semibold text-error">
            {error}
          </p>
        )}

        {loading ? (
          <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
            جاري التحميل...
          </div>
        ) : tab === 'exercises' ? (
          assignments.length === 0 ? (
            <div className="rounded-card border border-line bg-surface p-8 text-center text-ink-soft">
              لا توجد تمارين مكلّفة لك حاليًا.
            </div>
          ) : (
            <ul className="space-y-3">
              {assignments.map((a) => (
                <li
                  key={a.assignmentId}
                  className="flex flex-wrap items-center justify-between gap-4 rounded-card border border-line bg-surface p-5 shadow-soft"
                >
                  <div>
                    <h2 className="text-lg font-bold text-ink">{a.title}</h2>
                    <p className="mt-1 flex items-center gap-1.5 text-xs font-semibold text-ink-soft">
                      {a.status === 'completed' ? (
                        <>
                          <CheckCircle2Icon
                            className="h-4 w-4 text-emerald-600"
                            aria-hidden="true"
                          />
                          مكتمل
                        </>
                      ) : (
                        <>
                          <ClockIcon
                            className="h-4 w-4 text-amber-600"
                            aria-hidden="true"
                          />
                          قيد الانتظار
                        </>
                      )}
                    </p>
                  </div>

                  <Link
                    to={`/exercise?assignmentId=${encodeURIComponent(a.assignmentId)}`}
                    className="inline-flex items-center gap-2 rounded-full bg-accent px-5 py-2.5 text-sm font-bold text-ink hover:opacity-90"
                  >
                    <PlayIcon className="h-4 w-4" aria-hidden="true" />
                    {a.status === 'completed' ? 'إعادة التمرين' : 'ابدأ التمرين'}
                  </Link>
                </li>
              ))}
            </ul>
          )
        ) : (
          <div className="space-y-4">
            <div className="grid gap-4 sm:grid-cols-3">
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">ترتيبي</p>
                <p className="mt-1 text-3xl font-bold text-primary">
                  {myRank ? `#${myRank}` : '—'}
                </p>
              </div>
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">نقاطي</p>
                <p className="mt-1 text-3xl font-bold text-ink">
                  {myEntry?.points ?? 0}
                </p>
              </div>
              <div className="rounded-card border border-line bg-surface p-5">
                <p className="text-sm font-semibold text-ink-soft">
                  السلسلة اليومية
                </p>
                <p className="mt-1 text-3xl font-bold text-ink">
                  {myEntry?.currentStreak ?? 0} يوم
                </p>
              </div>
            </div>

            <section className="rounded-card border border-line bg-surface shadow-soft">
              <ul className="divide-y divide-line">
                {leaderboard.slice(0, 10).map((entry, idx) => {
                  const isMe = entry.childId === user?.id;
                  return (
                    <li
                      key={entry.childId}
                      className={`flex items-center justify-between px-6 py-3.5 ${
                        isMe ? 'bg-primary/5 font-bold' : ''
                      }`}
                    >
                      <div className="flex items-center gap-3">
                        <span className="w-6 text-center text-sm font-bold text-primary">
                          #{idx + 1}
                        </span>
                        <span className="text-ink">
                          {entry.displayName} {isMe && '(أنت)'}
                        </span>
                      </div>
                      <span className="text-sm font-bold text-ink">
                        {entry.points} نقطة
                      </span>
                    </li>
                  );
                })}
              </ul>
            </section>
          </div>
        )}
      </main>
    </div>
  );
}
