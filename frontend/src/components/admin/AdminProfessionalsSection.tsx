import { useCallback, useEffect, useState, type FormEvent } from 'react';
import {
  CheckCircle2Icon,
  FileTextIcon,
  MapPinIcon,
  PhoneIcon,
  StethoscopeIcon,
  UserRoundCheckIcon,
  XCircleIcon,
  XIcon,
} from 'lucide-react';
import {
  adminApi,
  type ProfessionalSummary,
  type VerificationStatus,
} from '../../api/admin';
import { ApiError } from '../../api/client';
import { Button } from '../ui/Button';
import { Pagination } from '../community/Pagination';
import type { PagedResult } from '../../types/community';
import { longDate } from '../../utils/dates';
import { toArabicDigits } from '../../utils/numbers';

interface AdminProfessionalsSectionProps {
  onMutated: () => void;
}

const statusOptions: { value: VerificationStatus | ''; label: string }[] = [
  { value: 'pending', label: 'بانتظار المراجعة' },
  { value: 'approved', label: 'معتمد' },
  { value: 'rejected', label: 'مرفوض' },
  { value: '', label: 'الكل' },
];

const statusBadge: Record<string, { label: string; cls: string }> = {
  pending: { label: 'قيد المراجعة', cls: 'bg-warning-tint text-warning-ink' },
  approved: { label: 'معتمد', cls: 'bg-success-tint text-success-ink' },
  rejected: { label: 'مرفوض', cls: 'bg-error-tint text-error' },
};

