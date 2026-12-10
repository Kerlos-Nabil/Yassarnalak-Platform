 
 
// import { useEffect, useMemo, useRef, useState } from 'react';

// import {
//   AudioSource,
//   exercisesApi,
//   SkillLevel,
//   type CreateExerciseDto,
// } from '../api/exercises';

// import {
//   exerciseTemplatesApi,
//   type ExerciseTemplateDto,
// } from '../api/exerciseTemplates';

// import type {
//   DraftErrors,
//   ExerciseDraft,
//   SaveState,
// } from '../types/studio';

// let idSeed = 0;

// const makeId = () => `opt-${++idSeed}`;

// const MAX_AUDIO_SIZE = 6 * 1024 * 1024;

// function getField(template: ExerciseTemplateDto | null, key: string) {
//   return template?.fields.find((field) => field.key === key);
// }

// function draftFromTemplate(
//   template: ExerciseTemplateDto,
//   base?: ExerciseDraft
// ): ExerciseDraft {
//   const optionsField = getField(template, 'options');
//   const minOptions = optionsField?.min ?? 2;

//   const options = Array.from(
//     { length: minOptions },
//     () => ({ id: makeId(), text: '' })
//   );

//   return {
//     templateId: template.id,
//     title: base?.title ?? template.name,
//     question: '',
//     audioText: '',
//     options,
//     correctId: options[0]?.id ?? '',
//     difficulty: base?.difficulty ?? 'easy',
//     audioFile: null,
//     audioFileId: null,
//   };
// }

// function validate(
//   draft: ExerciseDraft,
//   template: ExerciseTemplateDto | null,
//   requireAudio: boolean
// ): DraftErrors {
//   const errors: DraftErrors = {};

//   if (!draft.title.trim()) {
//     errors.title = 'اكتب عنوان التمرين.';
//   } else if (draft.title.trim().length > 150) {
//     errors.title = 'عنوان التمرين يجب ألا يتجاوز 150 حرفًا.';
//   }

//   const questionField = getField(template, 'question');

//   if (questionField?.required && !draft.question.trim()) {
//     errors.question = 'اكتب نص السؤال.';
//   } else if (draft.question.length > 500) {
//     errors.question = 'السؤال يجب ألا يتجاوز 500 حرف.';
//   }

//   const audioTextField = getField(template, 'audioText');

//   if (audioTextField?.required && !draft.audioText.trim()) {
//     errors.audioText = 'اكتب النص المسموع.';
//   } else if (draft.audioText.length > 200) {
//     errors.audioText = 'النص المسموع يجب ألا يتجاوز 200 حرف.';
//   }

//   const optionsField = getField(template, 'options');

//   if (optionsField?.required) {
//     const minOptions = optionsField.min ?? 0;
//     const maxOptions = optionsField.max ?? Infinity;

//     if (draft.options.length < minOptions) {
//       errors.options = `أضف ${minOptions} خيارات على الأقل.`;
//     } else if (draft.options.length > maxOptions) {
//       errors.options = `لا يمكن إضافة أكثر من ${maxOptions} خيارات.`;
//     } else if (draft.options.some((option) => !option.text.trim())) {
//       errors.options = 'املأ جميع الخيارات أو احذف الفارغ منها.';
//     } else if (draft.options.some((option) => option.text.length > 200)) {
//       errors.options = 'كل خيار يجب ألا يتجاوز 200 حرف.';
//     }
//   }

//   if (requireAudio && !draft.audioFile) {
//     errors.audioFile = 'ارفع ملفًا صوتيًا قبل نشر التمرين.';
//   }

//   if (draft.audioFile) {
//     if (draft.audioFile.size > MAX_AUDIO_SIZE) {
//       errors.audioFile = 'حجم الملف يجب ألا يتجاوز 6 ميجابايت.';
//     } else if (
//       draft.audioFile.type &&
//       !draft.audioFile.type.startsWith('audio/')
//     ) {
//       errors.audioFile = 'من فضلك اختار ملفًا صوتيًا صحيحًا.';
//     }
//   }

//   return errors;
// }

// function mapDifficulty(level: ExerciseDraft['difficulty']): SkillLevel {
//   switch (level) {
//     case 'medium':
//       return SkillLevel.Medium;
//     case 'hard':
//       return SkillLevel.Hard;
//     default:
//       return SkillLevel.Easy;
//   }
// }

