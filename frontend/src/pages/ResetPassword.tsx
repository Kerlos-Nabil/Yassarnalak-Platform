
 
import { useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { authApi } from '../api/auth';

export function ResetPassword() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();

  const email = searchParams.get('email') || '';
  const token = searchParams.get('token') || '';

  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    setError('');
    setSuccess('');

    if (!email || !token) {
      setError('رابط إعادة تعيين كلمة المرور غير صالح أو ناقص البيانات.');
      return;
    }

    if (newPassword.length < 6) {
      setError('كلمة المرور يجب أن تكون 6 أحرف على الأقل.');
      return;
    }

    if (newPassword !== confirmPassword) {
      setError('كلمتا المرور غير متطابقتين.');
      return;
    }

    try {
      setLoading(true);

      await authApi.resetPassword({
        email,
        token,
        newPassword,
      });

      setSuccess('تم تغيير كلمة المرور بنجاح.');

      setTimeout(() => {
        navigate('/login');
      }, 2000);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'حدث خطأ أثناء إعادة تعيين كلمة المرور.'
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-cream px-4">
      <div className="w-full max-w-md rounded-2xl bg-white p-8 shadow-lg">
        <h1 className="mb-3 text-2xl font-bold text-ink text-center">
          إعادة تعيين كلمة المرور
        </h1>

        <p className="mb-6 text-center text-gray-600">
          أدخلي كلمة المرور الجديدة وأكديها لتتمكني من الدخول إلى حسابك مرة أخرى.
        </p>

        {!email || !token ? (
          <div className="text-center">
            <p className="mb-5 rounded-xl bg-red-50 p-3 text-sm text-red-600" role="alert">
              رابط إعادة تعيين كلمة المرور غير صالح أو ناقص البيانات.
            </p>

            <Link
              to="/forgot-password"
              className="text-primary hover:underline"
            >
              طلب رابط جديد
            </Link>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label
                htmlFor="newPassword"
                className="mb-2 block text-sm font-medium text-ink"
              >
                كلمة المرور الجديدة
              </label>

              <input
                id="newPassword"
                type="password"
                value={newPassword}
                onChange={(e) => {
                  setNewPassword(e.target.value);
                  setError('');
                }}
                placeholder="أدخلي كلمة المرور الجديدة"
                required
                minLength={6}
                autoComplete="new-password"
                className="w-full rounded-xl border border-gray-300 px-4 py-3 outline-none focus:border-primary"
              />
            </div>

            <div>
              <label
                htmlFor="confirmPassword"
                className="mb-2 block text-sm font-medium text-ink"
              >
                تأكيد كلمة المرور
              </label>

              <input
                id="confirmPassword"
                type="password"
                value={confirmPassword}
                onChange={(e) => {
                  setConfirmPassword(e.target.value);
                  setError('');
                }}
                placeholder="أعيدي كتابة كلمة المرور"
                required
                minLength={6}
                autoComplete="new-password"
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

            {success && (
              <p
                role="status"
                className="rounded-xl bg-green-50 p-3 text-sm text-green-700"
              >
                {success}
              </p>
            )}

            <button
              type="submit"
              disabled={loading}
              className="w-full rounded-xl bg-primary px-4 py-3 font-semibold text-white disabled:opacity-60"
            >
              {loading ? 'جاري تغيير كلمة المرور...' : 'تغيير كلمة المرور'}
            </button>
          </form>
        )}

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
