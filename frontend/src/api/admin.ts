import { apiRequest } from './client';
import type { PagedResult } from '../types/community';

export type VerificationStatus = 'pending' | 'approved' | 'rejected';
export type UserStatus = 'active' | 'inactive' | 'suspended';
export type AnalyticsMetric = 'registrations' | 'attempts' | 'accuracy';

export interface ProfessionalDocument {
  label: string;
  fileId: string;
  name: string;
}

export interface ProfessionalSummary {
  id: string;
  fullName: string;
  email: string;
  roleOrType: 'doctor' | 'specialist' | string;
  specialty: string;
  licenseNo: string;
  workplace: string;
  phoneNumber?: string | null;
  governorate?: string | null;
  area?: string | null;
  clinicName?: string | null;
  clinicAddress?: string | null;
  experienceYears?: number | null;
  price?: number | null;
  bio?: string | null;
  rejectionReason?: string | null;
  documents: ProfessionalDocument[];
  status: VerificationStatus | string;
  createdAt?: string | null;
  submittedAt: string;
}

export interface AdminUser {
  id: string;
  fullName: string;
  email?: string | null;
  role: string;
  status: UserStatus | string;
  isActive: string;
  createdAt: string;
}

export interface AdminAnalyticsOverview {
  usersByRole: Record<string, number>;
  verifiedProfessionals: number;
  pendingProfessionals: number;
  totalChildren: number;
  exercisesByStatus: Record<string, number>;
  assignmentsTotal: number;
  assignmentsCompleted: number;
  completionRate: number;
}

export interface TimeseriesPoint {
  date: string;
  value: number;
}

export interface AdminAnalyticsTimeseries {
  metric: AnalyticsMetric | string;
  from: string;
  to: string;
  points: TimeseriesPoint[];
}

export interface AuditLogEntry {
  id: string;
  adminId: string;
  adminName: string;
  action: string;
  targetType: string;
  targetId: string;
  details?: string | null;
  createdAt: string;
}

export interface GetProfessionalsQuery {
  status?: VerificationStatus | '';
  page?: number;
  pageSize?: number;
}

export interface GetUsersQuery {
  role?: string;
  isActive?: boolean | '';
  status?: UserStatus | '';
  search?: string;
  page?: number;
  pageSize?: number;
}

export interface GetAuditLogsQuery {
  action?: string;
  adminId?: string;
  from?: string;
  to?: string;
  page?: number;
  pageSize?: number;
}

export interface GetTimeseriesQuery {
  metric: AnalyticsMetric;
  from?: string;
  to?: string;
}

export const adminApi = {
  getProfessionals(
    query: GetProfessionalsQuery = {}
  ): Promise<PagedResult<ProfessionalSummary>> {
    const params = new URLSearchParams();
    if (query.status !== undefined) {
      params.set('status', query.status);
    }
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 12));
    return apiRequest<PagedResult<ProfessionalSummary>>(
      `/api/admin/professionals?${params.toString()}`
    );
  },

  approveProfessional(id: string): Promise<void> {
    return apiRequest<void>(
      `/api/admin/professionals/${encodeURIComponent(id)}/approve`,
      { method: 'POST' }
    );
  },

  rejectProfessional(id: string, reason: string): Promise<void> {
    return apiRequest<void>(
      `/api/admin/professionals/${encodeURIComponent(id)}/reject`,
      {
        method: 'POST',
        body: JSON.stringify({ reason }),
      }
    );
  },

  getUsers(query: GetUsersQuery = {}): Promise<PagedResult<AdminUser>> {
    const params = new URLSearchParams();
    if (query.role) params.set('role', query.role);
    if (query.isActive !== undefined && query.isActive !== '') {
      params.set('isActive', String(query.isActive));
    }
    if (query.status) params.set('status', query.status);
    if (query.search?.trim()) params.set('search', query.search.trim());
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 12));
    return apiRequest<PagedResult<AdminUser>>(
      `/api/admin/users?${params.toString()}`
    );
  },

  disableUser(id: string, reason: string): Promise<void> {
    return apiRequest<void>(
      `/api/admin/users/${encodeURIComponent(id)}/disable`,
      {
        method: 'POST',
        body: JSON.stringify({ reason }),
      }
    );
  },

  enableUser(id: string): Promise<void> {
    return apiRequest<void>(
      `/api/admin/users/${encodeURIComponent(id)}/enable`,
      { method: 'POST' }
    );
  },

  updateUserRole(userId: string, role: string): Promise<void> {
    return apiRequest<void>(
      `/api/admin/users/${encodeURIComponent(userId)}/role/${encodeURIComponent(role)}`,
      { method: 'PUT' }
    );
  },

  getAnalyticsOverview(): Promise<AdminAnalyticsOverview> {
    return apiRequest<AdminAnalyticsOverview>('/api/admin/analytics/overview');
  },

  getAnalyticsTimeseries(
    query: GetTimeseriesQuery
  ): Promise<AdminAnalyticsTimeseries> {
    const params = new URLSearchParams({ metric: query.metric });
    if (query.from) params.set('from', query.from);
    if (query.to) params.set('to', query.to);
    return apiRequest<AdminAnalyticsTimeseries>(
      `/api/admin/analytics/timeseries?${params.toString()}`
    );
  },

  getAuditLogs(
    query: GetAuditLogsQuery = {}
  ): Promise<PagedResult<AuditLogEntry>> {
    const params = new URLSearchParams();
    if (query.action?.trim()) params.set('action', query.action.trim());
    if (query.adminId?.trim()) params.set('adminId', query.adminId.trim());
    if (query.from) params.set('from', query.from);
    if (query.to) params.set('to', query.to);
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 20));
    return apiRequest<PagedResult<AuditLogEntry>>(
      `/api/admin/audit-logs?${params.toString()}`
    );
  },
};
