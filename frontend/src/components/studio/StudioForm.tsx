 
 
 
 
import React from 'react';
import { CircleAlertIcon, FileAudioIcon } from 'lucide-react';

import { TemplatePicker } from './TemplatePicker';
import { OptionsEditor } from './OptionsEditor';
import { DifficultySelector } from './DifficultySelector';

import { LearningDifficulty } from '../../api/exercises';
import type { ExerciseTemplateDto } from '../../api/exerciseTemplates';

import type {
  DifficultyLevel,
  DraftErrors,
  ExerciseDraft,
} from '../../types/studio';

interface StudioFormProps {
  draft: ExerciseDraft;
  templates: ExerciseTemplateDto[];
  template: ExerciseTemplateDto | null;
  templatesLoading: boolean;
  templateLoading: boolean;
  managedChildren: Array<{ id: string; name: string }>;
  childrenLoading: boolean;
  selectedChildIds: string[];
  onToggleChild: (id: string) => void;
  errors: DraftErrors;
  onSelectTemplate: (id: string) => void;
  onUpdate: (patch: Partial<ExerciseDraft>) => void;
  onUpdateOption: (id: string, text: string) => void;
  onAddOption: () => void;
  onRemoveOption: (id: string) => void;
}

const inputClass =
  'h-12 w-full rounded-xl border bg-white px-4 text-base text-ink placeholder:text-ink-soft/70 transition-colors duration-200';

function FieldError({ message }: { message?: string }) {
  if (!message) return null;

  return (
    <p className="mt-1.5 flex items-center gap-1.5 text-sm font-semibold text-error">
      <CircleAlertIcon className="h-4 w-4" aria-hidden="true" />
      {message}
    </p>
  );
}

