import { useCallback, useEffect, useState } from 'react';
import {
  BarChart3Icon,
  HistoryIcon,
  KeyRoundIcon,
  RefreshCwIcon,
  ShieldCheckIcon,
  UserCheckIcon,
  UsersIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { AdminOverviewSection } from '../components/admin/AdminOverviewSection';
import { AdminProfessionalsSection } from '../components/admin/AdminProfessionalsSection';
import { AdminUsersSection } from '../components/admin/AdminUsersSection';
import { AdminAuditLogsSection } from '../components/admin/AdminAuditLogsSection';
import { adminApi, type AdminAnalyticsOverview } from '../api/admin';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { toArabicDigits } from '../utils/numbers';

type AdminTab = 'overview' | 'professionals' | 'users' | 'audit';

export function AdminDashboard() {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState<AdminTab>('overview');
  const [overview, setOverview] = useState<AdminAnalyticsOverview | null>(null);
  const [loadingOverview, setLoadingOverview] = useState(true);
  const [overviewError, setOverviewError] = useState('');

  const loadOverview = useCallback(async () => {
    setLoadingOverview(true);
    setOverviewError('');
    try {
      const data = await adminApi.getAnalyticsOverview();
      setOverview(data);
    } catch (err) {
      setOverviewError(
        err instanceof ApiError ? err.message : 'تعذر تحميل ملخص لوحة الإدارة.'
      );
    } finally {
      setLoadingOverview(false);
    }
  }, []);

  useEffect(() => {
    void loadOverview();
  }, [loadOverview]);

  if (!user) return null;

  const pendingCount = overview?.pendingProfessionals ?? 0;

  const tabs: {
    id: AdminTab;
    label: string;
    icon: typeof BarChart3Icon;
    badge?: number;
  }[] = [
    { id: 'overview', label: 'التحليلات العامة', icon: BarChart3Icon },
    {
      id: 'professionals',
      label: 'اعتماد المتخصصين',
      icon: UserCheckIcon,
      badge: pendingCount > 0 ? pendingCount : undefined,
    },
    { id: 'users', label: 'إدارة المستخدمين', icon: UsersIcon },
    { id: 'audit', label: 'سجل التدقيق', icon: HistoryIcon },
  ];

  return (
    <div dir="rtl" lang="ar" className="min-h-screen w-full bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-[1200px] space-y-6 px-6 py-8 md:py-10">
        <header className="flex flex-wrap items-center justify-between gap-4 rounded-card border border-line bg-surface p-6 shadow-soft">
          <div className="flex items-center gap-4">
            <span className="flex h-14 w-14 shrink-0 items-center justify-center rounded-2xl bg-primary-light text-primary">
              <ShieldCheckIcon className="h-7 w-7" aria-hidden="true" />
            </span>
            <div>
              <h1 className="text-2xl font-extrabold text-ink md:text-3xl">
                لوحة إدارة المنصة
              </h1>
              <p className="mt-1 text-sm text-ink-soft">
                متابعة التحليلات، مراجعة طلبات الأطباء والأخصائيين، إدارة الحسابات والأدوار، وسجل التدقيق.
              </p>
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <Button
              type="button"
              variant="secondary"
              onClick={loadOverview}
              disabled={loadingOverview}
            >
              <RefreshCwIcon
                className={`h-4 w-4 ${loadingOverview ? 'animate-spin' : ''}`}
                aria-hidden="true"
              />
              تحديث
            </Button>
            <Button to="/change-password" variant="ghost">
              <KeyRoundIcon className="h-4 w-4" aria-hidden="true" />
              تغيير كلمة المرور
            </Button>
          </div>
        </header>

        {overviewError && (
          <p
            role="alert"
            className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error"
          >
            {overviewError}
          </p>
        )}

        <nav
          aria-label="أقسام لوحة الإدارة"
          className="flex flex-wrap gap-2 border-b border-line pb-4"
        >
          {tabs.map((tab) => {
            const Icon = tab.icon;
            const isActive = activeTab === tab.id;
            return (
              <button
                key={tab.id}
                type="button"
                onClick={() => setActiveTab(tab.id)}
                className={`inline-flex min-h-[46px] items-center gap-2 rounded-full px-5 text-sm font-bold transition-colors ${
                  isActive
                    ? 'bg-primary text-white'
                    : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
                }`}
              >
                <Icon className="h-4 w-4" aria-hidden="true" />
                <span>{tab.label}</span>
                {tab.badge !== undefined && (
                  <span
                    className={`rounded-full px-2 py-0.5 text-xs font-extrabold ${
                      isActive
                        ? 'bg-white/20 text-white'
                        : 'bg-warning-tint text-warning-ink'
                    }`}
                  >
                    {toArabicDigits(tab.badge)}
                  </span>
                )}
              </button>
            );
          })}
        </nav>

        {activeTab === 'overview' && (
          <AdminOverviewSection
            overview={overview}
            loadingOverview={loadingOverview}
            onGoToPendingProfessionals={() => setActiveTab('professionals')}
          />
        )}

        {activeTab === 'professionals' && (
          <AdminProfessionalsSection onMutated={loadOverview} />
        )}

        {activeTab === 'users' && (
          <AdminUsersSection
            currentAdminId={user.id}
            onMutated={loadOverview}
          />
        )}

        {activeTab === 'audit' && <AdminAuditLogsSection />}
      </main>
    </div>
  );
}
