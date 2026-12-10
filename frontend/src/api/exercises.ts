
import { apiRequest } from './client';
import type { PagedResult } from '../types/community';

// Enums

export enum ExerciseStatus {
  Draft = 'draft',
  Published = 'published',
  Archived = 'archived',
}

export enum LearningDifficulty {
  Unknown = 'unknown',
  Dyslexia = 'dyslexia',
  Dysgraphia = 'dysgraphia',
  Dyscalculia = 'dyscalculia',
  Attention = 'attention',
}

export enum SkillLevel {
  Easy = 'easy',
  Medium = 'medium',
  Hard = 'hard',
}

export enum AudioSource {
  Generate = 'generate',
  Upload = 'upload',
  None = 'none',
}

// Exercise questions and options

export interface ExerciseOptionDto {
  id: string;
  text: string;
}

export interface ExerciseQuestionDto {
  question: string;
  options: ExerciseOptionDto[];
  correctOptionId?: string | null;
}

// Create and update

export interface CreateExerciseDto {
  templateId: string;
  title: string;
  learningDifficulty?: LearningDifficulty | null;
  skillArea?: string | null;
  level?: SkillLevel | null;
  questions?: ExerciseQuestionDto[] | null;
  audioText?: string | null;
  privateNote?: string | null;
}

export type UpdateExerciseDto = CreateExerciseDto;

// Exercise response DTOs

export interface ExerciseDto {
  id: string;
  templateId: string;
  title: string;
  learningDifficulty?: LearningDifficulty | null;
  skillArea?: string | null;
  level?: SkillLevel | null;
  questions: ExerciseQuestionDto[];
  audioText?: string | null;
  audioFileId?: string | null;
  privateNote?: string | null;
  status: ExerciseStatus;
  createdAt: string;
  updatedAt: string;
}

export interface ExerciseListItemDto {
  id: string;
  title: string;
  templateId: string;
  skillArea?: string | null;
  level?: SkillLevel | null;
  status: ExerciseStatus;
  updatedAt: string;
}

export interface ExercisePreviewDto {
  id: string;
  templateId: string;
  layoutKey: string;
  title: string;
  skillArea?: string | null;
  level?: SkillLevel | null;
  status: ExerciseStatus;
  questions: ExerciseQuestionDto[];
  audioUrl?: string | null;
}

export interface AudioUploadResultDto {
  audioFileId: string;
}

// Queries and publish

export interface ExerciseListQuery {
  status?: ExerciseStatus;
  skillArea?: string;
  level?: SkillLevel;
  search?: string;
  page?: number;
  pageSize?: number;
}

export interface PublishExerciseDto {
  audioSource: AudioSource;
}

// API

export const exercisesApi = {
  // #38 Create draft
  createExercise(input: CreateExerciseDto): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>('/api/exercises', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  },

  // #39 Get exercises
  getExercises(
    query: ExerciseListQuery = {}
  ): Promise<PagedResult<ExerciseListItemDto>> {
    const params = new URLSearchParams();

    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 12));

    if (query.status !== undefined) {
      params.set('status', String(query.status));
    }

    if (query.skillArea) {
      params.set('skillArea', query.skillArea);
    }

    if (query.level !== undefined) {
      params.set('level', String(query.level));
    }

    if (query.search) {
      params.set('search', query.search);
    }

    return apiRequest<PagedResult<ExerciseListItemDto>>(
      `/api/exercises?${params.toString()}`
    );
  },

  // #40 Get exercise details
  getExerciseById(id: string): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>(
      `/api/exercises/${encodeURIComponent(id)}`
    );
  },

  // #41 Update exercise
  updateExercise(
    id: string,
    input: UpdateExerciseDto
  ): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>(
      `/api/exercises/${encodeURIComponent(id)}`,
      {
        method: 'PUT',
        body: JSON.stringify(input),
      }
    );
  },

  // #42 Preview exercise
  previewExercise(id: string): Promise<ExercisePreviewDto> {
    return apiRequest<ExercisePreviewDto>(
      `/api/exercises/${encodeURIComponent(id)}/preview`
    );
  },

  // #43 Publish exercise
  publishExercise(
    id: string,
    input: PublishExerciseDto
  ): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>(
      `/api/exercises/${encodeURIComponent(id)}/publish`,
      {
        method: 'POST',
        body: JSON.stringify(input),
      }
    );
  },

  // #44 Upload audio
  uploadAudio(
    id: string,
    file: File
  ): Promise<AudioUploadResultDto> {
    const formData = new FormData();
    formData.append('file', file);

    return apiRequest<AudioUploadResultDto>(
      `/api/exercises/${encodeURIComponent(id)}/audio`,
      {
        method: 'POST',
        body: formData,
      }
    );
  },

  // #45 Duplicate exercise
  duplicateExercise(id: string): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>(
      `/api/exercises/${encodeURIComponent(id)}/duplicate`,
      {
        method: 'POST',
      }
    );
  },

  // #46 Archive exercise
  archiveExercise(id: string): Promise<ExerciseDto> {
    return apiRequest<ExerciseDto>(
      `/api/exercises/${encodeURIComponent(id)}/archive`,
      {
        method: 'POST',
      }
    );
  },

  deleteExercise(id: string): Promise<{ deleted: boolean }> {
    return apiRequest<{ deleted: boolean }>(
      `/api/exercises/${encodeURIComponent(id)}`,
      {
        method: 'DELETE',
      }
    );
  },
};
