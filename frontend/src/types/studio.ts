 
import type { LucideIcon } from 'lucide-react';
import type { LearningDifficulty } from '../api/exercises';

// export type TemplateId =
//   | 'spelling'
//   | 'listen-choose'
//   | 'letter-sound'
//   | 'complete-word';
export type TemplateId = string;

export type DifficultyLevel = 'easy' | 'medium' | 'hard';

export type SaveState =
  | 'idle'
  | 'saving'
  | 'uploading'
  | 'publishing'
  | 'saved'
  | 'published'
  | 'error';

export interface ExerciseTemplate {
  id: TemplateId;
  name: string;
  description: string;
  icon: LucideIcon;
  defaults: {
    question: string;
    audioText: string;
    options: string[];
  };
}

export interface AnswerDraft {
  id: string;
  text: string;
}

export interface ExerciseDraft {
  templateId: TemplateId;
  title: string;
  question: string;
  audioText: string;
  options: AnswerDraft[];
  correctId: string;
  difficulty: DifficultyLevel;
  learningDifficulty: LearningDifficulty;
  audioFile: File | null;
  audioFileId: string | null;
}

export type DraftErrors = Partial<
  Record<
    'title' | 'question' | 'audioText' | 'options' | 'audioFile' | 'learningDifficulty' | 'selectedChildren',
    string
  >
>;
