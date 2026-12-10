
import { apiRequest } from './client';

export interface TemplateFieldDto {
  key: string;
  label: string;
  required: boolean;
  helpText: string | null;
  min: number | null;
  max: number | null;
}

export interface ExerciseTemplateDto {
  id: string;
  name: string;
  skillArea: string;
  description: string;
  layoutKey: string;
  fields: TemplateFieldDto[];
}

export const exerciseTemplatesApi = {
  getAll(): Promise<ExerciseTemplateDto[]> {
    return apiRequest<ExerciseTemplateDto[]>('/api/exercise-templates');
  },

  getById(id: string): Promise<ExerciseTemplateDto> {
    return apiRequest<ExerciseTemplateDto>(
      `/api/exercise-templates/${encodeURIComponent(id)}`
    );
  },
};
