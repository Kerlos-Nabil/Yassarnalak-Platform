
import { useCallback, useEffect, useState } from 'react';
import { BellIcon, CheckCheckIcon } from 'lucide-react';
import { notificationsApi } from '../../api/notifications';
import type { NotificationDto } from '../../api/notifications';

export function NotificationBell() {
  const [isOpen, setIsOpen] = useState(false);
  const [unreadCount, setUnreadCount] = useState(0);
  const [notifications, setNotifications] = useState<NotificationDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const loadUnreadCount = useCallback(async () => {
    try {
      const result = await notificationsApi.getUnreadCount();
      setUnreadCount(result.count);
    } catch {
      // لا نوقف الهيدر لو تعذر تحميل العدد.
    }
  }, []);

  const loadNotifications = useCallback(async () => {
    setLoading(true);
    setError('');

    try {
      const [result, countResult] = await Promise.all([
        notificationsApi.getNotifications({
          page: 1,
          pageSize: 5,
        }),
        notificationsApi.getUnreadCount(),
      ]);

      setNotifications(result.items);
      setUnreadCount(countResult.count);
    } catch {
      setError('تعذر تحميل الإشعارات. حاولي مرة أخرى.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadUnreadCount();
  }, [loadUnreadCount]);

  const toggleNotifications = () => {
    const nextOpen = !isOpen;
    setIsOpen(nextOpen);

    if (nextOpen) {
      void loadNotifications();
    }
  };

  const handleMarkAsRead = async (id: string) => {
    try {
      await notificationsApi.markAsRead(id);

      setNotifications((current) =>
        current.map((notification) =>
          notification.id === id
            ? { ...notification, isRead: true }
            : notification
        )
      );

      await loadUnreadCount();
    } catch {
      setError('تعذر تحديد الإشعار كمقروء.');
    }
  };

  const handleMarkAllAsRead = async () => {
    try {
      await notificationsApi.markAllAsRead();

      setNotifications((current) =>
        current.map((notification) => ({
          ...notification,
          isRead: true,
        }))
      );

      setUnreadCount(0);
    } catch {
      setError('تعذر تحديد كل الإشعارات كمقروءة.');
    }
  };

  return (
    <div className="relative">
      <button
        type="button"
        onClick={toggleNotifications}
        aria-label={`الإشعارات، ${unreadCount} غير مقروء`}
        aria-expanded={isOpen}
        className="relative flex h-11 w-11 items-center justify-center rounded-full text-primary transition-colors hover:bg-primary-light"
      >
        <BellIcon className="h-6 w-6" aria-hidden="true" />

        {unreadCount > 0 && (
          <span className="absolute -right-1 -top-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-error px-1 text-[11px] font-bold text-white">
            {unreadCount > 99 ? '99+' : unreadCount}
          </span>
        )}
      </button>

      {isOpen && (
        <div
          dir="rtl"
          className="absolute left-0 top-full z-50 mt-3 w-[min(360px,calc(100vw-32px))] overflow-hidden rounded-2xl border border-line bg-surface shadow-xl"
        >
          <div className="flex items-center justify-between border-b border-line/60 p-4">
            <div>
              <h2 className="font-bold text-ink">الإشعارات</h2>
              <p className="mt-1 text-xs text-ink-soft">
                {unreadCount} إشعار غير مقروء
              </p>
            </div>

            {unreadCount > 0 && (
              <button
                type="button"
                onClick={handleMarkAllAsRead}
                className="inline-flex items-center gap-1 text-xs font-bold text-primary hover:underline"
              >
                <CheckCheckIcon className="h-4 w-4" />
                قراءة الكل
              </button>
            )}
          </div>

          {loading ? (
            <p className="p-6 text-center text-sm text-ink-soft">
              جاري تحميل الإشعارات...
            </p>
          ) : error ? (
            <div className="p-5 text-center">
              <p role="alert" className="text-sm text-error">
                {error}
              </p>
              <button
                type="button"
                onClick={() => void loadNotifications()}
                className="mt-3 text-sm font-bold text-primary hover:underline"
              >
                إعادة المحاولة
              </button>
            </div>
          ) : notifications.length === 0 ? (
            <p className="p-6 text-center text-sm text-ink-soft">
              مفيش إشعارات حاليًا.
            </p>
          ) : (
            <ul className="max-h-96 divide-y divide-line/60 overflow-y-auto">
              {notifications.map((notification) => (
                <li key={notification.id}>
                  <button
                    type="button"
                    onClick={() => {
                      if (!notification.isRead) {
                        void handleMarkAsRead(notification.id);
                      }
                    }}
                    className={`w-full p-4 text-right transition-colors hover:bg-primary-light/30 ${
                      notification.isRead ? 'bg-surface' : 'bg-primary-light/20'
                    }`}
                  >
                    <div className="flex items-start gap-2">
                      {!notification.isRead && (
                        <span className="mt-2 h-2 w-2 shrink-0 rounded-full bg-primary" />
                      )}

                      <div className="min-w-0 flex-1">
                        <p className="font-bold text-ink">
                          {notification.title}
                        </p>
                        <p className="mt-1 text-sm leading-6 text-ink-soft">
                          {notification.message}
                        </p>
                        <p className="mt-2 text-xs text-ink-soft">
                          {new Date(notification.createdAt).toLocaleString(
                            'ar-EG'
                          )}
                        </p>
                      </div>
                    </div>
                  </button>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </div>
  );
}
