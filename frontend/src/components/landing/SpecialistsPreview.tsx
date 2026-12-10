 
 
import { useEffect, useState } from 'react';
import { NavLink } from 'react-router-dom';
import { ArrowLeftIcon, ArrowRightIcon } from 'lucide-react';

import { Button } from '../ui/Button';
import { SectionHeading } from '../ui/SectionHeading';
import { doctorsApi } from '../../api/doctors';
import type { DoctorSummary } from '../../types/booking';

const DOCTORS_PER_PAGE = 3;

export function SpecialistsPreview() {
  const [doctors, setDoctors] = useState<DoctorSummary[]>([]);
  const [currentPage, setCurrentPage] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);

  useEffect(() => {
    let isMounted = true;

    async function fetchDoctors() {
      try {
        setLoading(true);
        setError(false);

        const response = await doctorsApi.getDoctors({
          page: 1,
          pageSize: 100,
        });

        if (isMounted) {
          setDoctors(response.items ?? []);
        }
      } catch {
        if (isMounted) {
          setError(true);
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    fetchDoctors();

    return () => {
      isMounted = false;
    };
  }, []);

  const totalPages = Math.ceil(doctors.length / DOCTORS_PER_PAGE);
  const showArrows = doctors.length > DOCTORS_PER_PAGE;

  const visibleDoctors = doctors.slice(
    currentPage * DOCTORS_PER_PAGE,
    (currentPage + 1) * DOCTORS_PER_PAGE
  );

  const nextPage = () => {
    setCurrentPage((prev) => (prev + 1) % totalPages);
  };

  const previousPage = () => {
    setCurrentPage((prev) => (prev - 1 + totalPages) % totalPages);
  };

  return (
    <section
      id="specialists"
      aria-labelledby="specialists-title"
      className="py-24 relative overflow-hidden"
      dir="rtl"
    >
      <div className="mx-auto max-w-[1140px] px-6 relative z-10">

        <div className="flex flex-wrap items-end justify-between gap-6">
          <SectionHeading
            id="specialists-title"
            title="أخصائيون معتمدون بانتظاركم"
            description="تعرّفوا على الأطباء والأخصائيين المتاحين على منصتنا."
          />

          <NavLink
            to="/doctors"
            className="group inline-flex items-center gap-2 text-sm font-bold text-primary transition-colors hover:text-primary/80"
          >
            <span>عرض كل الأخصائيين</span>
            <ArrowLeftIcon
              className="h-4 w-4 transition-transform duration-300 group-hover:translate-x-1"
              aria-hidden="true"
            />
          </NavLink>
        </div>

        {loading ? (
          <div className="mt-14 py-16 text-center text-ink-soft">
            جاري تحميل الأطباء...
          </div>
        ) : error ? (
          <div className="mt-14 py-16 text-center text-ink-soft">
            حدث خطأ أثناء تحميل الأطباء. حاول مرة أخرى لاحقًا.
          </div>
        ) : doctors.length === 0 ? (
          <div className="mt-14 py-16 text-center text-ink-soft">
            لا يوجد أطباء متاحون حاليًا.
          </div>
        ) : (
          <div className="relative mt-14">

            {showArrows && (
              <>
                <button
                  type="button"
                  onClick={previousPage}
                  aria-label="الأطباء السابقون"
                  className="absolute right-0 top-1/2 z-20 flex h-10 w-10 -translate-y-1/2 items-center justify-center rounded-full border border-line bg-surface shadow-md transition-all hover:bg-primary hover:text-white md:-right-5"
                >
                  <ArrowRightIcon className="h-5 w-5" />
                </button>

                <button
                  type="button"
                  onClick={nextPage}
                  aria-label="الأطباء التاليون"
                  className="absolute left-0 top-1/2 z-20 flex h-10 w-10 -translate-y-1/2 items-center justify-center rounded-full border border-line bg-surface shadow-md transition-all hover:bg-primary hover:text-white md:-left-5"
                >
                  <ArrowLeftIcon className="h-5 w-5" />
                </button>
              </>
            )}

            <ul className={`grid gap-6 md:grid-cols-3 ${showArrows ? 'px-9 md:px-0' : ''}`}>
              {visibleDoctors.map((doctor) => (
                <li
                  key={doctor.id}
                  className="group relative flex flex-col rounded-card border border-line/70 bg-surface p-7 transition-all duration-300 ease-out hover:-translate-y-1.5 hover:shadow-[0_12px_32px_-8px_rgba(0,0,0,0.06)]"
                >

                  <div className="flex items-center gap-4">
                    <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-full bg-primary/10 text-xl font-bold text-primary ring-2 ring-line/50">
                      {doctor.name?.charAt(0) || '؟'}
                    </div>

                    <div className="min-w-0">
                      <h3 className="truncate text-lg font-bold tracking-tight text-ink">
                        {doctor.name}
                      </h3>

                      <p className="mt-0.5 truncate text-sm text-ink-soft">
                        {doctor.specialty}
                      </p>
                    </div>
                  </div>

                  <dl className="mt-8 grid grid-cols-2 gap-4 border-t border-line/50 pt-5 text-xs sm:text-sm">

                    <div className="space-y-1">
                      <dt className="font-normal text-ink-soft">
                        الخبرة
                      </dt>
                      <dd className="font-bold text-ink">
                        {doctor.experienceYears != null
                          ? `${doctor.experienceYears} سنة`
                          : 'غير محدد'}
                      </dd>
                    </div>

                    <div className="space-y-1">
                      <dt className="font-normal text-ink-soft">
                        العيادة
                      </dt>
                      <dd
                        className="truncate font-bold text-ink"
                        title={doctor.clinicName || ''}
                      >
                        {doctor.clinicName || 'غير محدد'}
                      </dd>
                    </div>

                  </dl>

                  <div className="mt-8 border-t border-line/30 pt-4">
                    <Button
                      variant="secondary"
                      to={`/doctors/${doctor.id}`}
                    >
                      عرض الملف
                    </Button>
                  </div>

                </li>
              ))}
            </ul>

          </div>
        )}
      </div>
    </section>
  );
}
