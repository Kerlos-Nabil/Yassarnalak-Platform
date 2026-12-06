import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import {
  ArrowRightIcon,
  CheckCircle2Icon,
  LockIcon,
  SendIcon,
} from 'lucide-react';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { Field, inputClass } from '../components/signup/Field';
import { communityCategories } from '../components/community/categoryMeta';
import { communityApi } from '../api/community';
import { ApiError } from '../api/client';
import type { MyQuestion } from '../types/community';

export function AskQuestionPage() {
  const [category, setCategory] = useState('dyslexia');
  const [title, setTitle] = useState('');
  const [body, setBody] = useState('');
  const [errors, setErrors] = useState<{ title?: string; body?: string; form?: string }>({});
  const [submitting, setSubmitting] = useState(false);
  const [created, setCreated] = useState<MyQuestion | null>(null);

  const validate = () => {
    const next: typeof errors = {};
    const t = title.trim();
    const b = body.trim();
    if (t.length < 5 || t.length > 200) {
      next.title = 'عنوان السؤال يجب أن يكون بين 5 و 200 حرف.';
    }
    if (b.length < 10 || b.length > 2000) {
      next.body = 'تفاصيل السؤال يجب أن تكون بين 10 و 2000 حرف.';
    }
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;

    setSubmitting(true);
    setErrors({});
    try {
      const result = await communityApi.submitQuestion({
        category,
        title: title.trim(),
        body: body.trim(),
      });
      setCreated(result);
      setTitle('');
      setBody('');
    } catch (err) {
      if (err instanceof ApiError) {
        setErrors({
          title: err.errors?.title?.[0],
          body: err.errors?.body?.[0],
          form: err.message,
        });
      } else {
        setErrors({ form: 'تعذر إرسال السؤال. حاول مرة أخرى.' });
      }
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />
      <main className="mx-auto max-w-[760px] px-6 py-10">
        <Link
          to="/community"
          className="inline-flex min-h-[44px] items-center gap-2 font-bold text-primary hover:underline"
        >
          <ArrowRightIcon className="h-5 w-5" aria-hidden="true" />
          العودة إلى المجتمع
        </Link>

        <section className="mt-4 rounded-card border border-line bg-surface p-6 shadow-soft md:p-8">
          <h1 className="text-3xl font-bold text-ink">اسأل أخصائي</h1>
          <p className="mt-1 text-ink-soft">
            أرسل سؤالك مباشرة إلى الأخصائيين الموثّقين. سؤالك يظل خاصًا ولا يُنشر في المجتمع العام إلا بموافقة الأخصائي بعد الإجابة ومن دون أي بيانات شخصية.
          </p>

          <p className="mt-4 flex items-start gap-2 rounded-2xl border border-line bg-cream/70 p-4 text-sm text-ink-soft">
            <LockIcon className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            لخصوصيتك وخصوصية طفلك، يُفضّل عدم كتابة الاسم الحقيقي للطفل أو بيانات الاتصال داخل نص السؤال.
          </p>

          {created ? (
            <div className="mt-6 rounded-2xl border border-success/30 bg-success-tint/50 p-6 text-center">
              <CheckCircle2Icon className="mx-auto h-12 w-12 text-success-ink" aria-hidden="true" />
              <h2 className="mt-3 text-2xl font-bold text-ink">تم إرسال سؤالك بنجاح</h2>
              <p className="mt-1 text-ink-soft">
                حالة السؤال الآن: <strong>بانتظار إجابة الأخصائي (خاص)</strong>. يمكنك متابعة الرد من صفحة «أسئلتي».
              </p>
              <div className="mt-5 flex flex-wrap justify-center gap-3">
                <Button to="/community/my-questions" variant="primary">
                  عرض أسئلتي
                </Button>
                <Button
                  type="button"
                  variant="secondary"
                  onClick={() => setCreated(null)}
                >
                  إرسال سؤال آخر
                </Button>
              </div>
            </div>
          ) : (
            <form onSubmit={handleSubmit} noValidate className="mt-6 space-y-5">
              {errors.form && (
                <p role="alert" className="rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error">
                  {errors.form}
                </p>
              )}

              <Field id="q-category" label="التصنيف">
                <select
                  id="q-category"
                  className={inputClass}
                  value={category}
                  onChange={(e) => setCategory(e.target.value)}
                >
                  {communityCategories.map((c) => (
                    <option key={c.key} value={c.key}>
                      {c.label}
                    </option>
                  ))}
                </select>
              </Field>

              <Field id="q-title" label="عنوان السؤال" error={errors.title}>
                <input
                  id="q-title"
                  type="text"
                  className={inputClass}
                  value={title}
                  onChange={(e) => {
                    setTitle(e.target.value);
                    setErrors((prev) => ({ ...prev, title: '', form: '' }));
                  }}
                  placeholder="مثال: ابني يخلط بين الحروف المتشابهة أثناء القراءة"
                />
              </Field>

              <Field id="q-body" label="تفاصيل السؤال" error={errors.body}>
                <textarea
                  id="q-body"
                  className={`${inputClass} min-h-[140px] py-3`}
                  value={body}
                  onChange={(e) => {
                    setBody(e.target.value);
                    setErrors((prev) => ({ ...prev, body: '', form: '' }));
                  }}
                  placeholder="اشرح الموقف أو الصعوبة التي يواجهها الطفل والخطوات التي جربتها..."
                />
              </Field>

              <div className="flex flex-wrap items-center justify-end gap-3 pt-2">
                <Button to="/community/my-questions" variant="ghost">
                  أسئلتي السابقة
                </Button>
                <Button type="submit" variant="accent" size="lg" disabled={submitting}>
                  <SendIcon aria-hidden="true" />
                  {submitting ? 'جاري الإرسال…' : 'إرسال السؤال'}
                </Button>
              </div>
            </form>
          )}
        </section>
      </main>
    </div>
  );
}
