 
 
 
import React, {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
} from 'react';

import type { Role } from '../data/signup';
export type UserRole = Role | 'admin' | 'child';
import { normalizeEmail } from './validators';

import {
  ApiError,
  getAuthToken,
  setAuthToken,
} from '../api/client';

import { authApi } from '../api/auth';

const USERS_KEY = 'yassarnalak:users:v1';
const SESSION_KEY = 'yassarnalak:session:v1';

export interface ChildInfo {
  name: string;
  birth: string;
  certificateName: string;
}

export interface ChildAccountInfo {
  username: string;
  birthDate?: string;
  ageText?: string;
  learningDifficulty?: string;
  points: number;
  currentStreak: number;
  longestStreak: number;
  avatar?: string | null;
}

export interface ProInfo {
  specialty: string;
  licenseNo?: string;
  workplace?: string;
  clinicAddress?: string;
  experienceYears?: number;
  bio?: string;
  price?: number;
}

export interface User {
  id: string;
  role: UserRole;
  name: string;
  email: string;
  phone: string;
  governorate: string;
  area: string;
  status: 'active' | 'pending' | 'approved' | 'rejected';
  child?: ChildInfo;
  childAccount?: ChildAccountInfo;
  pro?: ProInfo;
  createdAt: string;
}

export interface RegisterInput {
  role: Role;
  name: string;
  email: string;
  phone: string;
  password: string;
  governorate: string;
  area: string;
  address?: string;
  relationType?: string;
  child?: ChildInfo;
  pro?: ProInfo;
}

type Result =
  | { ok: true; user: User }
  | { ok: false; error: string };

interface AuthValue {
  user: User | null;
  register: (input: RegisterInput) => Promise<Result>;
  login: (email: string, password: string) => Promise<Result>;
  logout: () => Promise<void>;
  refreshProfile: () => Promise<User | null>;
}

const AuthContext = createContext<AuthValue | null>(null);

export function useAuth() {
  const ctx = useContext(AuthContext);

  if (!ctx) {
    throw new Error('useAuth must be used inside <AuthProvider>');
  }

  return ctx;
}

export function homePathFor(user: User | null): string {
  if (!user) return '/login';

  if (user.role === 'admin') return '/admin';

  if (user.role === 'child') return '/child';

  if (user.role === 'parent') return '/profile';

  if (user.status !== 'approved') return '/pending';

  return user.role === 'doctor' ? '/doctor' : '/dashboard';
}

function mapRole(rawRole: string): UserRole {
  const lower = rawRole.toLowerCase();

  if (lower === 'admin') return 'admin';
  if (lower === 'child') return 'child';
  if (lower === 'doctor') return 'doctor';
  if (lower === 'specialist') return 'specialist';

  return 'parent';
}

function mapProfileToUser(
  profile: Awaited<ReturnType<typeof authApi.getMe>>,
  extras?: Partial<User>
): User {
  const role = mapRole(profile.role);

  let status: User['status'] = 'active';

  if (role === 'doctor' || role === 'specialist') {
    const ver = (
      profile.verificationStatus ?? 'pending'
    ).toLowerCase();

    status =
      ver === 'approved'
        ? 'approved'
        : ver === 'rejected'
          ? 'rejected'
          : 'pending';
  }

  const pro: ProInfo | undefined =
    role === 'doctor' || role === 'specialist'
      ? {
          specialty: profile.specialty ?? extras?.pro?.specialty ?? '',
          licenseNo: profile.licenseNo ?? extras?.pro?.licenseNo,
          workplace: profile.clinicName ?? extras?.pro?.workplace,
          clinicAddress: profile.clinicAddress ?? extras?.pro?.clinicAddress,
          experienceYears:
            profile.experienceYears ?? extras?.pro?.experienceYears,
          bio: profile.bio ?? extras?.pro?.bio,
          price: profile.price ?? extras?.pro?.price,
        }
      : extras?.pro;

  const childAccount: ChildAccountInfo | undefined =
    role === 'child'
      ? {
          username: profile.username ?? profile.email ?? '',
          birthDate: profile.birthDate ?? undefined,
          ageText: profile.ageText ?? undefined,
          learningDifficulty: profile.learningDifficulty ?? undefined,
          points: profile.points ?? 0,
          currentStreak: profile.currentStreak ?? 0,
          longestStreak: profile.longestStreak ?? 0,
          avatar: profile.avatar ?? null,
        }
      : undefined;

  return {
    id: profile.userId,
    role,
    name: profile.fullName,
    email: profile.email,
    phone: profile.phoneNumber ?? '',
    governorate: profile.governorate ?? '',
    area: profile.area ?? '',
    status,
    child: extras?.child,
    childAccount,
    pro,
    createdAt: profile.createdAt,
  };
}

function saveSessionUser(user: User | null): void {
  try {
    if (user) {
      localStorage.setItem(SESSION_KEY, JSON.stringify(user));
    } else {
      localStorage.removeItem(SESSION_KEY);
    }
  } catch {
    /* storage unavailable */
  }
}

function loadCachedUser(): User | null {
  try {
    const token = getAuthToken();

    if (!token) return null;

    const raw = localStorage.getItem(SESSION_KEY);

    if (!raw) return null;

    const parsed = JSON.parse(raw) as User;

    return parsed && parsed.id && parsed.role
      ? parsed
      : null;
  } catch {
    return null;
  }
}

