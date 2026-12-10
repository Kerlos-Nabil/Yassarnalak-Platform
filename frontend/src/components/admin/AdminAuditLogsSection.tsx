import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { HistoryIcon, SearchIcon } from 'lucide-react';
import { adminApi, type AuditLogEntry } from '../../api/admin';
import { ApiError } from '../../api/client';
import { Button } from '../ui/Button';
import { Pagination } from '../community/Pagination';
import type { PagedResult } from '../../types/community';
import { toArabicDigits } from '../../utils/numbers';

const actionLabels: Record<string, string> = {
  APPROVE_PROFESSIONAL: 'اعتماد متخصص',
  REJECT_PROFESSIONAL: 'رفض متخصص',
  DISABLE_USER: 'تعطيل مستخدم',
  ENABLE_USER: 'تفعيل مستخدم',
  UPDATE_USER_ROLE: 'تغيير دور مستخدم',
};

export function AdminAuditLogsSection() {
  const [actionFilter, setActionFilter] = useState('');
  const [adminIdInput, setAdminIdInput] = useState('');
  const [adminIdFilter, setAdminIdFilter] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [page, setPage] = useState(1);

  const [data, setData] = useState<PagedResult<AuditLogEntry> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadLogs = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const fromIso = fromDate ? new Date(`${fromDate}T00:00:00Z`).toISOString() : undefined;
      const toIso = toDate ? new Date(`${toDate}T23:59:59Z`).toISOString() : undefined;
      const res = await adminApi.getAuditLogs({
        action: actionFilter || undefined,
        adminId: adminIdFilter || undefined,
        from: fromIso,
        to: toIso,
        page,
        pageSize: 20,
      });
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل سجل التدقيق.');
    } finally {
      setLoading(false);
    }
  }, [actionFilter, adminIdFilter, fromDate, toDate, page]);

  useEffect(() => {
    void loadLogs();
  }, [loadLogs]);

  const handleFilterSubmit = (e: FormEvent) => {
    e.preventDefault();
    setPage(1);
    setAdminIdFilter(adminIdInput.trim());
  };

  return (
    <div className="space-y-6">
      <form
        onSubmit={handleFilterSubmit}
        className="grid gap-3 rounded-card border border-line bg-surface p-5 shadow-soft md:grid-cols-4"
      >
        <label className="block text-xs font-bold text-ink-soft">
          الإجراء
          <select
            value={actionFilter}
            onChange={(e) => {
              setActionFilter(e.target.value);
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          >
            <option value="">كل الإجراءات</option>
            {Object.entries(actionLabels).map(([key, label]) => (
              <option key={key} value={key}>
                {label}
              </option>
            ))}
          </select>
        </label>

        <div>
          <label htmlFor="audit-admin-id" className="mb-1 block text-xs font-bold text-ink-soft">
            معرّف المدير (اختياري)
          </label>
          <div className="flex gap-2">
            <input
              id="audit-admin-id"
              dir="ltr"
              value={adminIdInput}
              onChange={(e) => setAdminIdInput(e.target.value)}
              placeholder="Admin ID"
              className="min-h-[44px] w-full rounded-xl border border-line bg-cream/40 px-3 text-sm text-ink outline-none focus:border-primary"
            />
            <Button type="submit" variant="secondary" size="md">
              <SearchIcon className="h-4 w-4" aria-hidden="true" />
            </Button>
          </div>
        </div>

        <label className="block text-xs font-bold text-ink-soft">
          من تاريخ
          <input
            type="date"
            value={fromDate}
            onChange={(e) => {
              setFromDate(e.target.value);
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          />
        </label>

        <label className="block text-xs font-bold text-ink-soft">
          إلى تاريخ
          <input
            type="date"
            value={toDate}
            onChange={(e) => {
              setToDate(e.target.value);
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          />
        </label>
      </form>

      {error && (
        <p role="alert" className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
          {error}
        </p>
      )}

      {loading ? (
        <div className="space-y-3">
          {[0, 1, 2, 3].map((i) => (
            <div key={i} className="h-20 animate-pulse rounded-card border border-line bg-surface" />
          ))}
        </div>
      ) : !data || data.items.length === 0 ? (
        <div className="rounded-card border border-line bg-surface p-8 text-center shadow-soft">
          <p className="text-lg font-bold text-ink">لا توجد سجلات تدقيق مطابقة للتصفية الحالية.</p>
        </div>
      ) : (
        <>
          <p className="text-sm font-semibold text-ink-soft">
            إجمالي السجلات: {toArabicDigits(data.totalCount)}
          </p>

          <ul className="space-y-3">
            {data.items.map((log) => (
              <li
                key={log.id}
                className="rounded-card border border-line bg-surface p-5 shadow-soft"
              >
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div className="flex items-start gap-3">
                    <span className="mt-0.5 flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-primary-light text-primary">
                      <HistoryIcon className="h-5 w-5" aria-hidden="true" />
                    </span>
                    <div>
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="rounded-full bg-primary-light px-3 py-0.5 text-xs font-bold text-primary">
                          {actionLabels[log.action] ?? log.action}
                        </span>
                        <span className="text-sm font-bold text-ink">
                          بواسطة: {log.adminName}
                        </span>
                        {log.targetType && (
                          <span className="text-xs text-ink-soft">
                            ({log.targetType}: {log.targetId})
                          </span>
                        )}
                      </div>
                      {log.details && (
                        <p className="mt-2 text-sm text-ink-soft" dir="auto">
                          {log.details}
                        </p>
                      )}
                    </div>
                  </div>

                  <span className="text-xs text-ink-soft">
                    {new Date(log.createdAt).toLocaleString('ar-EG')}
                  </span>
                </div>
              </li>
            ))}
          </ul>

          <Pagination page={data.page} totalPages={data.totalPages} onPageChange={setPage} />
        </>
      )}
    </div>
  );
}
