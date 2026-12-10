 
import { useCallback, useEffect, useState } from 'react';
import { Link, Navigate } from 'react-router-dom';
import {
  ArrowRightIcon,
  BadgeCheckIcon,
  BuildingIcon,
  CalendarClockIcon,
  MapPinIcon,
  SearchIcon,
  StarIcon,
  XIcon,
} from 'lucide-react';

import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { inputClass } from '../components/signup/Field';
import { Pagination } from '../components/community/Pagination';
import { useAuth } from '../auth/AuthContext';
import { doctorsApi } from '../api/doctors';
import { ApiError } from '../api/client';
import type { PagedResult } from '../types/community';
import type { DoctorSummary } from '../types/booking';
import { governorateNames, governorates } from '../data/signup';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

type Sort = 'near' | 'rating' | 'price';

function formatNextFreeSlot(raw?: string | null): string | null {
  if (!raw) return null;

  const [datePart, slotPart] = raw.split(' — ');

  if (!datePart || !slotPart) return raw;

  return `${longDate(datePart)} — ${slotPart}`;
}

export function Doctors() {
  const { user } = useAuth();

  const [governorate, setGovernorate] = useState<string>(
    user?.role === 'parent' ? user.governorate : ''
  );

  const [area, setArea] = useState('');
  const [query, setQuery] = useState('');
  const [sort, setSort] = useState<Sort>('near');
  const [page, setPage] = useState(1);

  const [data, setData] = useState<PagedResult<DoctorSummary> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const areas = governorate
    ? governorates[governorate] ?? []
    : [];

  const changeGovernorate = (g: string) => {
    setGovernorate(g);
    setArea('');
    setPage(1);
  };

  const clear = () => {
    setGovernorate('');
    setArea('');
    setQuery('');
    setPage(1);
  };

  const hasFilters = Boolean(governorate || area || query);

  const loadDoctors = useCallback(async () => {
    setLoading(true);
    setError('');

    try {
      const res = await doctorsApi.getDoctors({
        governorate: governorate || undefined,
        area: area || undefined,
        search: query.trim() || undefined,
        sort,
        page,
        pageSize: 12,
      });

      setData(res);
    } catch (err) {
      setError(
        err instanceof ApiError
          ? err.message
          : 'تعذر تحميل قائمة الأطباء.'
      );
    } finally {
      setLoading(false);
    }
  }, [governorate, area, query, sort, page]);

  useEffect(() => {
    loadDoctors();
  }, [loadDoctors]);

  if (user?.role === 'child') {
    return <Navigate to="/child" replace />;
  }

  const items = data?.items ?? [];
  const total = data?.totalCount ?? 0;

  return (
    <div className="min-h-screen w-full bg-cream" dir="rtl">
      <AccountHeader />

      <main className="mx-auto max-w-[1140px] px-6 py-12">
        <div className="mb-6">
          <Link
            to="/"
            className="inline-flex min-h-[44px] items-center gap-2 text-sm font-semibold text-primary transition-colors hover:text-primary/80"
          >
            <ArrowRightIcon
              className="h-4 w-4"
              aria-hidden="true"
            />
            <span>العودة إلى الصفحة الرئيسية</span>
          </Link>
        </div>

        <div className="space-y-2">
          <h1 className="text-3xl font-bold tracking-tight text-ink sm:text-4xl">
            الأطباء المعتمدون
          </h1>

          <p className="text-base text-ink-soft">
            اختار دكتور قريب منك، واقرأ عنه، واحجز كشف.
          </p>
        </div>

        <form
          role="search"
          aria-label="تصفية الأطباء"
          onSubmit={(e) => e.preventDefault()}
          className="mt-8 rounded-card border border-line/70 bg-surface p-6 shadow-xs"
        >
          <div className="grid gap-5 md:grid-cols-3">
            <div>
              <label
                htmlFor="f-gov"
                className="mb-2 block text-sm font-bold text-ink"
              >
                المحافظة
              </label>

              <select
                id="f-gov"
                className={inputClass}
                value={governorate}
                onChange={(e) => changeGovernorate(e.target.value)}
              >
                <option value="">كل المحافظات</option>

                {governorateNames.map((g) => (
                  <option key={g} value={g}>
                    {g}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label
                htmlFor="f-area"
                className="mb-2 block text-sm font-bold text-ink"
              >
                المنطقة
              </label>

              <select
                id="f-area"
                className={inputClass}
                value={area}
                onChange={(e) => {
                  setArea(e.target.value);
                  setPage(1);
                }}
                disabled={!governorate}
              >
                <option value="">
                  {governorate
                    ? 'كل المناطق'
                    : 'اختر المحافظة أولًا'}
                </option>

                {areas.map((a) => (
                  <option key={a} value={a}>
                    {a}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label
                htmlFor="f-q"
                className="mb-2 block text-sm font-bold text-ink"
              >
                بحث بالاسم
              </label>

              <div className="relative">
                <SearchIcon
                  className="pointer-events-none absolute left-4 top-1/2 h-5 w-5 -translate-y-1/2 text-ink-soft"
                  aria-hidden="true"
                />

                <input
                  id="f-q"
                  className={`${inputClass} pl-12`}
                  value={query}
                  onChange={(e) => {
                    setQuery(e.target.value);
                    setPage(1);
                  }}
                  placeholder="اسم الدكتور أو المركز"
                />
              </div>
            </div>
          </div>

          <div className="mt-6 flex flex-wrap items-center justify-between gap-4 border-t border-line/40 pt-4">
            <div className="flex items-center gap-3">
              <label
                htmlFor="f-sort"
                className="text-sm font-bold text-ink"
              >
                ترتيب:
              </label>

              <select
                id="f-sort"
                className={`${inputClass} !min-h-[44px] w-auto text-sm`}
                value={sort}
                onChange={(e) => {
                  setSort(e.target.value as Sort);
                  setPage(1);
                }}
              >
                <option value="near">الافتراضي</option>
                <option value="rating">الأعلى تقييمًا</option>
                <option value="price">الأقل سعرًا</option>
              </select>
            </div>

            {hasFilters && (
              <button
                type="button"
                onClick={clear}
                className="inline-flex min-h-[44px] items-center gap-2 rounded-full px-4 text-sm font-bold text-primary transition-colors hover:bg-primary-light/60"
              >
                <XIcon
                  className="h-4 w-4"
                  aria-hidden="true"
                />
                <span>مسح التصفية</span>
              </button>
            )}
          </div>
        </form>

        {error && (
          <p
            role="alert"
            className="mt-6 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error"
          >
            {error}
          </p>
        )}

        <p
          role="status"
          className="mt-8 text-base font-bold text-ink"
        >
          {loading
            ? 'جاري تحميل الأطباء…'
            : total
              ? `${toArabicDigits(total)} ${
                  total > 2 && total < 11 ? 'أطباء' : 'دكتور'
                }`
              : 'مفيش نتائج'}
        </p>

        {loading ? (
          <div className="mt-6 grid gap-6 md:grid-cols-2">
            {[1, 2, 3, 4].map((n) => (
              <div
                key={n}
                className="h-64 animate-pulse rounded-card border border-line bg-surface p-7"
              />
            ))}
          </div>
        ) : items.length === 0 ? (
          <div className="mt-4 rounded-card border border-dashed border-line/80 bg-surface p-12 text-center shadow-xs">
            <p className="text-xl font-bold text-ink">
              مفيش دكاترة بالمواصفات دي لسه
            </p>

            <p className="mt-2 text-base text-ink-soft">
              جرّب منطقة تانية أو شيل بعض الفلاتر.
            </p>

            {hasFilters && (
              <Button
                variant="secondary"
                className="mt-6"
                onClick={clear}
              >
                مسح التصفية
              </Button>
            )}
          </div>
        ) : (
          <>
            <ul className="mt-6 grid gap-6 md:grid-cols-2">
              {items.map((d) => {
                const next = formatNextFreeSlot(d.nextFreeSlot);

                return (
                  <li
                    key={d.id}
                    className="group flex flex-col rounded-card border border-line/70 bg-surface p-7 shadow-xs transition-all duration-300 hover:shadow-md"
                  >
                    <div className="flex items-start gap-4">
                      <span
                        aria-hidden="true"
                        className="flex h-16 w-16 shrink-0 items-center justify-center rounded-2xl bg-primary-light text-2xl font-bold text-primary shadow-xs"
                      >
                        {d.name.replace('د. ', '').charAt(0)}
                      </span>

                      <div className="min-w-0 flex-1">
                        <h2 className="text-xl font-bold tracking-tight text-ink">
                          <Link
                            to={`/doctors/${d.id}`}
                            className="transition-colors hover:text-primary"
                          >
                            {d.name}
                          </Link>
                        </h2>

                        <div className="mt-2 flex items-center gap-2">
                          <span className="inline-flex items-center gap-1 rounded-full bg-success-tint px-3 py-0.5 text-xs font-bold text-success-ink">
                            <BadgeCheckIcon
                              className="h-3.5 w-3.5 text-success"
                              aria-hidden="true"
                            />
                            <span>موثّق</span>
                          </span>
                        </div>
                      </div>

                      {d.avgRating !== null &&
                        d.avgRating !== undefined && (
                          <span className="inline-flex shrink-0 items-center gap-1 rounded-full bg-warning-tint px-3 py-1 text-sm font-bold text-warning-ink">
                            <StarIcon
                              className="h-4 w-4 fill-current"
                              aria-hidden="true"
                            />
                            <span>{toArabicDigits(d.avgRating)}</span>
                          </span>
                        )}
                    </div>

                    <dl className="mt-6 space-y-2.5 border-t border-line/40 pt-5 text-sm text-ink-soft">
                      <div className="flex items-center gap-2.5">
                        <BuildingIcon
                          className="h-4 w-4 shrink-0 text-primary"
                          aria-hidden="true"
                        />

                        <dt className="sr-only">المركز</dt>

                        <dd className="truncate font-medium text-ink">
                          {d.clinicName || 'عيادة خاصة'}
                        </dd>
                      </div>

                      <div className="flex items-center gap-2.5">
                        <MapPinIcon
                          className="h-4 w-4 shrink-0 text-primary"
                          aria-hidden="true"
                        />

                        <dt className="sr-only">المكان</dt>

                        <dd className="font-medium text-ink">
                          {[d.area, d.governorate]
                            .filter(Boolean)
                            .join('، ') || 'غير محدد'}
                        </dd>
                      </div>

                      <div className="flex items-center gap-2.5">
                        <CalendarClockIcon
                          className="h-4 w-4 shrink-0 text-primary"
                          aria-hidden="true"
                        />

                        <dt className="sr-only">أقرب ميعاد</dt>

                        <dd className="font-medium text-ink">
                          {next ?? 'مفيش مواعيد متاحة حاليًا'}
                        </dd>
                      </div>
                    </dl>

                    <div className="mt-6 flex flex-wrap items-center justify-between gap-4 border-t border-line/40 pt-5">
                      <p className="text-lg font-bold text-ink">
                        {d.price > 0
                          ? `${toArabicDigits(d.price)} ج.م`
                          : 'السعر عند التواصل'}
                      </p>

                      <div className="flex gap-2.5">
                        <Button
                          variant="secondary"
                          to={`/doctors/${d.id}`}
                        >
                          عرض الملف
                        </Button>

                        <Button
                          variant="accent"
                          to={`/doctors/${d.id}#book`}
                        >
                          احجز كشف
                        </Button>
                      </div>
                    </div>
                  </li>
                );
              })}
            </ul>

            {data && (
              <Pagination
                page={data.page}
                totalPages={data.totalPages}
                onPageChange={(nextPage) => setPage(nextPage)}
              />
            )}
          </>
        )}
      </main>
    </div>
  );
}
