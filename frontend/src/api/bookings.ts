import { apiRequest } from './client';
import type { PagedResult } from '../types/community';
import type {
  BookingItem,
  BookingStatus,
  ChildProfile,
  CreateBookingInput,
  CreateChildInput,
  DoctorDashboardSummary,
} from '../types/booking';

export const bookingsApi = {
  createBooking(input: CreateBookingInput): Promise<BookingItem> {
    return apiRequest<BookingItem>('/api/bookings', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  },

  getMyBookings(
    status?: BookingStatus | '',
    page = 1,
    pageSize = 12
  ): Promise<PagedResult<BookingItem>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    if (status) params.set('status', status);
    return apiRequest<PagedResult<BookingItem>>(`/api/bookings/mine?${params.toString()}`);
  },

  getDoctorBookings(
    status?: BookingStatus | '',
    date = '',
    page = 1,
    pageSize = 12
  ): Promise<PagedResult<BookingItem>> {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
    });
    if (status) params.set('status', status);
    if (date) params.set('date', date);
    return apiRequest<PagedResult<BookingItem>>(`/api/bookings/doctor?${params.toString()}`);
  },

  getDoctorSummary(): Promise<DoctorDashboardSummary> {
    return apiRequest<DoctorDashboardSummary>('/api/bookings/doctor/summary');
  },

  getBookingById(id: string): Promise<BookingItem> {
    return apiRequest<BookingItem>(`/api/bookings/${encodeURIComponent(id)}`);
  },

  cancelBooking(id: string): Promise<BookingItem> {
    return apiRequest<BookingItem>(`/api/bookings/${encodeURIComponent(id)}/cancel`, {
      method: 'PATCH',
    });
  },

  markExamined(id: string): Promise<BookingItem> {
    return apiRequest<BookingItem>(`/api/bookings/${encodeURIComponent(id)}/examine`, {
      method: 'PATCH',
    });
  },
};

export const childrenApi = {
  getMyChildren(): Promise<ChildProfile[]> {
    return apiRequest<ChildProfile[]>('/api/children');
  },

  createChild(input: CreateChildInput): Promise<ChildProfile> {
    return apiRequest<ChildProfile>('/api/children', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  },
};
