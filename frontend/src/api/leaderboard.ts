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
  submit(assignmentId: string): Promise<SubmitAssignmentResult> {
    return apiRequest<SubmitAssignmentResult>(
      `/api/assignments/${encodeURIComponent(assignmentId)}/submit`,
      { method: 'POST' }
    );
  },
};