/** Approved doctors / specialists cached locally */
export function listApprovedProfessionals(): User[] {
  try {
    const users = JSON.parse(
      localStorage.getItem(USERS_KEY) ?? '[]'
    ) as User[];

    return users.filter(
      (u) => u.role !== 'parent' && u.status === 'approved'
    );
  } catch {
    return [];
  }
}

export function AuthProvider({
  children,
}: {
  children: React.ReactNode;
}) {
  const [user, setUser] = useState<User | null>(loadCachedUser);

  // Clear authentication data
  const clearSession = useCallback(() => {
    setAuthToken(null);
    saveSessionUser(null);
    setUser(null);
  }, []);

  // Get current user profile using saved token
  const syncProfileFromToken = useCallback(
    async (extras?: Partial<User>): Promise<User> => {
      const profile = await authApi.getMe();

      const cachedUser = loadCachedUser();
      const matchingCached =
        cachedUser?.id === profile.userId ? cachedUser : null;

      const mapped = mapProfileToUser(profile, {
        child: extras?.child ?? matchingCached?.child,
        pro: extras?.pro ?? matchingCached?.pro,
      });

      saveSessionUser(mapped);
      setUser(mapped);

      return mapped;
    },
    []
  );

  // Check saved token when application starts
  useEffect(() => {
    const token = getAuthToken();

    if (!token) {
      setUser(null);
      return;
    }

    syncProfileFromToken().catch((err) => {
      if (
        err instanceof ApiError &&
        (err.status === 401 || err.status === 404)
      ) {
        clearSession();
      }
    });
  }, [syncProfileFromToken, clearSession]);

  // Login
  const login = useCallback(
    async (
      emailRaw: string,
      password: string
    ): Promise<Result> => {
      try {
        const email = normalizeEmail(emailRaw);

        await authApi.login(email, password);

        const loggedInUser = await syncProfileFromToken();

        return {
          ok: true,
          user: loggedInUser,
        };
      } catch (err) {
        clearSession();

        if (err instanceof ApiError) {
          if (err.status === 401) {
            const msg = err.message.toLowerCase();

            if (msg.includes('inactive') || msg.includes('disabled')) {
              return {
                ok: false,
                error: 'هذا الحساب معطّل أو غير نشط. تواصل مع إدارة المنصة.',
              };
            }

            return {
              ok: false,
              error: 'الإيميل أو كلمة المرور غير صحيحة.',
            };
          }

          return {
            ok: false,
            error: err.message,
          };
        }

        return {
          ok: false,
          error: 'تعذر الاتصال بالسيرفر. حاول مرة أخرى.',
        };
      }
    },
    [syncProfileFromToken, clearSession]
  );

  // Register
  const register = useCallback(
    async (input: RegisterInput): Promise<Result> => {
      try {
        const email = normalizeEmail(input.email);

        const fullName = input.name.trim().replace(/\s+/g, ' ');
        const phoneNumber = input.phone.trim();

        if (input.role === 'parent') {
          await authApi.registerParent({
            fullName,
            email,
            password: input.password,
            phoneNumber,
            governorate: input.governorate,
            area: input.area,
            address: input.address?.trim() || null,
            relationType: input.relationType?.trim() || null,
          });
        } else if (input.role === 'doctor') {
          await authApi.registerDoctor({
            fullName,
            email,
            password: input.password,
            phoneNumber,
            governorate: input.governorate,
            area: input.area,
            specialty: input.pro?.specialty.trim() || '',
            licenseNo: input.pro?.licenseNo?.trim() || null,
            clinicName: input.pro?.workplace?.trim() || null,
            clinicAddress: input.pro?.clinicAddress?.trim() || null,
            experienceYears: input.pro?.experienceYears ?? null,
            price: input.pro?.price ?? null,
            bio: input.pro?.bio?.trim() || null,
          });
        } else {
          await authApi.registerSpecialist({
            fullName,
            email,
            password: input.password,
            phoneNumber,
            governorate: input.governorate,
            area: input.area,
            specialization:
              input.pro?.specialty.trim() || 'أخصائي صعوبات تعلم',
          });
        }

        await authApi.login(email, input.password);

        const registeredUser = await syncProfileFromToken({
          child: input.child,
          pro: input.pro,
        });

        return {
          ok: true,
          user: registeredUser,
        };
      } catch (err) {
        clearSession();

        if (err instanceof ApiError) {
          return {
            ok: false,
            error: err.message,
          };
        }

        return {
          ok: false,
          error: 'تعذر إنشاء الحساب. حاول مرة أخرى.',
        };
      }
    },
    [syncProfileFromToken, clearSession]
  );

  // Logout
  const logout = useCallback(async () => {
    try {
      await authApi.logout();
    } catch {
      // Ignore network errors on logout
    } finally {
      clearSession();
    }
  }, [clearSession]);

  const refreshProfile = useCallback(async (): Promise<User | null> => {
    const token = getAuthToken();
    if (!token) return null;

    try {
      return await syncProfileFromToken();
    } catch (err) {
      if (err instanceof ApiError && (err.status === 401 || err.status === 404)) {
        clearSession();
        return null;
      }

      throw err;
    }
  }, [syncProfileFromToken, clearSession]);

  const value = useMemo(
    () => ({
      user,
      register,
      login,
      logout,
      refreshProfile,
    }),
    [user, register, login, logout, refreshProfile]
  );

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}
