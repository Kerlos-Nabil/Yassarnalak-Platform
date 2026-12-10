import { apiRequest } from './client';

export type LearningDifficulty =
  | 'unknown'
  | 'dyslexia';

export interface ChildDto {
  id: string;
  name: string;
  birthDate: string;
  ageText: string;
  gender: string;
  learningDifficulty: LearningDifficulty;
  isActive: boolean;
  email?: string | null;
  username: string;
  avatar: string | null;
  points: number;
  currentStreak: number;
  longestStreak: number;
}

export interface CreateChildDto {
  name: string;
  birthDate: string;
  gender: string;
  learningDifficulty: LearningDifficulty;
  email?: string | null;
  username?: string | null;
  pin: string;
}

export interface UpdateChildDto {
  name: string;
  birthDate: string;
  learningDifficulty: LearningDifficulty;
  avatar?: string | null;
}

export interface ResetPinDto {
  pin: string;
}

export const childrenApi = {
  // #8 Add child
  addChild(dto: CreateChildDto) {
    return apiRequest<ChildDto>('/api/children', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

  // #9 Get all my children
  getMyChildren() {
    return apiRequest<ChildDto[]>('/api/children', {
      method: 'GET',
    });
  },

  getManagedChildren() {
    return apiRequest<ChildDto[]>('/api/children/managed', {
      method: 'GET',
    });
  },

  // #10 Get child details
  getChild(id: string) {
    return apiRequest<ChildDto>(
      `/api/children/${encodeURIComponent(id)}`,
      {
        method: 'GET',
      }
    );
  },

  // #11 Update child
  updateChild(id: string, dto: UpdateChildDto) {
    return apiRequest<ChildDto>(
      `/api/children/${encodeURIComponent(id)}`,
      {
        method: 'PUT',
        body: JSON.stringify(dto),
      }
    );
  },

  // #12 Deactivate child
  deactivateChild(id: string) {
    return apiRequest<void>(
      `/api/children/${encodeURIComponent(id)}`,
      {
        method: 'DELETE',
      }
    );
  },

  // #13 Reset child PIN
  resetPin(id: string, dto: ResetPinDto) {
    return apiRequest<void>(
      `/api/children/${encodeURIComponent(id)}/reset-pin`,
      {
        method: 'POST',
        body: JSON.stringify(dto),
      }
    );
  },
};
