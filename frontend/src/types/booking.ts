export type BookingStatus = 'confirmed' | 'examined' | 'cancelled';

export interface DoctorSummary {
  id: string;
  name: string;
  specialty: string;
  governorate?: string | null;
  area?: string | null;
  clinicName?: string | null;
  clinicAddress?: string | null;
  price: number;
  experienceYears?: number | null;
  avgRating?: number | null;
  workDays: number[];
  slots: string[];
  nextFreeSlot?: string | null;
}

export interface DoctorDetail extends DoctorSummary {
  bio?: string | null;
  workplace?: string | null;
  licenseNo?: string | null;
  phoneNumber?: string | null;
}

export interface DoctorAvailabilitySlot {
  time: string;
  taken: boolean;
}

export interface DoctorAvailabilityDay {
  date: string;
  slots: DoctorAvailabilitySlot[];
}

export interface UpdateDoctorScheduleInput {
  workDays: number[];
  slots: string[];
  price: number;
  experienceYears?: number | null;
  clinicName?: string | null;
  clinicAddress?: string | null;
  bio?: string | null;
}

export interface CreateBookingInput {
  childId: string;
  doctorId: string;
  date: string;
  slot: string;
  notes?: string | null;
}

export interface BookingItem {
  id: string;
  childId: string;
  childName: string;
  childBirthDate: string;
  parentId: string;
  parentName: string;
  parentPhone?: string | null;
  doctorId: string;
  doctorName: string;
  doctorSpecialty: string;
  clinicName?: string | null;
  clinicAddress?: string | null;
  price: number;
  date: string;
  slot: string;
  status: BookingStatus;
  notes?: string | null;
  createdAt: string;
  cancelledAt?: string | null;
}

export interface DoctorDashboardSummary {
  upcomingCount: number;
  examinedCount: number;
  cancelledCount: number;
  totalCount: number;
}

export interface ChildProfile {
  id: string;
  name: string;
  birthDate: string;
  ageText: string;
  gender: string;
  learningDifficulty: string;
  isActive: boolean;
  username: string;
  avatar?: string | null;
  points: number;
  currentStreak: number;
  longestStreak: number;
}

export interface CreateChildInput {
  name: string;
  birthDate: string;
  gender: 'male' | 'female';
  learningDifficulty?: string;
  username: string;
  pin: string;
}
