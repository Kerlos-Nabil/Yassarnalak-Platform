import { apiRequest } from './client';

export interface LeaderboardEntry {
  rank: number;
  childId: string;
  displayName: string;
  avatar: string | null;
  points: number;
  currentStreak: number;
  longestStreak: number;
  isMine: boolean;
}

export interface LeaderboardResponse {
  topThree: LeaderboardEntry[];
  entries: LeaderboardEntry[];
  myChildren: LeaderboardEntry[];
  totalRankedChildren: number;
}

export type AssignmentStatus = 'assigned' | 'completed';

export interface ChildAssignmentItem {
  assignmentId: string;
  exerciseId: string;
  title: string;
  skillArea?: string | null;
  level?: 'easy' | 'medium' | 'hard' | string | null;
  questionCount?: number;
  status: AssignmentStatus;
  assignedAt: string;
  completedAt: string | null;
  isCorrect: boolean | null;
}

export interface AssignmentQuestionOption {
  id: string;
  text: string;
}

export interface AssignmentQuestion {
  question: string;
  options: AssignmentQuestionOption[];
  correctOptionId?: string | null;
}

export interface ChildAssignmentDetail {
  assignmentId: string;
  exerciseId: string;
  childId: string;
  title: string;
  skillArea?: string | null;
  level?: 'easy' | 'medium' | 'hard' | string | null;
  status: AssignmentStatus;
  assignedAt: string;
  completedAt: string | null;
  audioText?: string | null;
  questions: AssignmentQuestion[];
}

export interface AssignmentCreatedItem {
  assignmentId: string;
  childId: string;
  status: AssignmentStatus;
  assignedAt: string;
}

export interface SubmitAssignmentResult {
  assignmentId: string;
  childId: string;
  status: string;
  completedAt: string | null;
  pointsAwarded: number;
  totalPoints: number;
  currentStreak: number;
  longestStreak: number;
}

export const leaderboardApi = {
  getLeaderboard(limit = 20): Promise<LeaderboardResponse> {
    return apiRequest<LeaderboardResponse>(`/api/leaderboard?limit=${limit}`);
  },
};

export const assignmentsApi = {
  getForChild(
    childId: string,
    status?: AssignmentStatus
  ): Promise<ChildAssignmentItem[]> {
    const params = new URLSearchParams();
    if (status) {
      params.set('status', status);
    }
    const qs = params.toString();
    return apiRequest<ChildAssignmentItem[]>(
      `/api/children/${encodeURIComponent(childId)}/assignments${qs ? `?${qs}` : ''}`
    );
  },

  getDetail(assignmentId: string): Promise<ChildAssignmentDetail> {
    return apiRequest<ChildAssignmentDetail>(
      `/api/assignments/${encodeURIComponent(assignmentId)}`
    );
  },

  assign(
    exerciseId: string,
    childIds: string[]
  ): Promise<AssignmentCreatedItem[]> {
    return apiRequest<AssignmentCreatedItem[]>(
      `/api/exercises/${encodeURIComponent(exerciseId)}/assign`,
      {
        method: 'POST',
        body: JSON.stringify({ childIds }),
      }
    );
  },

  submit(assignmentId: string): Promise<SubmitAssignmentResult> {
    return apiRequest<SubmitAssignmentResult>(
      `/api/assignments/${encodeURIComponent(assignmentId)}/submit`,
      { method: 'POST' }
    );
  },
};
