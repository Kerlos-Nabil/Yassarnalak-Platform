 
 
const TOKEN_KEY = 'yassarnalak:token:v1';

const API_BASE =
  (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/+$/, '') ?? '';

export function getAuthToken(): string | null {
  try {
    return localStorage.getItem(TOKEN_KEY);
  } catch {
    return null;
  }
}

export function setAuthToken(token: string | null): void {
  try {
    if (token) {
      localStorage.setItem(TOKEN_KEY, token);
    } else {
      localStorage.removeItem(TOKEN_KEY);
    }
  } catch {
    /* storage unavailable */
  }
}

export class ApiError extends Error {
  status: number;
  errors?: Record<string, string[]>;

  constructor(
    status: number,
    message: string,
    errors?: Record<string, string[]>
  ) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.errors = errors;
  }
}

interface Envelope<T> {
  success: boolean;
  data: T;
  message?: string | null;
  errors?: Record<string, string[]>;
}

function isEnvelope<T>(payload: unknown): payload is Envelope<T> {
  return (
    typeof payload === 'object' &&
    payload !== null &&
    'success' in payload &&
    typeof (payload as Envelope<T>).success === 'boolean' &&
    ('data' in payload || 'message' in payload)
  );
}

export async function apiRequest<T>(
  path: string,
  options: RequestInit & { auth?: boolean } = {}
): Promise<T> {
  const { auth = true, headers: customHeaders, ...rest } = options;

  const headers = new Headers(customHeaders);

  // Don't set JSON Content-Type for FormData.
  // The browser will add multipart/form-data with the correct boundary.
  if (
    rest.body &&
    !(rest.body instanceof FormData) &&
    !headers.has('Content-Type')
  ) {
    headers.set('Content-Type', 'application/json');
  }

  headers.set('Accept', 'application/json');

  if (auth) {
    const token = getAuthToken();

    if (token) {
      headers.set('Authorization', `Bearer ${token}`);
    }
  }

  const response = await fetch(`${API_BASE}${path}`, {
    ...rest,
    headers,
  });

  const text = await response.text();

  let parsed: unknown = null;

  if (text) {
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = text;
    }
  }

  if (!response.ok) {
    if (isEnvelope(parsed)) {
      const firstFieldErr = parsed.errors
        ? Object.values(parsed.errors).flat()[0]
        : undefined;

      throw new ApiError(
        response.status,
        firstFieldErr || parsed.message || `Request failed (${response.status})`,
        parsed.errors
      );
    }

    const msg =
      typeof parsed === 'object' && parsed !== null && 'message' in parsed
        ? String((parsed as { message: unknown }).message)
        : `Request failed (${response.status})`;

    throw new ApiError(response.status, msg);
  }

  if (isEnvelope<T>(parsed)) {
    return parsed.data;
  }

  return parsed as T;
}
