 
import { useMemo, useRef, useState } from 'react';

import {
  MAX_OPTIONS,
  MIN_OPTIONS,
  exerciseTemplates,
} from '../data/studio';

import {
  AudioSource,
  exercisesApi,
  SkillLevel,
  type CreateExerciseDto,
} from '../api/exercises';

import type {
  DraftErrors,
  ExerciseDraft,
  ExerciseTemplate,
  SaveState,
  TemplateId,
} from '../types/studio';

let idSeed = 0;

const makeId = () => `opt-${++idSeed}`;

const MAX_AUDIO_SIZE = 6 * 1024 * 1024;

function draftFromTemplate(
  template: ExerciseTemplate,
  base?: ExerciseDraft
): ExerciseDraft {
  const options = template.defaults.options.map((text) => ({
    id: makeId(),
    text,
  }));

  return {
    templateId: template.id,
    title: base?.title ?? template.name,
    question: template.defaults.question,
    audioText: template.defaults.audioText,
    options,
    correctId: options[0].id,
    difficulty: base?.difficulty ?? 'easy',
    audioFile: null,
    audioFileId: null,
  };
}

function validate(
  draft: ExerciseDraft,
  requireAudio: boolean
): DraftErrors {
  const errors: DraftErrors = {};

  if (!draft.title.trim()) {
    errors.title = 'اكتب عنوان التمرين.';
  } else if (draft.title.trim().length > 150) {
    errors.title = 'عنوان التمرين يجب ألا يتجاوز 150 حرفًا.';
  }

  if (!draft.question.trim()) {
    errors.question = 'اكتب نص السؤال.';
  } else if (draft.question.length > 500) {
    errors.question = 'السؤال يجب ألا يتجاوز 500 حرف.';
  }

  if (draft.options.length < MIN_OPTIONS) {
    errors.options = 'أضف خيارين على الأقل.';
  } else if (draft.options.length > MAX_OPTIONS) {
    errors.options = 'لا يمكن إضافة أكثر من 4 خيارات.';
  } else if (draft.options.some((option) => !option.text.trim())) {
    errors.options = 'املأ جميع الخيارات أو احذف الفارغ منها.';
  } else if (draft.options.some((option) => option.text.length > 200)) {
    errors.options = 'كل خيار يجب ألا يتجاوز 200 حرف.';
  }

  if (draft.audioText.length > 200) {
    errors.audioText = 'النص المسموع يجب ألا يتجاوز 200 حرف.';
  }

  if (requireAudio && !draft.audioFile) {
    errors.audioFile = 'ارفع ملفًا صوتيًا قبل نشر التمرين.';
  }

  if (draft.audioFile) {
    if (draft.audioFile.size > MAX_AUDIO_SIZE) {
      errors.audioFile = 'حجم الملف يجب ألا يتجاوز 6 ميجابايت.';
    } else if (
      draft.audioFile.type &&
      !draft.audioFile.type.startsWith('audio/')
    ) {
      errors.audioFile = 'من فضلك اختار ملفًا صوتيًا صحيحًا.';
    }
  }

  return errors;
}

function mapDifficulty(level: ExerciseDraft['difficulty']): SkillLevel {
  switch (level) {
    case 'medium':
      return SkillLevel.Medium;

    case 'hard':
      return SkillLevel.Hard;

    default:
      return SkillLevel.Easy;
  }
}

function buildPayload(draft: ExerciseDraft): CreateExerciseDto {
  return {
    templateId: draft.templateId,
    title: draft.title.trim(),
    level: mapDifficulty(draft.difficulty),
    questions: [
      {
        question: draft.question.trim(),
        options: draft.options.map((option) => ({
          id: option.id,
          text: option.text.trim(),
        })),
        correctOptionId: draft.correctId,
      },
    ],
    audioText: draft.audioText.trim() || null,
  };
}

function getErrorMessage(error: unknown): string {
  if (error instanceof Error) {
    return error.message;
  }

  return 'حدث خطأ غير متوقع. حاول مرة أخرى.';
}