export function AdminProfessionalsSection({ onMutated }: AdminProfessionalsSectionProps) {
  const [statusFilter, setStatusFilter] = useState<VerificationStatus | ''>('pending');
  const [page, setPage] = useState(1);
  const [data, setData] = useState<PagedResult<ProfessionalSummary> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [busyId, setBusyId] = useState<string | null>(null);

  const [rejectTarget, setRejectTarget] = useState<ProfessionalSummary | null>(null);
  const [rejectReason, setRejectReason] = useState('');

  const loadProfessionals = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await adminApi.getProfessionals({
        status: statusFilter,
        page,
        pageSize: 12,
      });
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر تحميل قائمة المتخصصين.');
    } finally {
      setLoading(false);
    }
  }, [statusFilter, page]);

  useEffect(() => {
    void loadProfessionals();
  }, [loadProfessionals]);

  const handleApprove = async (pro: ProfessionalSummary) => {
    setBusyId(pro.id);
    setError('');
    setNotice('');
    try {
      await adminApi.approveProfessional(pro.id);
      setNotice(`تم اعتماد حساب ${pro.fullName} بنجاح.`);
      await loadProfessionals();
      onMutated();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر اعتماد الحساب.');
    } finally {
      setBusyId(null);
    }
  };

  const handleRejectSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!rejectTarget) return;

    const cleanReason = rejectReason.trim();
    if (!cleanReason) {
      setError('من فضلك اكتبي سبب الرفض.');
      return;
    }

    setBusyId(rejectTarget.id);
    setError('');
    setNotice('');
    try {
      await adminApi.rejectProfessional(rejectTarget.id, cleanReason);
      setNotice(`تم رفض طلب ${rejectTarget.fullName}.`);
      setRejectTarget(null);
      setRejectReason('');
      await loadProfessionals();
      onMutated();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'تعذر رفض الطلب.');
    } finally {
      setBusyId(null);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap gap-2" role="tablist" aria-label="تصفية حالة الاعتماد">
          {statusOptions.map((opt) => (
            <button
              key={opt.label}
              type="button"
              onClick={() => {
                setStatusFilter(opt.value);
                setPage(1);
                setNotice('');
              }}
              className={`min-h-[42px] rounded-full px-4 text-sm font-bold transition-colors ${
                statusFilter === opt.value
                  ? 'bg-primary text-white'
                  : 'border border-line bg-surface text-ink hover:border-primary hover:text-primary'
              }`}
            >
              {opt.label}
            </button>
          ))}
        </div>

        {data && (
          <span className="text-sm font-semibold text-ink-soft">
            إجمالي النتائج: {toArabicDigits(data.totalCount)}
          </span>
        )}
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

      {loading ? (
        <div className="space-y-4">
          {[0, 1, 2].map((i) => (
            <div key={i} className="h-36 animate-pulse rounded-card border border-line bg-surface" />
          ))}
        </div>
      ) : !data || data.items.length === 0 ? (
        <div className="rounded-card border border-line bg-surface p-8 text-center shadow-soft">
          <p className="text-lg font-bold text-ink">لا توجد طلبات مطابقة للتصفية الحالية.</p>
        </div>
      ) : (
        <>
          <ul className="space-y-4">
            {data.items.map((pro) => {
              const badge = statusBadge[pro.status.toLowerCase()] ?? statusBadge.pending;
              const isDoctor = pro.roleOrType.toLowerCase() === 'doctor';
              const isBusy = busyId === pro.id;

              return (
                <li
                  key={pro.id}
                  className="rounded-card border border-line bg-surface p-6 shadow-soft"
                >
                  <div className="flex flex-wrap items-start justify-between gap-4">
                    <div className="flex min-w-0 flex-1 items-start gap-3">
                      <span className="flex h-12 w-12 shrink-0 items-center justify-center rounded-2xl bg-primary-light text-primary">
                        {isDoctor ? (
                          <StethoscopeIcon className="h-6 w-6" aria-hidden="true" />
                        ) : (
                          <UserRoundCheckIcon className="h-6 w-6" aria-hidden="true" />
                        )}
                      </span>
                      <div className="min-w-0 flex-1">
                        <div className="flex flex-wrap items-center gap-2">
                          <h3 className="text-xl font-bold text-ink">{pro.fullName}</h3>
                          <span className="rounded-full bg-cream px-3 py-0.5 text-xs font-bold text-ink-soft">
                            {isDoctor ? 'دكتور' : 'أخصائي متابعة'}
                          </span>
                          <span className={`rounded-full px-3 py-0.5 text-xs font-bold ${badge.cls}`}>
                            {badge.label}
                          </span>
                        </div>

                        <div className="mt-1.5 flex flex-wrap items-center gap-x-4 gap-y-1 text-sm text-ink-soft">
                          <span dir="ltr">{pro.email}</span>
                          {pro.phoneNumber && (
                            <span className="inline-flex items-center gap-1">
                              <PhoneIcon className="h-3.5 w-3.5 text-primary" aria-hidden="true" />
                              <span dir="ltr">{pro.phoneNumber}</span>
                            </span>
                          )}
                          {(pro.area || pro.governorate) && (
                            <span className="inline-flex items-center gap-1">
                              <MapPinIcon className="h-3.5 w-3.5 text-primary" aria-hidden="true" />
                              <span>{[pro.area, pro.governorate].filter(Boolean).join('، ')}</span>
                            </span>
                          )}
                        </div>

                        <dl className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                          <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                            <dt className="text-xs font-semibold text-ink-soft">التخصص</dt>
                            <dd className="mt-0.5 text-sm font-bold text-ink">
                              {pro.specialty || 'غير محدد'}
                            </dd>
                          </div>

                          {pro.licenseNo && (
                            <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                              <dt className="text-xs font-semibold text-ink-soft">
                                {isDoctor ? 'رقم القيد بالنقابة' : 'رقم الترخيص'}
                              </dt>
                              <dd dir="ltr" className="mt-0.5 text-end text-sm font-bold text-ink">
                                {pro.licenseNo}
                              </dd>
                            </div>
                          )}

                          {pro.experienceYears !== null && pro.experienceYears !== undefined && (
                            <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                              <dt className="text-xs font-semibold text-ink-soft">سنوات الخبرة</dt>
                              <dd className="mt-0.5 text-sm font-bold text-ink">
                                {toArabicDigits(pro.experienceYears)} سنة
                              </dd>
                            </div>
                          )}

                          {isDoctor && pro.price !== null && pro.price !== undefined && (
                            <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                              <dt className="text-xs font-semibold text-ink-soft">سعر الكشف</dt>
                              <dd className="mt-0.5 text-sm font-bold text-ink">
                                {toArabicDigits(pro.price)} ج.م
                              </dd>
                            </div>
                          )}

                          {(pro.clinicName || pro.workplace) && (
                            <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                              <dt className="text-xs font-semibold text-ink-soft">
                                {isDoctor ? 'العيادة / المركز' : 'جهة العمل'}
                              </dt>
                              <dd className="mt-0.5 text-sm font-bold text-ink">
                                {pro.clinicName || pro.workplace}
                              </dd>
                            </div>
                          )}

                          <div className="rounded-2xl bg-cream px-3.5 py-2.5">
                            <dt className="text-xs font-semibold text-ink-soft">تاريخ التقديم</dt>
                            <dd className="mt-0.5 text-sm font-bold text-ink">
                              {longDate(pro.submittedAt.slice(0, 10))}
                            </dd>
                          </div>

                          {pro.clinicAddress && (
                            <div className="rounded-2xl bg-cream px-3.5 py-2.5 sm:col-span-2 lg:col-span-3">
                              <dt className="text-xs font-semibold text-ink-soft">عنوان العيادة</dt>
                              <dd className="mt-0.5 text-sm font-bold text-ink">
                                {pro.clinicAddress}
                              </dd>
                            </div>
                          )}
                        </dl>

                        {pro.bio && (
                          <div className="mt-3 rounded-2xl border border-line/60 bg-cream/60 px-4 py-3 text-sm">
                            <p className="text-xs font-semibold text-ink-soft">النبذة التعريفية</p>
                            <p className="mt-1 leading-relaxed text-ink">{pro.bio}</p>
                          </div>
                        )}

                        {pro.rejectionReason && pro.status.toLowerCase() === 'rejected' && (
                          <div className="mt-3 rounded-2xl bg-error-tint px-4 py-2.5 text-sm text-error">
                            <strong>سبب الرفض:</strong> {pro.rejectionReason}
                          </div>
                        )}

                        {pro.documents.length > 0 && (
                          <ul className="mt-3 flex flex-wrap gap-2">
                            {pro.documents.map((doc) => (
                              <li
                                key={doc.fileId || doc.name}
                                className="inline-flex items-center gap-1.5 rounded-full border border-line bg-cream px-3 py-1 text-xs font-semibold text-ink"
                              >
                                <FileTextIcon className="h-3.5 w-3.5 text-primary" aria-hidden="true" />
                                {doc.label ? `${doc.label}: ` : ''}
                                {doc.name}
                              </li>
                            ))}
                          </ul>
                        )}
                      </div>
                    </div>

                    <div className="flex flex-wrap items-center gap-2">
                      {pro.status.toLowerCase() !== 'approved' && (
                        <Button
                          type="button"
                          variant="accent"
                          disabled={isBusy}
                          onClick={() => handleApprove(pro)}
                        >
                          <CheckCircle2Icon className="h-4 w-4" aria-hidden="true" />
                          {isBusy ? 'جارٍ التنفيذ...' : 'اعتماد'}
                        </Button>
                      )}

                      {pro.status.toLowerCase() !== 'rejected' && (
                        <Button
                          type="button"
                          variant="secondary"
                          disabled={isBusy}
                          onClick={() => {
                            setRejectTarget(pro);
                            setRejectReason('');
                            setError('');
                          }}
                        >
                          <XCircleIcon className="h-4 w-4 text-error" aria-hidden="true" />
                          رفض
                        </Button>
                      )}
                    </div>
                  </div>
                </li>
              );
            })}
          </ul>

          <Pagination page={data.page} totalPages={data.totalPages} onPageChange={setPage} />
        </>
      )}

      {rejectTarget && (
        <div
          role="dialog"
          aria-modal="true"
          aria-labelledby="reject-pro-title"
          className="fixed inset-0 z-50 flex items-center justify-center bg-ink/40 p-4 backdrop-blur-sm"
        >
          <form
            onSubmit={handleRejectSubmit}
            className="w-full max-w-md rounded-card border border-line bg-surface p-6 shadow-xl"
          >
            <div className="flex items-center justify-between gap-3">
              <h3 id="reject-pro-title" className="text-xl font-bold text-ink">
                رفض طلب {rejectTarget.fullName}
              </h3>
              <button
                type="button"
                onClick={() => setRejectTarget(null)}
                className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                aria-label="إغلاق"
              >
                <XIcon className="h-5 w-5" />
              </button>
            </div>

            <label className="mt-4 block space-y-2">
              <span className="text-sm font-bold text-ink">سبب الرفض (مطلوب)</span>
              <textarea
                required
                rows={3}
                value={rejectReason}
                onChange={(e) => setRejectReason(e.target.value)}
                placeholder="اكتبي سبب الرفض ليظهر في سجل التدقيق..."
                className="w-full rounded-xl border border-line bg-cream/40 p-3 text-ink outline-none focus:border-primary"
              />
            </label>

            <div className="mt-5 flex justify-end gap-2">
              <Button
                type="button"
                variant="ghost"
                disabled={busyId === rejectTarget.id}
                onClick={() => setRejectTarget(null)}
              >
                إلغاء
              </Button>
              <Button
                type="submit"
                variant="primary"
                disabled={busyId === rejectTarget.id}
              >
                {busyId === rejectTarget.id ? 'جارٍ الرفض...' : 'تأكيد الرفض'}
              </Button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
}