function formatFileSize(bytes: number): string {
  if (bytes < 1024 * 1024) {
    return `${(bytes / 1024).toFixed(0)} KB`;
  }

  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

export function StudioForm({
  draft,
  templates,
  template,
  templatesLoading,
  templateLoading,
  managedChildren,
  childrenLoading,
  selectedChildIds,
  onToggleChild,
  errors,
  onSelectTemplate,
  onUpdate,
  onUpdateOption,
  onAddOption,
  onRemoveOption,
}: StudioFormProps) {
  const questionField = template?.fields.find(
    (field) => field.key === 'question'
  );

  const audioTextField = template?.fields.find(
    (field) => field.key === 'audioText'
  );

  const optionsField = template?.fields.find(
    (field) => field.key === 'options'
  );

  return (
    <form
      onSubmit={(event) => event.preventDefault()}
      aria-label="نموذج إنشاء تمرين"
      className="divide-y divide-line rounded-card border border-line bg-surface"
    >
      <div className="p-6">
        <h2 id="template-label" className="text-base font-bold text-ink">
          القالب
        </h2>

        <p className="mb-4 text-sm text-ink-soft">
          اختاري القالب المناسب للتمرين.
        </p>

        {templatesLoading ? (
          <p className="text-sm text-ink-soft">جاري تحميل القوالب...</p>
        ) : templates.length > 0 ? (
          <TemplatePicker
            templates={templates}
            value={draft.templateId}
            onChange={onSelectTemplate}
          />
        ) : (
          <p className="text-sm text-ink-soft">
            لا توجد قوالب متاحة حاليًا.
          </p>
        )}

        {templateLoading && (
          <p className="mt-3 text-sm text-ink-soft">
            جاري تحميل تفاصيل القالب...
          </p>
        )}

        <FieldError message={errors.selectedChildren} />
      </div>

      <div className="p-6">
        <label htmlFor="exercise-title" className="text-base font-bold text-ink">
          عنوان التمرين
        </label>

        <input
          id="exercise-title"
          type="text"
          maxLength={150}
          value={draft.title}
          onChange={(event) => onUpdate({ title: event.target.value })}
          placeholder="مثال: التمييز بين الحروف المتشابهة"
          aria-invalid={Boolean(errors.title)}
          className={`${inputClass} mt-2 ${
            errors.title ? 'border-error' : 'border-line'
          }`}
        />

        <FieldError message={errors.title} />
      </div>

      <div className="grid gap-5 p-6 md:grid-cols-2">
        <div>
          <label htmlFor="question" className="text-base font-bold text-ink">
            {questionField?.label ?? 'نص السؤال'}
          </label>

          <input
            id="question"
            type="text"
            maxLength={500}
            value={draft.question}
            onChange={(event) => onUpdate({ question: event.target.value })}
            aria-invalid={Boolean(errors.question)}
            className={`${inputClass} mt-2 ${
              errors.question ? 'border-error' : 'border-line'
            }`}
          />

          {questionField?.helpText && (
            <p className="mt-1.5 text-xs text-ink-soft">
              {questionField.helpText}
            </p>
          )}

          <FieldError message={errors.question} />
        </div>

        <div>
          <label htmlFor="audio-text" className="text-base font-bold text-ink">
            {audioTextField?.label ?? 'الكلمة المسموعة'}
          </label>

          <input
            id="audio-text"
            type="text"
            maxLength={200}
            value={draft.audioText}
            onChange={(event) => onUpdate({ audioText: event.target.value })}
            aria-invalid={Boolean(errors.audioText)}
            className={`${inputClass} mt-2 ${
              errors.audioText ? 'border-error' : 'border-line'
            }`}
          />

          {audioTextField?.helpText && (
            <p className="mt-1.5 text-xs text-ink-soft">
              {audioTextField.helpText}
            </p>
          )}

          <FieldError message={errors.audioText} />
        </div>
      </div>

      <div className="p-6">
        <OptionsEditor
          options={draft.options}
          correctId={draft.correctId}
          error={errors.options}
          label={optionsField?.label ?? 'خيارات الإجابة'}
          minOptions={optionsField?.min ?? 2}
          maxOptions={optionsField?.max ?? 4}
          onChangeText={onUpdateOption}
          onMarkCorrect={(id) => onUpdate({ correctId: id })}
          onAdd={onAddOption}
          onRemove={onRemoveOption}
        />
      </div>

      <div className="grid gap-5 p-6 md:grid-cols-2">
        <div>
          <h2 id="difficulty-label" className="mb-2 text-base font-bold text-ink">
            مستوى الصعوبة
          </h2>

          <DifficultySelector
            value={draft.difficulty}
            onChange={(level: DifficultyLevel) =>
              onUpdate({ difficulty: level })
            }
          />
        </div>

        <div>
          <label
            htmlFor="learning-difficulty"
            className="mb-2 block text-base font-bold text-ink"
          >
            صعوبة التعلّم
          </label>

          <select
            id="learning-difficulty"
            value={draft.learningDifficulty}
            onChange={(event) =>
              onUpdate({
                learningDifficulty: event.target.value as LearningDifficulty,
              })
            }
            className={`${inputClass} border-line focus:border-primary focus:outline-none`}
          >
            <option value={LearningDifficulty.Dyslexia}>
              عسر القراءة (Dyslexia)
            </option>
          </select>

          <FieldError message={errors.learningDifficulty} />
        </div>

        <div>
          <label
            htmlFor="audio-file"
            className="mb-2 block text-base font-bold text-ink"
          >
            الملف الصوتي{' '}
            <span className="text-sm font-normal text-ink-soft">(اختياري)</span>
          </label>

          <label
            htmlFor="audio-file"
            className="flex min-h-12 cursor-pointer items-center gap-3 rounded-xl border border-dashed border-line bg-white px-4 py-3 transition-colors hover:border-primary"
          >
            <FileAudioIcon
              className="h-5 w-5 shrink-0 text-primary"
              aria-hidden="true"
            />

            <span className="min-w-0 flex-1 text-sm text-ink-soft">
              {draft.audioFile
                ? draft.audioFile.name
                : 'اختاري ملفًا صوتيًا أو اتركيه للنطق الآلي'}
            </span>

            <span className="shrink-0 text-sm font-semibold text-primary">
              اختيار ملف
            </span>
          </label>

          <input
            id="audio-file"
            type="file"
            accept="audio/*"
            className="sr-only"
            onChange={(event) => {
              const file = event.target.files?.[0] ?? null;
              onUpdate({ audioFile: file });
            }}
          />

          {draft.audioFile && (
            <p className="mt-2 text-xs text-ink-soft">
              حجم الملف: {formatFileSize(draft.audioFile.size)}
            </p>
          )}

          <p className="mt-2 text-xs text-ink-soft">
            الحد الأقصى لحجم الملف 6 ميجابايت.
          </p>

          <FieldError message={errors.audioFile} />
        </div>
      </div>

      <div className="p-6">
        <h2 className="text-base font-bold text-ink">
          تعيين التمرين للأطفال{' '}
          <span className="text-sm font-normal text-ink-soft">(مطلوب عند النشر)</span>
        </h2>
        <p className="mb-3 text-sm text-ink-soft">
          اختاري الأطفال الذين سيصلهم هذا التمرين عند النشر.
        </p>

        {childrenLoading ? (
          <p className="text-sm text-ink-soft">جاري تحميل قائمة الأطفال...</p>
        ) : managedChildren.length === 0 ? (
          <p className="text-sm text-ink-soft">
            لا يوجد أطفال مسجلون تحت إشرافك حاليًا.
          </p>
        ) : (
          <div className="grid gap-2 sm:grid-cols-2">
            {managedChildren.map((child) => {
              const checked = selectedChildIds.includes(child.id);
              return (
                <label
                  key={child.id}
                  className={`flex cursor-pointer items-center gap-3 rounded-xl border px-4 py-3 text-sm font-semibold transition-colors ${
                    checked
                      ? 'border-primary bg-primary/5 text-primary'
                      : 'border-line bg-white text-ink hover:border-primary/50'
                  }`}
                >
                  <input
                    type="checkbox"
                    checked={checked}
                    onChange={() => onToggleChild(child.id)}
                    className="h-4 w-4 accent-primary"
                  />
                  <span>{child.name}</span>
                </label>
              );
            })}
          </div>
        )}

        <FieldError message={errors.selectedChildren} />
      </div>
    </form>
  );
}
