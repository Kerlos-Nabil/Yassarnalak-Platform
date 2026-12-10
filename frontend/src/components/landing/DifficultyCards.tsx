



import { Link } from 'react-router-dom';
import {
  ArrowLeftIcon,
  BookOpenIcon,
  BrainIcon,
} from 'lucide-react';

import { SectionHeading } from '../ui/SectionHeading';

export function DifficultyCards() {
  return (
    <section
      id="difficulties"
      aria-labelledby="difficulties-title"
      className="relative overflow-hidden py-24"
      dir="rtl"
    >
      <div
        className="pointer-events-none absolute inset-0 bg-gradient-to-b from-transparent via-surface/50 to-transparent"
        aria-hidden="true"
      />

      <div className="relative z-10 mx-auto max-w-[1140px] px-6">
         <SectionHeading
  id="difficulties-title"
  title="دليلك لفهم عسر القراءة"
  description="افهم عسر القراءة بشكل أفضل، وتعرّف على علاماته وطرق التعامل معه ودعم من يواجهونهم."
/>

        <div className="mt-14">
          <div   className="group relative overflow-hidden rounded-card border border-line bg-surface p-8 transition-shadow duration-200 hover:shadow-sm md:p-12">

            <div className="pointer-events-none absolute -left-20 -top-20 h-64 w-64 rounded-full bg-primary/5 blur-3xl transition-all duration-500 group-hover:bg-primary/10" />

            <div className="relative z-10 flex flex-col items-start justify-between gap-10 md:flex-row md:items-center">

              <div className="flex flex-1 flex-col gap-6 sm:flex-row sm:items-start">

                <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-2xl bg-primary-light text-primary transition-all duration-500 group-hover:rotate-6 group-hover:scale-110">
                  <BookOpenIcon className="h-8 w-8" />
                </div>

                <div className="max-w-2xl">
                  <span className="mb-3 inline-flex items-center gap-2 rounded-full bg-primary/10 px-3 py-1 text-xs font-bold text-primary">
                    <BrainIcon className="h-3.5 w-3.5" />
                    دليل تعليمي
                  </span>

                  <h3 className="text-2xl font-bold tracking-tight text-ink md:text-3xl">
                    عسر القراءة (Dyslexia)
                  </h3>

                  <p className="mt-4 text-sm leading-8 text-ink-soft md:text-base">
                    عسر القراءة اختلاف في طريقة معالجة الدماغ للغة المكتوبة،
                    وقد يجعل تعلم القراءة والتهجئة أكثر صعوبة.
                    اكتشف كيف يظهر، وما العلامات التي يمكن ملاحظتها،
                    وكيف يمكن تقديم الدعم المناسب.
                  </p>
                </div>
              </div>

              <Link
                to="/dyslexia"
                 className="group/button inline-flex shrink-0 items-center gap-2 rounded-lg bg-primary px-5 py-3 text-sm font-semibold text-white transition-opacity duration-200 hover:opacity-90"
              >
                <span>اقرأ المزيد</span>

                <ArrowLeftIcon className="h-4 w-4 transition-transform duration-300 group-hover/button:-translate-x-2" />
              </Link>

            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