export function useStudioForm() {
  const [draft, setDraft] = useState<ExerciseDraft>(() =>
    draftFromTemplate(exerciseTemplates[1])
  );

  const [saveState, setSaveState] = useState<SaveState>('idle');
  const [showErrors, setShowErrors] = useState(false);
  const [requireAudio, setRequireAudio] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [exerciseId, setExerciseId] = useState<string | null>(null);

  // Prevent uploading the same selected file more than once.
  const uploadedFileRef = useRef<File | null>(null);

  const errors = useMemo(
    () => validate(draft, requireAudio),
    [draft, requireAudio]
  );

  const visibleErrors: DraftErrors = showErrors ? errors : {};

  const template =
    exerciseTemplates.find((item) => item.id === draft.templateId) ??
    exerciseTemplates[0];

  const update = (patch: Partial<ExerciseDraft>) => {
    setDraft((current) => {
      const next = { ...current, ...patch };

      if ('audioFile' in patch) {
        next.audioFileId = null;
        uploadedFileRef.current = null;
      }

      return next;
    });

    setSaveState('idle');
    setErrorMessage(null);
  };

  const selectTemplate = (id: TemplateId) => {
    const nextTemplate = exerciseTemplates.find((item) => item.id === id);

    if (!nextTemplate || id === draft.templateId) return;

    setDraft((current) => draftFromTemplate(nextTemplate, current));

    setSaveState('idle');
    setErrorMessage(null);
  };

  const updateOption = (id: string, text: string) => {
    update({
      options: draft.options.map((option) =>
        option.id === id ? { ...option, text } : option
      ),
    });
  };

  const addOption = () => {
    if (draft.options.length >= MAX_OPTIONS) return;

    update({
      options: [...draft.options, { id: makeId(), text: '' }],
    });
  };

  const removeOption = (id: string) => {
    if (draft.options.length <= MIN_OPTIONS) return;

    const options = draft.options.filter((option) => option.id !== id);

    update({
      options,
      correctId:
        id === draft.correctId ? options[0].id : draft.correctId,
    });
  };

  const persistDraft = async (): Promise<string> => {
    const payload = buildPayload(draft);

    setSaveState('saving');

    const savedExercise = exerciseId
      ? await exercisesApi.updateExercise(exerciseId, payload)
      : await exercisesApi.createExercise(payload);

    setExerciseId(savedExercise.id);

    return savedExercise.id;
  };

  const uploadSelectedAudio = async (id: string): Promise<void> => {
    if (!draft.audioFile) return;

    if (uploadedFileRef.current === draft.audioFile) {
      return;
    }

    setSaveState('uploading');

    const result = await exercisesApi.uploadAudio(
      id,
      draft.audioFile
    );

    uploadedFileRef.current = draft.audioFile;

    setDraft((current) => ({
      ...current,
      audioFileId: result.audioFileId,
    }));
  };

  const saveDraft = async () => {
    setShowErrors(true);
    setRequireAudio(false);
    setErrorMessage(null);

    const validationErrors = validate(draft, false);

    if (Object.keys(validationErrors).length > 0) {
      return;
    }

    try {
      const id = await persistDraft();

      await uploadSelectedAudio(id);

      setSaveState('saved');
    } catch (error) {
      setSaveState('error');
      setErrorMessage(getErrorMessage(error));
    }
  };

  const publish = async () => {
    setShowErrors(true);
    setRequireAudio(true);
    setErrorMessage(null);

    const validationErrors = validate(draft, true);

    if (Object.keys(validationErrors).length > 0) {
      return;
    }

    try {
      const id = await persistDraft();

      await uploadSelectedAudio(id);

      await exercisesApi.publishExercise(id, {
        audioSource: AudioSource.Upload,
      });

      setSaveState('published');
    } catch (error) {
      setSaveState('error');
      setErrorMessage(getErrorMessage(error));
    }
  };

  return {
    draft,
    template,
    errors: visibleErrors,
    hasErrors: showErrors && Object.keys(errors).length > 0,
    saveState,
    errorMessage,
    update,
    selectTemplate,
    updateOption,
    addOption,
    removeOption,
    saveDraft,
    publish,
  };
}
