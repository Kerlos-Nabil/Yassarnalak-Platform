import { useCallback, useEffect, useState } from 'react';
import {
  ActivityIcon,
  AwardIcon,
  BookOpenCheckIcon,
  ClockIcon,
  TrendingUpIcon,
  UsersIcon,
} from 'lucide-react';
import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import {
  adminApi,
  type AdminAnalyticsOverview,
  type AdminAnalyticsTimeseries,
  type AnalyticsMetric,
} from '../../api/admin';
import { ApiError } from '../../api/client';
import { toArabicDigits } from '../../utils/numbers';

interface AdminOverviewSectionProps {
  overview: AdminAnalyticsOverview | null;
  loadingOverview: boolean;
  onGoToPendingProfessionals: () => void;
}

const card = 'rounded-card border border-line bg-surface p-6 shadow-soft';

const roleNamesAr: Record<string, string> = {
  parent: 'أولياء الأمور',
  doctor: 'الأطباء',
  specialist: 'الأخصائيون',
  child: 'الأطفال',
  admin: 'المديرون',
};

const exerciseStatusAr: Record<string, string> = {
  draft: 'مسودة',
  published: 'منشور',
  archived: 'مؤرشف',
};

const metricLabels: Record<AnalyticsMetric, string> = {
  registrations: 'التسجيلات الجديدة',
  attempts: 'محاولات التمارين',
  accuracy: 'معدل الدقة',
};

const tickStyle = { fill: '#565C66', fontSize: 12, fontFamily: 'Cairo' };

function toDateInputValue(date: Date): string {
  return date.toISOString().slice(0, 10);
}

