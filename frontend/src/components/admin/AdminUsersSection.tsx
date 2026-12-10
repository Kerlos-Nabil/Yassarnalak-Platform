import { useCallback, useEffect, useState, type FormEvent } from 'react';
import {
  BanIcon,
  CheckCircle2Icon,
  SearchIcon,
  ShieldIcon,
  XIcon,
} from 'lucide-react';
import {
  adminApi,
  type AdminUser,
  type UserStatus,
} from '../../api/admin';
import { ApiError } from '../../api/client';
import { Button } from '../ui/Button';
import { Pagination } from '../community/Pagination';
import type { PagedResult } from '../../types/community';
import { longDate } from '../../utils/dates';
import { toArabicDigits } from '../../utils/numbers';

interface AdminUsersSectionProps {
  currentAdminId: string;
  onMutated: () => void;
}

const assignableRoles = ['Parent', 'Doctor', 'Specialist', 'Admin'] as const;

const roleLabels: Record<string, string> = {
  parent: 'ولي أمر',
  doctor: 'دكتور',
  specialist: 'أخصائي متابعة',
  child: 'طفل',
  admin: 'مدير النظام',
};

const statusLabels: Record<string, string> = {
  active: 'نشط',
  inactive: 'غير نشط',
  suspended: 'موقوف',
};

