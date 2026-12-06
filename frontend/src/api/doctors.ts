import { apiRequest } from './client';
import type { PagedResult } from '../types/community';
import type {
  DoctorAvailabilityDay,
  DoctorDetail,
  DoctorSummary,
  UpdateDoctorScheduleInput,
} from '../types/booking';

export interface DoctorQueryParams {
  governorate?: string;
  area?: string;
  specialty?: string;
  search?: string;
  sort?: string;
  page?: number;
  pageSize?: number;
}

export const doctorsApi = {
  getDoctors(query: DoctorQueryParams = {}): Promise<PagedResult<DoctorSummary>> {
    const params = new URLSearchParams();
    if (query.governorate) params.set('governorate', query.governorate);
    if (query.area) params.set('area', query.area);
    if (query.specialty) params.set('specialty', query.specialty);
    if (query.search) params.set('search', query.search);
    if (query.sort) params.set('sort', query.sort);
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 12));

    return apiRequest<PagedResult<DoctorSummary>>(`/api/doctors?${params.toString()}`, {
      auth: false,
    });
  },

  getDoctorById(id: string): Promise<DoctorDetail> {
    return apiRequest<DoctorDetail>(`/api/doctors/${encodeURIComponent(id)}`, {
      auth: false,
    });
  },

  getAvailability(doctorId: string, days = 7): Promise<DoctorAvailabilityDay[]> {
    return apiRequest<DoctorAvailabilityDay[]>(
      `/api/doctors/${encodeURIComponent(doctorId)}/availability?days=${days}`,
      { auth: false }
    );
  },

  getMySchedule(): Promise<DoctorDetail> {
    return apiRequest<DoctorDetail>('/api/doctors/me/schedule');
  },

  updateMySchedule(input: UpdateDoctorScheduleInput): Promise<DoctorDetail> {
    return apiRequest<DoctorDetail>('/api/doctors/me/schedule', {
      method: 'PUT',
      body: JSON.stringify(input),
    });
  },
};