export function AdminOverviewSection({
  overview,
  loadingOverview,
  onGoToPendingProfessionals,
}: AdminOverviewSectionProps) {
  const defaultTo = new Date();
  const defaultFrom = new Date(defaultTo.getTime() - 14 * 24 * 60 * 60 * 1000);

  const [metric, setMetric] = useState<AnalyticsMetric>('registrations');
  const [fromDate, setFromDate] = useState(toDateInputValue(defaultFrom));
  const [toDate, setToDate] = useState(toDateInputValue(defaultTo));
  const [timeseries, setTimeseries] = useState<AdminAnalyticsTimeseries | null>(null);
  const [loadingChart, setLoadingChart] = useState(true);
  const [chartError, setChartError] = useState('');

  const loadTimeseries = useCallback(async () => {
    setLoadingChart(true);
    setChartError('');
    try {
      const fromIso = fromDate ? new Date(`${fromDate}T00:00:00Z`).toISOString() : undefined;
      const toIso = toDate ? new Date(`${toDate}T23:59:59Z`).toISOString() : undefined;
      const data = await adminApi.getAnalyticsTimeseries({
        metric,
        from: fromIso,
        to: toIso,
      });
      setTimeseries(data);
    } catch (err) {
      setChartError(err instanceof ApiError ? err.message : 'تعذر تحميل السلسلة الزمنية.');
    } finally {
      setLoadingChart(false);
    }
  }, [metric, fromDate, toDate]);

  useEffect(() => {
    void loadTimeseries();
  }, [loadTimeseries]);

  if (loadingOverview) {
    return (
      <div className="space-y-6">
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {[0, 1, 2, 3].map((i) => (
            <div key={i} className="h-32 animate-pulse rounded-card border border-line bg-surface" />
          ))}
        </div>
        <div className="h-72 animate-pulse rounded-card border border-line bg-surface" />
      </div>
    );
  }

  const totalUsers = overview
    ? Object.values(overview.usersByRole).reduce((sum, n) => sum + n, 0)
    : 0;

  return (
    <div className="space-y-6">
      {/* KPI cards */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className={card}>
          <div className="flex items-center justify-between">
            <span className="text-sm font-bold text-ink-soft">إجمالي المستخدمين</span>
            <UsersIcon className="h-5 w-5 text-primary" aria-hidden="true" />
          </div>
          <p className="mt-3 text-3xl font-extrabold text-ink">
            {toArabicDigits(totalUsers)}
          </p>
          <p className="mt-1 text-xs text-ink-soft">
            منهم {toArabicDigits(overview?.totalChildren ?? 0)} طفل مسجل
          </p>
        </div>

        <div className={card}>
          <div className="flex items-center justify-between">
            <span className="text-sm font-bold text-ink-soft">المتخصصون المعتمدون</span>
            <AwardIcon className="h-5 w-5 text-success" aria-hidden="true" />
          </div>
          <p className="mt-3 text-3xl font-extrabold text-ink">
            {toArabicDigits(overview?.verifiedProfessionals ?? 0)}
          </p>
          <p className="mt-1 text-xs text-ink-soft">أطباء وأخصائيو متابعة موثقون</p>
        </div>

        <button
          type="button"
          onClick={onGoToPendingProfessionals}
          className={`${card} text-start transition-colors hover:border-primary`}
        >
          <div className="flex items-center justify-between">
            <span className="text-sm font-bold text-ink-soft">طلبات بانتظار الاعتماد</span>
            <ClockIcon className="h-5 w-5 text-warning-ink" aria-hidden="true" />
          </div>
          <p className="mt-3 text-3xl font-extrabold text-ink">
            {toArabicDigits(overview?.pendingProfessionals ?? 0)}
          </p>
          <p className="mt-1 text-xs font-semibold text-primary">
            اضغط لمراجعة الطلبات المعلقة
          </p>
        </button>

        <div className={card}>
          <div className="flex items-center justify-between">
            <span className="text-sm font-bold text-ink-soft">معدل إتمام التكليفات</span>
            <BookOpenCheckIcon className="h-5 w-5 text-primary" aria-hidden="true" />
          </div>
          <p className="mt-3 text-3xl font-extrabold text-ink">
            ٪{toArabicDigits(overview?.completionRate ?? 0)}
          </p>
          <p className="mt-1 text-xs text-ink-soft">
            {toArabicDigits(overview?.assignmentsCompleted ?? 0)} مكتمل من{' '}
            {toArabicDigits(overview?.assignmentsTotal ?? 0)} تكليف
          </p>
        </div>
      </div>

      {/* Breakdown cards */}
      <div className="grid gap-6 lg:grid-cols-2">
        <section className={card}>
          <h2 className="flex items-center gap-2 text-lg font-bold text-ink">
            <UsersIcon className="h-5 w-5 text-primary" aria-hidden="true" />
            توزيع المستخدمين حسب الدور
          </h2>
          {overview && Object.keys(overview.usersByRole).length > 0 ? (
            <ul className="mt-4 space-y-3">
              {Object.entries(overview.usersByRole).map(([roleKey, count]) => (
                <li
                  key={roleKey}
                  className="flex items-center justify-between rounded-2xl bg-cream/70 px-4 py-3"
                >
                  <span className="font-semibold text-ink">
                    {roleNamesAr[roleKey.toLowerCase()] ?? roleKey}
                  </span>
                  <span className="rounded-full bg-primary-light px-3 py-1 text-sm font-bold text-primary">
                    {toArabicDigits(count)}
                  </span>
                </li>
              ))}
            </ul>
          ) : (
            <p className="mt-4 text-sm text-ink-soft">لا توجد بيانات مستخدمين بعد.</p>
          )}
        </section>

        <section className={card}>
          <h2 className="flex items-center gap-2 text-lg font-bold text-ink">
            <ActivityIcon className="h-5 w-5 text-primary" aria-hidden="true" />
            حالة التمارين في المنصة
          </h2>
          {overview && Object.keys(overview.exercisesByStatus).length > 0 ? (
            <ul className="mt-4 space-y-3">
              {Object.entries(overview.exercisesByStatus).map(([statusKey, count]) => (
                <li
                  key={statusKey}
                  className="flex items-center justify-between rounded-2xl bg-cream/70 px-4 py-3"
                >
                  <span className="font-semibold text-ink">
                    {exerciseStatusAr[statusKey.toLowerCase()] ?? statusKey}
                  </span>
                  <span className="rounded-full bg-kid-sun/70 px-3 py-1 text-sm font-bold text-ink">
                    {toArabicDigits(count)}
                  </span>
                </li>
              ))}
            </ul>
          ) : (
            <p className="mt-4 text-sm text-ink-soft">لا توجد تمارين مسجلة حتى الآن.</p>
          )}
        </section>
      </div>

      {/* Timeseries chart */}
      <section className={card} aria-labelledby="admin-timeseries-title">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h2
              id="admin-timeseries-title"
              className="flex items-center gap-2 text-lg font-bold text-ink"
            >
              <TrendingUpIcon className="h-5 w-5 text-primary" aria-hidden="true" />
              مؤشرات النشاط الزمنية
            </h2>
            <p className="mt-1 text-sm text-ink-soft">
              عرض {metricLabels[metric]} خلال الفترة المحددة
            </p>
          </div>

          <div className="flex flex-wrap items-end gap-3">
            <label className="block text-xs font-bold text-ink-soft">
              المؤشر
              <select
                value={metric}
                onChange={(e) => setMetric(e.target.value as AnalyticsMetric)}
                className="mt-1 block min-h-[42px] rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
              >
                <option value="registrations">التسجيلات الجديدة</option>
                <option value="attempts">محاولات التمارين</option>
                <option value="accuracy">معدل الدقة</option>
              </select>
            </label>

            <label className="block text-xs font-bold text-ink-soft">
              من تاريخ
              <input
                type="date"
                value={fromDate}
                onChange={(e) => setFromDate(e.target.value)}
                className="mt-1 block min-h-[42px] rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
              />
            </label>

            <label className="block text-xs font-bold text-ink-soft">
              إلى تاريخ
              <input
                type="date"
                value={toDate}
                onChange={(e) => setToDate(e.target.value)}
                className="mt-1 block min-h-[42px] rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
              />
            </label>
          </div>
        </div>

        {chartError && (
          <p role="alert" className="mt-4 rounded-xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
            {chartError}
          </p>
        )}

        {loadingChart ? (
          <div className="mt-6 h-[260px] animate-pulse rounded-2xl bg-cream" />
        ) : !timeseries || timeseries.points.length === 0 ? (
          <div className="mt-6 rounded-2xl border border-dashed border-line p-8 text-center text-sm text-ink-soft">
            لا توجد نقاط بيانات لهذا المؤشر خلال الفترة المحددة.
          </div>
        ) : (
          <div className="mt-6 h-[260px]">
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={timeseries.points} margin={{ top: 8, right: 8, left: 8, bottom: 0 }}>
                <CartesianGrid stroke="#E3E0D6" vertical={false} />
                <XAxis dataKey="date" tick={tickStyle} axisLine={false} tickLine={false} />
                <YAxis
                  orientation="right"
                  allowDecimals={false}
                  tick={tickStyle}
                  axisLine={false}
                  tickLine={false}
                  width={40}
                  tickFormatter={(v: number) => toArabicDigits(v)}
                />
                <Tooltip
                  contentStyle={{
                    direction: 'rtl',
                    borderRadius: 16,
                    border: '1px solid #E3E0D6',
                    fontFamily: 'Cairo',
                    background: '#FFFDF9',
                  }}
                  formatter={(value: number) => [toArabicDigits(value), metricLabels[metric]]}
                />
                <Line
                  type="monotone"
                  dataKey="value"
                  stroke="#1F6F7C"
                  strokeWidth={3}
                  dot={{ r: 4, fill: '#FFFDF9', stroke: '#1F6F7C', strokeWidth: 2 }}
                  activeDot={{ r: 6 }}
                />
              </LineChart>
            </ResponsiveContainer>
          </div>
        )}
      </section>
    </div>
  );
}
