 
import React from 'react';
import {
  CircleCheckIcon,
  SpellCheckIcon,
  HeadphonesIcon,
  TypeIcon,
  PuzzleIcon,
  LayoutGridIcon,
} from 'lucide-react';

import type { ExerciseTemplateDto } from '../../api/exerciseTemplates';

interface TemplatePickerProps {
  templates: ExerciseTemplateDto[];
  value: string;
  onChange: (id: string) => void;
}

const templateIcons = {
  spelling: SpellCheckIcon,
  'listen-choose': HeadphonesIcon,
  'letter-sound': TypeIcon,
  'complete-word': PuzzleIcon,
};

export function TemplatePicker({
  templates,
  value,
  onChange,
}: TemplatePickerProps) {
  return (
    <div
      role="radiogroup"
      aria-label="اختيار قالب التمرين"
      className="grid grid-cols-2 gap-3"
    >
      {templates.map((template) => {
        const Icon =
          templateIcons[template.layoutKey as keyof typeof templateIcons] ??
          LayoutGridIcon;

        const isSelected = template.id === value;

        return (
          <button
            key={template.id}
            type="button"
            role="radio"
            aria-checked={isSelected}
            onClick={() => onChange(template.id)}
            className={`relative flex items-start gap-3 rounded-2xl border-2 p-4 text-right transition-colors duration-200 ${
              isSelected
                ? 'border-primary bg-primary-light'
                : 'border-line bg-white hover:border-primary/40'
            }`}
          >
            <span
              className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl ${
                isSelected
                  ? 'bg-primary text-white'
                  : 'bg-primary-light text-primary'
              }`}
            >
              <Icon className="h-5 w-5" aria-hidden="true" />
            </span>

            <span className="min-w-0 flex-1">
              <span className="block text-base font-bold text-ink">
                {template.name}
              </span>

              <span className="block text-sm text-ink-soft">
                {template.description}
              </span>
            </span>

            {isSelected && (
              <CircleCheckIcon
                className="h-5 w-5 shrink-0 text-primary"
                aria-hidden="true"
              />
            )}
          </button>
        );
      })}
    </div>
  );
}