// function buildPayload(draft: ExerciseDraft): CreateExerciseDto {
//   return {
//     templateId: draft.templateId,
//     title: draft.title.trim(),
//     level: mapDifficulty(draft.difficulty),
//     questions: [
//       {
//         question: draft.question.trim(),
//         options: draft.options.map((option) => ({
//           id: option.id,
//           text: option.text.trim(),
//         })),
//         correctOptionId: draft.correctId,
//       },
//     ],
//     audioText: draft.audioText.trim() || null,
//   };
// }

// function getErrorMessage(error: unknown): string {
//   if (error instanceof Error) {
//     return error.message;
//   }

//   return 'حدث خطأ غير متوقع. حاول مرة أخرى.';
// }

// export function useStudioForm() {
//   const [templates, setTemplates] = useState<ExerciseTemplateDto[]>([]);
//   const [template, setTemplate] = useState<ExerciseTemplateDto | null>(null);

//   const [draft, setDraft] = useState<ExerciseDraft>({
//     templateId: '',
//     title: '',
//     question: '',
//     audioText: '',
//     options: [],
//     correctId: '',
//     difficulty: 'easy',
//     audioFile: null,
//     audioFileId: null,
//   });

//   const [templatesLoading, setTemplatesLoading] = useState(true);
//   const [templateLoading, setTemplateLoading] = useState(false);
//   const [saveState, setSaveState] = useState<SaveState>('idle');
//   const [showErrors, setShowErrors] = useState(false);
//   const [requireAudio, setRequireAudio] = useState(false);
//   const [errorMessage, setErrorMessage] = useState<string | null>(null);
//   const [exerciseId, setExerciseId] = useState<string | null>(null);

//   const uploadedFileRef = useRef<File | null>(null);

//   // Load templates from the backend.
//   useEffect(() => {
//     let cancelled = false;

//     const loadTemplates = async () => {
//       try {
//         setTemplatesLoading(true);
//         setErrorMessage(null);

//         const result = await exerciseTemplatesApi.getAll();

//         if (cancelled) return;

//         setTemplates(result);

//         if (result.length === 0) {
//           setErrorMessage('لا توجد قوالب تمارين متاحة حاليًا.');
//           return;
//         }

//         // Load the details of the first template.
//         setTemplateLoading(true);

//         const firstTemplate = await exerciseTemplatesApi.getById(
//           result[0].id
//         );

//         if (cancelled) return;

//         setTemplate(firstTemplate);
//         setDraft((current) => draftFromTemplate(firstTemplate, current));
//       } catch (error) {
//         if (!cancelled) {
//           setErrorMessage(getErrorMessage(error));
//         }
//       } finally {
//         if (!cancelled) {
//           setTemplatesLoading(false);
//           setTemplateLoading(false);
//         }
//       }
//     };

//     loadTemplates();

//     return () => {
//       cancelled = true;
//     };
//   }, []);

//   const errors = useMemo(
//     () => validate(draft, template, requireAudio),
//     [draft, template, requireAudio]
//   );

//   const visibleErrors: DraftErrors = showErrors ? errors : {};

//   const update = (patch: Partial<ExerciseDraft>) => {
//     setDraft((current) => {
//       const next = { ...current, ...patch };

//       if ('audioFile' in patch) {
//         next.audioFileId = null;
//         uploadedFileRef.current = null;
//       }

//       return next;
//     });

//     setSaveState('idle');
//     setErrorMessage(null);
//   };

//   const selectTemplate = async (id: string) => {
//     if (id === draft.templateId || templateLoading) return;

//     try {
//       setTemplateLoading(true);
//       setErrorMessage(null);

//       const selectedTemplate = await exerciseTemplatesApi.getById(id);

//       setTemplate(selectedTemplate);
//       setDraft((current) => draftFromTemplate(selectedTemplate, current));

//       setExerciseId(null);
//       uploadedFileRef.current = null;
//       setShowErrors(false);
//       setRequireAudio(false);
//       setSaveState('idle');
//     } catch (error) {
//       setErrorMessage(getErrorMessage(error));
//     } finally {
//       setTemplateLoading(false);
//     }
//   };

//   const updateOption = (id: string, text: string) => {
//     setDraft((current) => ({
//       ...current,
//       options: current.options.map((option) =>
//         option.id === id ? { ...option, text } : option
//       ),
//     }));

//     setSaveState('idle');
//     setErrorMessage(null);
//   };

