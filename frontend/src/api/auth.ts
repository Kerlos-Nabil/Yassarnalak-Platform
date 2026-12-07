
// import { apiRequest, setAuthToken } from './client';

// export interface LoginInput {
//   emailOrUserName: string;
//   password: string;
// }

// export interface LoginResponse {
//   userId: string;
//   fullName: string;
//   email: string;
//   role: string;
//   token: string;
//   expiresAt: string;
// }

// export const authApi = {
//   async login(input: LoginInput) {
//     const response = await apiRequest<LoginResponse>(
//       '/api/auth/login',
//       {
//         method: 'POST',
//         body: JSON.stringify(input),
//         auth: false,
//       }
//     );

//     setAuthToken(response.token);

//     const { token, ...user } = response;

//     return user;
//   },
// };


 
  
 
 
 
import {
  apiRequest,
  setAuthToken,
} from './client';

export interface AuthResponseDto {
  userId: string;
  fullName: string;
  email: string;
  role: string;
  token: string;
  expiresAt: string;
}

export interface UserProfileDto {
  userId: string;
  fullName: string;
  email: string;
  phoneNumber?: string | null;
  governorate?: string | null;
  area?: string | null;
  status: string;
  verificationStatus?: string | null;
  role: string;
  createdAt: string;
}

interface RegisterBaseInput {
  fullName: string;
  email: string;
  password: string;
  phoneNumber: string;
  governorate: string;
  area: string;
}

interface RegisterParentInput extends RegisterBaseInput {
  address: string | null;
  relationType: string | null;
}

interface RegisterDoctorInput extends RegisterBaseInput {
  specialty: string;
  clinicName: string | null;
}

interface ForgotPasswordResponse {
  message: string;
  resetToken: string;
}

export const authApi = {
  async login(
    emailOrUserName: string,
    password: string
  ): Promise<AuthResponseDto> {
    const response = await apiRequest<AuthResponseDto>(
      '/api/auth/login',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify({
          emailOrUserName,
          password,
        }),
      }
    );

    setAuthToken(response.token);

    return response;
  },

  getMe(): Promise<UserProfileDto> {
    return apiRequest<UserProfileDto>('/api/auth/me');
  },

  registerParent(
    input: RegisterParentInput
  ): Promise<void> {
    return apiRequest<void>(
      '/api/auth/register/parent',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify(input),
      }
    );
  },

  registerDoctor(
    input: RegisterDoctorInput
  ): Promise<void> {
    return apiRequest<void>(
      '/api/auth/register/doctor',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify(input),
      }
    );
  },

  registerSpecialist(
    input: RegisterBaseInput & {
      specialization: string;
    }
  ): Promise<void> {
    return apiRequest<void>(
      '/api/auth/register/specialist',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify(input),
      }
    );
  },

  // Forgot Password
  forgotPassword(
    email: string
  ): Promise<ForgotPasswordResponse> {
    return apiRequest<ForgotPasswordResponse>(
      '/api/auth/forgot-password',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify({ email }),
      }
    );
  },

  // Reset Password
  resetPassword(input: {
    email: string;
    token: string;
    newPassword: string;
  }): Promise<void> {
    return apiRequest<void>(
      '/api/auth/reset-password',
      {
        method: 'POST',
        auth: false,
        body: JSON.stringify(input),
      }
    );
  },

  // Change Password
  changePassword(input: {
    currentPassword: string;
    newPassword: string;
  }): Promise<void> {
    return apiRequest<void>(
      '/api/auth/change-password',
      {
        method: 'POST',
        body: JSON.stringify(input),
      }
    );
  },

  async logout(): Promise<void> {
    try {
      await apiRequest<void>(
        '/api/auth/logout',
        {
          method: 'POST',
        }
      );
    } finally {
      setAuthToken(null);
    }
  },
};