export function AdminUsersSection({ currentAdminId, onMutated }: AdminUsersSectionProps) {
  const [searchInput, setSearchInput] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [roleFilter, setRoleFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState<UserStatus | ''>('');
  const [activeFilter, setActiveFilter] = useState<'' | 'true' | 'false'>('');
  const [page, setPage] = useState(1);

  const [data, setData] = useState<PagedResult<AdminUser> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [busyId, setBusyId] = useState<string | null>(null);

  const [roleEdits, setRoleEdits] = useState<Record<string, string>>({});
  const [disableTarget, setDisableTarget] = useState<AdminUser | null>(null);
  const [disableReason, setDisableReason] = useState('');

  const loadUsers = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await adminApi.getUsers({
        role: roleFilter || undefined,
        status: statusFilter || undefined,
        isActive: activeFilter === '' ? '' : activeFilter === 'true',
        search: searchTerm || undefined,
        page,
        pageSize: 12,
      });
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل المستخدمين.');
    } finally {
      setLoading(false);
    }
  }, [roleFilter, statusFilter, activeFilter, searchTerm, page]);

  useEffect(() => {
    void loadUsers();
  }, [loadUsers]);

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    setPage(1);
    setSearchTerm(searchInput.trim());
  };

  const handleEnable = async (user: AdminUser) => {
    setBusyId(user.id);
    setError('');
    setNotice('');
    try {
      await adminApi.enableUser(user.id);
      setNotice(`تم تفعيل حساب ${user.fullName} بنجاح.`);
      await loadUsers();
      onMutated();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تفعيل الحساب.');
    } finally {
      setBusyId(null);
    }
  };

  const handleDisableSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!disableTarget) return;

    const cleanReason = disableReason.trim();
    if (!cleanReason) {
      setError('من فضلك اكتبي سبب التعطيل.');
      return;
    }

    setBusyId(disableTarget.id);
    setError('');
    setNotice('');
    try {
      await adminApi.disableUser(disableTarget.id, cleanReason);
      setNotice(`تم تعطيل حساب ${disableTarget.fullName}.`);
      setDisableTarget(null);
      setDisableReason('');
      await loadUsers();
      onMutated();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تعطيل الحساب.');
    } finally {
      setBusyId(null);
    }
  };

  const handleRoleUpdate = async (user: AdminUser) => {
    const nextRole = roleEdits[user.id];
    if (!nextRole || nextRole.toLowerCase() === user.role.toLowerCase()) {
      return;
    }

    setBusyId(user.id);
    setError('');
    setNotice('');
    try {
      await adminApi.updateUserRole(user.id, nextRole);
      setNotice(`تم تحديث دور ${user.fullName} إلى ${roleLabels[nextRole.toLowerCase()] ?? nextRole}.`);
      await loadUsers();
      onMutated();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحديث دور المستخدم.');
    } finally {
      setBusyId(null);
    }
  };

  return (
    <div className="space-y-6">
      <form
        onSubmit={handleSearchSubmit}
        className="grid gap-3 rounded-card border border-line bg-surface p-5 shadow-soft md:grid-cols-5"
      >
        <div className="md:col-span-2">
          <label htmlFor="admin-user-search" className="mb-1 block text-xs font-bold text-ink-soft">
            بحث بالاسم أو البريد أو اسم المستخدم
          </label>
          <div className="flex gap-2">
            <input
              id="admin-user-search"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="ابحثي عن مستخدم..."
              className="min-h-[44px] w-full rounded-xl border border-line bg-cream/40 px-3 text-sm text-ink outline-none focus:border-primary"
            />
            <Button type="submit" variant="primary" size="md">
              <SearchIcon className="h-4 w-4" aria-hidden="true" />
              بحث
            </Button>
          </div>
        </div>

        <label className="block text-xs font-bold text-ink-soft">
          الدور
          <select
            value={roleFilter}
            onChange={(e) => {
              setRoleFilter(e.target.value);
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          >
            <option value="">كل الأدوار</option>
            <option value="parent">ولي أمر</option>
            <option value="doctor">دكتور</option>
            <option value="specialist">أخصائي متابعة</option>
            <option value="child">طفل</option>
            <option value="admin">مدير النظام</option>
          </select>
        </label>

        <label className="block text-xs font-bold text-ink-soft">
          حالة الحساب
          <select
            value={statusFilter}
            onChange={(e) => {
              setStatusFilter(e.target.value as UserStatus | '');
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          >
            <option value="">كل الحالات</option>
            <option value="active">نشط</option>
            <option value="inactive">غير نشط</option>
            <option value="suspended">موقوف</option>
          </select>
        </label>

        <label className="block text-xs font-bold text-ink-soft">
          التفعيل
          <select
            value={activeFilter}
            onChange={(e) => {
              setActiveFilter(e.target.value as '' | 'true' | 'false');
              setPage(1);
            }}
            className="mt-1 block min-h-[44px] w-full rounded-xl border border-line bg-surface px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
          >
            <option value="">الكل</option>
            <option value="true">مفعل فقط</option>
            <option value="false">معطل فقط</option>
          </select>
        </label>
      </form>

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

      {loading ? (
        <div className="space-y-3">
          {[0, 1, 2, 3].map((i) => (
            <div key={i} className="h-24 animate-pulse rounded-card border border-line bg-surface" />
          ))}
        </div>
      ) : !data || data.items.length === 0 ? (
        <div className="rounded-card border border-line bg-surface p-8 text-center shadow-soft">
          <p className="text-lg font-bold text-ink">لا يوجد مستخدمون مطابقون للبحث.</p>
        </div>
      ) : (
        <>
          <p className="text-sm font-semibold text-ink-soft">
            عدد المستخدمين: {toArabicDigits(data.totalCount)}
          </p>

          <ul className="space-y-3">
            {data.items.map((u) => {
              const isSelf = u.id === currentAdminId;
              const isUserActive = u.isActive.toLowerCase() === 'true';
              const isChild = u.role.toLowerCase() === 'child';
              const selectedRole =
                roleEdits[u.id] ??
                (assignableRoles.find((r) => r.toLowerCase() === u.role.toLowerCase()) || 'Parent');
              const isBusy = busyId === u.id;

              return (
                <li
                  key={u.id}
                  className="rounded-card border border-line bg-surface p-5 shadow-soft"
                >
                  <div className="flex flex-wrap items-center justify-between gap-4">
                    <div>
                      <div className="flex flex-wrap items-center gap-2">
                        <h3 className="text-lg font-bold text-ink">{u.fullName}</h3>
                        <span className="rounded-full bg-primary-light px-3 py-0.5 text-xs font-bold text-primary">
                          {roleLabels[u.role.toLowerCase()] ?? (u.role || 'غير محدد')}
                        </span>
                        <span
                          className={`rounded-full px-3 py-0.5 text-xs font-bold ${
                            isUserActive
                              ? 'bg-success-tint text-success-ink'
                              : 'bg-error-tint text-error'
                          }`}
                        >
                          {isUserActive ? 'مفعل' : 'معطل'} · {statusLabels[u.status.toLowerCase()] ?? u.status}
                        </span>
                        {isSelf && (
                          <span className="rounded-full bg-kid-sun px-2.5 py-0.5 text-xs font-bold text-ink">
                            أنت
                          </span>
                        )}
                      </div>

                      <div className="mt-1 flex flex-wrap gap-x-5 gap-y-1 text-sm text-ink-soft">
                        {u.email && <span dir="ltr">{u.email}</span>}
                        <span>انضم: {longDate(u.createdAt.slice(0, 10))}</span>
                      </div>
                    </div>

                    {!isSelf && (
                      <div className="flex flex-wrap items-center gap-2">
                        {!isChild && (
                          <div className="flex items-center gap-2">
                            <select
                              aria-label={`تغيير دور ${u.fullName}`}
                              value={selectedRole}
                              disabled={isBusy}
                              onChange={(e) =>
                                setRoleEdits((prev) => ({
                                  ...prev,
                                  [u.id]: e.target.value,
                                }))
                              }
                              className="min-h-[42px] rounded-xl border border-line bg-cream/40 px-3 text-sm font-semibold text-ink outline-none focus:border-primary"
                            >
                              {assignableRoles.map((r) => (
                                <option key={r} value={r}>
                                  {roleLabels[r.toLowerCase()] ?? r}
                                </option>
                              ))}
                            </select>
                            <Button
                              type="button"
                              variant="secondary"
                              disabled={
                                isBusy ||
                                selectedRole.toLowerCase() === u.role.toLowerCase()
                              }
                              onClick={() => handleRoleUpdate(u)}
                            >
                              <ShieldIcon className="h-4 w-4" aria-hidden="true" />
                              حفظ الدور
                            </Button>
                          </div>
                        )}

                        {isUserActive ? (
                          <Button
                            type="button"
                            variant="secondary"
                            disabled={isBusy}
                            onClick={() => {
                              setDisableTarget(u);
                              setDisableReason('');
                              setError('');
                            }}
                          >
                            <BanIcon className="h-4 w-4 text-error" aria-hidden="true" />
                            تعطيل
                          </Button>
                        ) : (
                          <Button
                            type="button"
                            variant="accent"
                            disabled={isBusy}
                            onClick={() => handleEnable(u)}
                          >
                            <CheckCircle2Icon className="h-4 w-4" aria-hidden="true" />
                            تفعيل
                          </Button>
                        )}
                      </div>
                    )}
                  </div>
                </li>
              );
            })}
          </ul>

          <Pagination page={data.page} totalPages={data.totalPages} onPageChange={setPage} />
        </>
      )}

      {disableTarget && (
        <div
          role="dialog"
          aria-modal="true"
          aria-labelledby="disable-user-title"
          className="fixed inset-0 z-50 flex items-center justify-center bg-ink/40 p-4 backdrop-blur-sm"
        >
          <form
            onSubmit={handleDisableSubmit}
            className="w-full max-w-md rounded-card border border-line bg-surface p-6 shadow-xl"
          >
            <div className="flex items-center justify-between gap-3">
              <h3 id="disable-user-title" className="text-xl font-bold text-ink">
                تعطيل حساب {disableTarget.fullName}
              </h3>
              <button
                type="button"
                onClick={() => setDisableTarget(null)}
                className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                aria-label="إغلاق"
              >
                <XIcon className="h-5 w-5" />
              </button>
            </div>

            <label className="mt-4 block space-y-2">
              <span className="text-sm font-bold text-ink">سبب التعطيل (مطلوب)</span>
              <textarea
                required
                rows={3}
                value={disableReason}
                onChange={(e) => setDisableReason(e.target.value)}
                placeholder="اكتبي سبب تعطيل الحساب..."
                className="w-full rounded-xl border border-line bg-cream/40 p-3 text-ink outline-none focus:border-primary"
              />
            </label>

            <div className="mt-5 flex justify-end gap-2">
              <Button
                type="button"
                variant="ghost"
                disabled={busyId === disableTarget.id}
                onClick={() => setDisableTarget(null)}
              >
                إلغاء
              </Button>
              <Button
                type="submit"
                variant="primary"
                disabled={busyId === disableTarget.id}
              >
                {busyId === disableTarget.id ? 'جارٍ التعطيل...' : 'تأكيد التعطيل'}
              </Button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
}
