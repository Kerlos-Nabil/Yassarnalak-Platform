
 
import { apiRequest } from './client';
import type { PagedResult } from '../types/community';

export interface NotificationDto {
  id: string;
  type: number;
  title: string;
  message: string;
  targetType?: string | null;
  targetId?: string | null;
  isRead: boolean;
  createdAt: string;
}

export interface NotificationListQuery {
  unreadOnly?: boolean;
  page?: number;
  pageSize?: number;
}

export interface UnreadCountDto {
  count: number;
}

export interface MarkAllReadResultDto {
  updated: number;
}

export const notificationsApi = {
  getNotifications(
    query: NotificationListQuery = {}
  ): Promise<PagedResult<NotificationDto>> {
    const params = new URLSearchParams();

    params.set('unreadOnly', String(query.unreadOnly ?? false));
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 12));

    return apiRequest<PagedResult<NotificationDto>>(
      `/api/notifications?${params.toString()}`
    );
  },

  getUnreadCount(): Promise<UnreadCountDto> {
    return apiRequest<UnreadCountDto>(
      '/api/notifications/unread-count'
    );
  },

  markAsRead(id: string): Promise<NotificationDto> {
    return apiRequest<NotificationDto>(
      `/api/notifications/${encodeURIComponent(id)}/read`,
      { method: 'POST' }
    );
  },

  markAllAsRead(): Promise<MarkAllReadResultDto> {
    return apiRequest<MarkAllReadResultDto>(
      '/api/notifications/read-all',
      { method: 'POST' }
    );
  },
};
