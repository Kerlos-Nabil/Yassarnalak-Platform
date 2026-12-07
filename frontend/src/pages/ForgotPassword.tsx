
 
 
import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../api/auth';

export function ForgotPassword() {
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const navigate = useNavigate();

  const handleSubmit = async (
    e: React.FormEvent<HTMLFormElement>
  ) => {
    e.preventDefault();

    const normalizedEmail = email.trim();

    if (!normalizedEmail) {
      setError('من فضلك اكتبي البريد الإلكتروني.');
      return;
    }

    setLoading(true);
    setError('');

    try {
      const response = await authApi.forgotPassword(normalizedEmail);

      const params = new URLSearchParams({
        email: normalizedEmail,
        token: response.resetToken,
      });

      navigate(`/reset-password?${params.toString()}`);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'حدث خطأ أثناء إرسال الطلب، حاولي مرة أخرى.'
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-cream px-4">
      <div className="w-full max-w-md rounded-2xl bg-white p-8 shadow-lg">
        <h1 className="mb-3 text-2xl font-bold text-ink text-center">
          نسيت كلمة المرور؟
        </h1>

        <p className="mb-6 text-center text-gray-600">
          اكتبي البريد الإلكتروني المرتبط بحسابك لاستعادة كلمة المرور.
        </p>

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label
              htmlFor="forgot-email"
              className="mb-2 block text-sm font-medium text-ink"
            >
              البريد الإلكتروني
            </label>

            <input
              id="forgot-email"
              dir="ltr"
              type="email"
              autoComplete="email"
              value={email}
              onChange={(e) => {
                setEmail(e.target.value);
                setError('');
              }}
              required
              placeholder="example@email.com"
              className="w-full rounded-xl border border-gray-300 px-4 py-3 outline-none focus:border-primary"
            />
          </div>

          {error && (
            <p
              role="alert"
              className="rounded-xl bg-red-50 p-3 text-sm text-red-600"
            >
              {error}
            </p>
          )}

          <button
            type="submit"
            disabled={loading}
            className="w-full rounded-xl bg-primary px-4 py-3 font-semibold text-white disabled:opacity-60"
          >
            {loading ? 'جاري الإرسال...' : 'إرسال'}
          </button>
        </form>

        <div className="mt-6 text-center">
          <Link
            to="/login"
            className="text-primary hover:underline"
          >
            العودة لتسجيل الدخول
          </Link>
        </div>
      </div>
    </div>
  );
}