//   const addOption = () => {
//     const optionsField = getField(template, 'options');
//     const maxOptions = optionsField?.max ?? Infinity;

//     if (draft.options.length >= maxOptions) return;

//     update({
//       options: [...draft.options, { id: makeId(), text: '' }],
//     });
//   };

//   const removeOption = (id: string) => {
//     const optionsField = getField(template, 'options');
//     const minOptions = optionsField?.min ?? 0;

//     if (draft.options.length <= minOptions) return;

//     const options = draft.options.filter((option) => option.id !== id);

//     update({
//       options,
//       correctId:
//         id === draft.correctId ? options[0]?.id ?? '' : draft.correctId,
//     });
//   };

//   const persistDraft = async (): Promise<string> => {
//     if (!template) {
//       throw new Error('اختار قالب تمرين أولًا.');
//     }

//     const payload = buildPayload(draft);

//     setSaveState('saving');

//     const savedExercise = exerciseId
//       ? await exercisesApi.updateExercise(exerciseId, payload)
//       : await exercisesApi.createExercise(payload);

//     setExerciseId(savedExercise.id);

//     return savedExercise.id;
//   };

//   const uploadSelectedAudio = async (id: string): Promise<void> => {
//     if (!draft.audioFile) return;

//     if (uploadedFileRef.current === draft.audioFile) return;

//     setSaveState('uploading');

//     const result = await exercisesApi.uploadAudio(id, draft.audioFile);

//     uploadedFileRef.current = draft.audioFile;

//     setDraft((current) => ({
//       ...current,
//       audioFileId: result.audioFileId,
//     }));
//   };

//   const saveDraft = async () => {
//     setShowErrors(true);
//     setRequireAudio(false);
//     setErrorMessage(null);

//     const validationErrors = validate(draft, template, false);

//     if (!template || Object.keys(validationErrors).length > 0) {
//       return;
//     }

//     try {
//       const id = await persistDraft();
//       await uploadSelectedAudio(id);
//       setSaveState('saved');
//     } catch (error) {
//       setSaveState('error');
//       setErrorMessage(getErrorMessage(error));
//     }
//   };

//   const publish = async () => {
//     setShowErrors(true);
//     setRequireAudio(true);
//     setErrorMessage(null);

//     const validationErrors = validate(draft, template, true);

//     if (!template || Object.keys(validationErrors).length > 0) {
//       return;
//     }

//     try {
//       const id = await persistDraft();

//       await uploadSelectedAudio(id);

//       await exercisesApi.publishExercise(id, {
//         audioSource: AudioSource.Upload,
//       });

//       setSaveState('published');
//     } catch (error) {
//       setSaveState('error');
//       setErrorMessage(getErrorMessage(error));
//     }
//   };

//   return {
//     draft,
//     templates,
//     template,
//     templatesLoading,
//     templateLoading,
//     errors: visibleErrors,
//     hasErrors: showErrors && Object.keys(errors).length > 0,
//     saveState,
//     errorMessage,
//     update,
//     selectTemplate,
//     updateOption,
//     addOption,
//     removeOption,
//     saveDraft,
//     publish,
//   };
// }

import { useEffect, useMemo, useRef, useState } from 'react';

import {
  AudioSource,
  exercisesApi,
  LearningDifficulty,
  SkillLevel,
  type CreateExerciseDto,
} from '../api/exercises';
import { childrenApi } from '../api/children';
import { assignmentsApi } from '../api/leaderboard';

import {
  exerciseTemplatesApi,
  type ExerciseTemplateDto,
} from '../api/exerciseTemplates';

import type {
  DraftErrors,
  ExerciseDraft,
  SaveState,
} from '../types/studio';

let idSeed = 0;

const makeId = () => `opt-${++idSeed}`;

const MAX_AUDIO_SIZE = 6 * 1024 * 1024;

function getField(template: ExerciseTemplateDto | null, key: string) {
  return template?.fields.find((field) => field.key === key);
}

function draftFromTemplate(
  template: ExerciseTemplateDto,
  base?: ExerciseDraft
): ExerciseDraft {
  const optionsField = getField(template, 'options');
  const minOptions = optionsField?.min ?? 2;

  const options = Array.from(
    { length: minOptions },
    () => ({ id: makeId(), text: '' })
  );

  return {
    templateId: template.id,
    title: base?.title?.trim() ? base.title : template.name,
    question: '',
    audioText: '',
    options,
    correctId: options[0]?.id ?? '',
    difficulty: base?.difficulty ?? 'easy',
    learningDifficulty: base?.learningDifficulty ?? LearningDifficulty.Dyslexia,
    audioFile: null,
    audioFileId: null,
  };
}

function validate(
  draft: ExerciseDraft,
  template: ExerciseTemplateDto | null,
  _requireAudio: boolean
): DraftErrors {
  const errors: DraftErrors = {};

  if (!draft.title.trim()) {
    errors.title = 'اكتب عنوان التمرين.';
  } else if (draft.title.trim().length > 150) {
    errors.title = 'عنوان التمرين يجب ألا يتجاوز 150 حرفًا.';
  }

  const questionField = getField(template, 'question');

  if (questionField?.required && !draft.question.trim()) {
    errors.question = 'اكتب نص السؤال.';
  } else if (draft.question.length > 500) {
    errors.question = 'السؤال يجب ألا يتجاوز 500 حرف.';
  }

  const audioTextField = getField(template, 'audioText');

  if (audioTextField?.required && !draft.audioText.trim()) {
    errors.audioText = 'اكتب النص المسموع.';
  } else if (draft.audioText.length > 200) {
    errors.audioText = 'النص المسموع يجب ألا يتجاوز 200 حرف.';
  }

  const optionsField = getField(template, 'options');

  if (optionsField?.required) {
    const minOptions = optionsField.min ?? 0;
    const maxOptions = optionsField.max ?? Infinity;

    if (draft.options.length < minOptions) {
      errors.options = `أضف ${minOptions} خيارات على الأقل.`;
    } else if (draft.options.length > maxOptions) {
      errors.options = `لا يمكن إضافة أكثر من ${maxOptions} خيارات.`;
    } else if (draft.options.some((option) => !option.text.trim())) {
      errors.options = 'املأ جميع الخيارات أو احذف الفارغ منها.';
    } else if (draft.options.some((option) => option.text.length > 200)) {
      errors.options = 'كل خيار يجب ألا يتجاوز 200 حرف.';
    }
  }

  if (!draft.learningDifficulty) {
    errors.learningDifficulty = 'اختاري صعوبة التعلّم.';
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
    learningDifficulty: draft.learningDifficulty,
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
  const [templates, setTemplates] = useState<ExerciseTemplateDto[]>([]);
  const [template, setTemplate] = useState<ExerciseTemplateDto | null>(null);

  const [draft, setDraft] = useState<ExerciseDraft>({
    templateId: '',
    title: '',
    question: '',
    audioText: '',
    options: [],
    correctId: '',
    difficulty: 'easy',
    learningDifficulty: LearningDifficulty.Dyslexia,
    audioFile: null,
    audioFileId: null,
  });

  const [templatesLoading, setTemplatesLoading] = useState(true);
  const [templateLoading, setTemplateLoading] = useState(false);

  const [managedChildren, setManagedChildren] = useState<
    Array<{ id: string; name: string }>
  >([]);
  const [childrenLoading, setChildrenLoading] = useState(true);
  const [selectedChildIds, setSelectedChildIds] = useState<string[]>([]);
  const [requireChildren, setRequireChildren] = useState(false);

  useEffect(() => {
    let active = true;
    childrenApi
      .getManagedChildren()
      .then((children) => {
        if (!active) return;
        setManagedChildren(
          children.map((c) => ({ id: c.id, name: c.name || c.username }))
        );
      })
      .catch(() => {
        if (active) setManagedChildren([]);
      })
      .finally(() => {
        if (active) setChildrenLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  const toggleChildId = (childId: string) => {
    setSelectedChildIds((prev) =>
      prev.includes(childId)
        ? prev.filter((id) => id !== childId)
        : [...prev, childId]
    );
  };
  const [saveState, setSaveState] = useState<SaveState>('idle');
  const [showErrors, setShowErrors] = useState(false);
  const [requireAudio, setRequireAudio] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [exerciseId, setExerciseId] = useState<string | null>(null);

  const uploadedFileRef = useRef<File | null>(null);

  // Load templates from the backend.
  useEffect(() => {
    let cancelled = false;

    const loadTemplates = async () => {
      try {
        setTemplatesLoading(true);
        setErrorMessage(null);

        const result = await exerciseTemplatesApi.getAll();

        if (cancelled) return;

        setTemplates(result);

        if (result.length === 0) {
          setErrorMessage('لا توجد قوالب تمارين متاحة حاليًا.');
          return;
        }

        // Load the details of the first template.
        setTemplateLoading(true);

        const firstTemplate = await exerciseTemplatesApi.getById(
          result[0].id
        );

        if (cancelled) return;

        setTemplate(firstTemplate);
        setDraft((current) => draftFromTemplate(firstTemplate, current));
      } catch (error) {
        if (!cancelled) {
          setErrorMessage(getErrorMessage(error));
        }
      } finally {
        if (!cancelled) {
          setTemplatesLoading(false);
          setTemplateLoading(false);
        }
      }
    };

    loadTemplates();

    return () => {
      cancelled = true;
    };
  }, []);

  const errors = useMemo(
    () => validate(draft, template, requireAudio),
    [draft, template, requireAudio]
  );

  const visibleErrors: DraftErrors = useMemo(() => {
    if (!showErrors) return {};
    if (requireChildren && selectedChildIds.length === 0) {
      return {
        ...errors,
        selectedChildren: 'اختاري طفلًا واحدًا على الأقل لتعيين التمرين عند النشر.',
      };
    }
    return errors;
  }, [showErrors, errors, requireChildren, selectedChildIds.length]);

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

  const selectTemplate = async (id: string) => {
    if (id === draft.templateId || templateLoading) return;

    try {
      setTemplateLoading(true);
      setErrorMessage(null);

      const selectedTemplate = await exerciseTemplatesApi.getById(id);

      setTemplate(selectedTemplate);
      setDraft((current) => draftFromTemplate(selectedTemplate, current));

      setExerciseId(null);
      uploadedFileRef.current = null;
      setShowErrors(false);
      setRequireAudio(false);
      setSaveState('idle');
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
    } finally {
      setTemplateLoading(false);
    }
  };

  const updateOption = (id: string, text: string) => {
    setDraft((current) => ({
      ...current,
      options: current.options.map((option) =>
        option.id === id ? { ...option, text } : option
      ),
    }));

    setSaveState('idle');
    setErrorMessage(null);
  };

  const addOption = () => {
    const optionsField = getField(template, 'options');
    const maxOptions = optionsField?.max ?? Infinity;

    if (draft.options.length >= maxOptions) return;

    update({
      options: [...draft.options, { id: makeId(), text: '' }],
    });
  };

  const removeOption = (id: string) => {
    const optionsField = getField(template, 'options');
    const minOptions = optionsField?.min ?? 0;

    if (draft.options.length <= minOptions) return;

    const options = draft.options.filter((option) => option.id !== id);

    update({
      options,
      correctId:
        id === draft.correctId ? options[0]?.id ?? '' : draft.correctId,
    });
  };

  const persistDraft = async (): Promise<string> => {
    if (!template) {
      throw new Error('اختار قالب تمرين أولًا.');
    }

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

    if (uploadedFileRef.current === draft.audioFile) return;

    setSaveState('uploading');

    const result = await exercisesApi.uploadAudio(id, draft.audioFile);

    uploadedFileRef.current = draft.audioFile;

    setDraft((current) => ({
      ...current,
      audioFileId: result.audioFileId,
    }));
  };

  const saveDraft = async () => {
    setShowErrors(true);
    setRequireAudio(false);
    setRequireChildren(false);
    setErrorMessage(null);

    const validationErrors = validate(draft, template, false);

    if (!template || Object.keys(validationErrors).length > 0) {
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
    setRequireChildren(true);
    setErrorMessage(null);

    const validationErrors = validate(draft, template, true);

    if (
      !template ||
      Object.keys(validationErrors).length > 0 ||
      selectedChildIds.length === 0
    ) {
      return;
    }

    try {
      const id = await persistDraft();

      await uploadSelectedAudio(id);

      await exercisesApi.publishExercise(id, {
        audioSource:
          draft.audioFile || draft.audioFileId
            ? AudioSource.Upload
            : AudioSource.None,
      });

      if (selectedChildIds.length > 0) {
        await assignmentsApi.assign(id, selectedChildIds);
      }

      setSaveState('published');
    } catch (error) {
      setSaveState('error');
      setErrorMessage(getErrorMessage(error));
    }
  };

  return {
    draft,
    templates,
    template,
    templatesLoading,
    templateLoading,
    managedChildren,
    childrenLoading,
    selectedChildIds,
    toggleChildId,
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
