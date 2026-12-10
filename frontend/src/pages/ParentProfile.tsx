 
 
import { useCallback, useEffect, useState, type FormEvent, type ReactNode } from 'react';
import {
  AccessibilityIcon,
  BabyIcon,
  BookOpenIcon,
  CalendarCheckIcon,
  FileTextIcon,
  LockIcon,
  MapPinIcon,
  PlayCircleIcon,
  PlusIcon,
  SearchIcon,
  ShieldCheckIcon,
  UserRoundCheckIcon,
  UsersRoundIcon,
  KeyRoundIcon,
  ExternalLinkIcon,
  PencilIcon,
  Trash2Icon,
  XIcon,
  AlertTriangleIcon,
  CheckCircle2Icon,
  AlertCircleIcon,
  TrophyIcon,
} from 'lucide-react';

import { Link } from 'react-router-dom';
import { AccountHeader } from '../components/account/AccountHeader';
import { Button } from '../components/ui/Button';
import { useAuth } from '../auth/AuthContext';
import { useA11y } from '../a11y/AccessibilityProvider';
import { bookingsApi } from '../api/bookings';
import {
  childrenApi,
  type ChildDto,
  type CreateChildDto,
  type LearningDifficulty,
  type UpdateChildDto,
} from '../api/children';
import {
  assignmentsApi,
  leaderboardApi,
  type ChildAssignmentItem,
  type LeaderboardEntry,
} from '../api/leaderboard';
import { ApiError } from '../api/client';
import type { BookingItem } from '../types/booking';
import { conditionLabel, severityLabels } from '../data/conditions';
import { usePlatform } from '../store/platform';
import { longDate } from '../utils/dates';
import { toArabicDigits } from '../utils/numbers';

const card = 'rounded-card border border-line bg-surface p-6 shadow-soft';

const difficultyLabels: Record<LearningDifficulty, string> = {
  unknown: 'غير محدد',
  dyslexia: 'عسر القراءة',
};

const genderLabels: Record<string, string> = {
  male: 'ذكر',
  female: 'أنثى',
};

const emptyChildForm: {
  name: string;
  birthDate: string;
  gender: string;
  learningDifficulty: LearningDifficulty;
  email: string;
  username: string;
  pin: string;
} = {
  name: '',
  birthDate: '',
  gender: '',
  learningDifficulty: 'dyslexia',
  email: '',
  username: '',
  pin: '',
};

function ageText(birthDate: string): string {
  if (!birthDate) return 'غير محدد';

  const birth = new Date(birthDate);
  if (Number.isNaN(birth.getTime())) return 'غير محدد';

  const today = new Date();
  let age = today.getFullYear() - birth.getFullYear();

  const monthDifference = today.getMonth() - birth.getMonth();

  if (
    monthDifference < 0 ||
    (monthDifference === 0 && today.getDate() < birth.getDate())
  ) {
    age--;
  }

  if (age < 0) return 'غير محدد';

  return age === 0 ? 'أقل من سنة' : `${age} سنة`;
}

// تحويل رسائل الـ Backend إلى رسائل مفهومة بالعربي
function getFriendlyError(error: unknown, action: string): string {
  if (!(error instanceof Error)) {
    return `حصل خطأ غير متوقع أثناء ${action}. حاولي مرة أخرى.`;
  }

  const message = error.message.toLowerCase();

  if (message.includes('username is already taken')) {
    return 'اسم المستخدم ده مستخدم بالفعل. اختاري اسم مستخدم مختلف.';
  }

  if (message.includes('pin must be 4 to 6 digits')) {
    return 'الـ PIN لازم يكون من 4 إلى 6 أرقام.';
  }

  if (message.includes('gender must be')) {
    return 'اختاري النوع بشكل صحيح.';
  }

  if (message.includes('name is required')) {
    return 'من فضلك اكتبي اسم الطفل.';
  }

  if (message.includes('birth date cannot be in the future')) {
    return 'تاريخ الميلاد لا يمكن أن يكون في المستقبل.';
  }

  if (message.includes('avatar must be at most')) {
    return 'رابط الصورة أطول من المسموح به.';
  }

  if (message.includes('child not found')) {
    return 'لم يتم العثور على حساب الطفل. حدّثي الصفحة وحاولي مرة أخرى.';
  }

  if (message.includes('parent not found')) {
    return 'لم يتم العثور على حساب ولي الأمر. سجّلي الدخول مرة أخرى.';
  }

  if (message.includes('username')) {
    return 'حصلت مشكلة في اسم المستخدم. تأكدي أنه صحيح وغير مستخدم من قبل.';
  }

  if (message.includes('network') || message.includes('failed to fetch')) {
    return 'تعذّر الاتصال بالسيرفر. تأكدي من تشغيل الـ Backend واتصال الإنترنت.';
  }

  if (error instanceof ApiError) {
    if (error.status === 400) {
      const validationMessage = error.errors
        ? Object.values(error.errors).flat()[0]
        : undefined;

      return (
        validationMessage ||
        `البيانات المدخلة غير صحيحة. راجعي البيانات وحاولي ${action} مرة أخرى.`
      );
    }

    if (error.status === 401) {
      return 'انتهت صلاحية تسجيل الدخول. سجّلي الدخول مرة أخرى.';
    }

    if (error.status === 403) {
      return 'ليس لديك صلاحية لتنفيذ هذه العملية.';
    }

    if (error.status === 404) {
      return 'البيانات المطلوبة غير موجودة أو لم تعد متاحة.';
    }

    if (error.status === 409) {
      return 'لا يمكن تنفيذ العملية بسبب تعارض في البيانات.';
    }

    if (error.status >= 500) {
      return `حصلت مشكلة في السيرفر أثناء ${action}. حاولي مرة أخرى بعد قليل.`;
    }
  }

  return error.message || `حصل خطأ أثناء ${action}. حاولي مرة أخرى.`;
}

export function ParentProfile() {
  const { user } = useAuth();
  const { openPanel } = useA11y();
  const { cases } = usePlatform();

  const [children, setChildren] = useState<ChildDto[]>([]);
  const [childAssignments, setChildAssignments] = useState<Record<string, ChildAssignmentItem[]>>({});
  const [childRanks, setChildRanks] = useState<Record<string, LeaderboardEntry>>({});
  const [bookings, setBookings] = useState<BookingItem[]>([]);
  const [loadingChildren, setLoadingChildren] = useState(true);
  const [loadingBookings, setLoadingBookings] = useState(true);
  const [saving, setSaving] = useState(false);
  const [cancellingId, setCancellingId] = useState<string | null>(null);

  const [pageError, setPageError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  const [showAddForm, setShowAddForm] = useState(false);
  const [addForm, setAddForm] = useState(emptyChildForm);

  const [editingChild, setEditingChild] = useState<ChildDto | null>(null);
  const [editForm, setEditForm] = useState<{
    name: string;
    birthDate: string;
    learningDifficulty: LearningDifficulty;
    avatar: string;
  }>({
    name: '',
    birthDate: '',
    learningDifficulty: 'unknown',
    avatar: '',
  });

  const [pinChild, setPinChild] = useState<ChildDto | null>(null);
  const [newPin, setNewPin] = useState('');

  const [childToDeactivate, setChildToDeactivate] =
    useState<ChildDto | null>(null);

  const [bookingError, setBookingError] = useState('');

  const loadData = useCallback(async () => {
    if (!user) return;

    setLoadingChildren(true);
    setLoadingBookings(true);
    setPageError('');
    setBookingError('');

    const [childrenResult, bookingsResult, leaderboardResult] = await Promise.allSettled([
      childrenApi.getMyChildren(),
      bookingsApi.getMyBookings('', 1, 20),
      leaderboardApi.getLeaderboard(20),
    ]);

    if (leaderboardResult.status === 'fulfilled') {
      const rankEntries = leaderboardResult.value.myChildren.map(
        (entry) => [entry.childId, entry] as const,
      );
      setChildRanks(Object.fromEntries(rankEntries));
    }

    if (childrenResult.status === 'fulfilled') {
      const loadedChildren = childrenResult.value;
      setChildren(loadedChildren);

      const assignmentEntries = await Promise.all(
        loadedChildren
          .filter((child) => child.isActive)
          .map(async (child) => {
            try {
              const list = await assignmentsApi.getForChild(child.id);
              return [child.id, list] as const;
            } catch {
              return [child.id, [] as ChildAssignmentItem[]] as const;
            }
          }),
      );
      setChildAssignments(Object.fromEntries(assignmentEntries));
    } else {
      setPageError(
        getFriendlyError(childrenResult.reason, 'تحميل بيانات الأطفال'),
      );
    }

    if (bookingsResult.status === 'fulfilled') {
      setBookings(bookingsResult.value.items);
    } else {
      setBookingError(
        getFriendlyError(bookingsResult.reason, 'تحميل الحجوزات'),
      );
    }

    setLoadingChildren(false);
    setLoadingBookings(false);
  }, [user]);

  useEffect(() => {
    if (user?.role === 'parent') {
      loadData();
    }
  }, [user, loadData]);

  if (!user) return null;

  const firstName = user.name.split(' ')[0];

  const myCases = cases
    .filter((c) => c.parentId === user.id)
    .sort((a, b) => b.createdAt.localeCompare(a.createdAt));

  const latest = myCases[0];
  const confirmedCase = myCases.find((c) => c.confirmed);

  const upcoming = bookings.filter((b) => b.status === 'confirmed');
  const examined = bookings.filter((b) => b.status === 'examined');

  const headline = confirmedCase
    ? {
        text: 'مؤكد ومتابَع',
        cls: 'bg-success-tint text-success-ink',
        dot: 'bg-success',
      }
    : upcoming.length > 0
      ? {
          text: 'الحجز مؤكد',
          cls: 'bg-primary-light text-primary',
          dot: 'bg-primary',
        }
      : examined.length > 0
        ? {
            text: 'تم الكشف',
            cls: 'bg-success-tint text-success-ink',
            dot: 'bg-success',
          }
        : {
            text: 'بانتظار الكشف الطبي',
            cls: 'bg-warning-tint text-warning-ink',
            dot: 'bg-warning',
          };

  const tiles: {
    icon: ReactNode;
    label: string;
    to?: string;
    href?: string;
  }[] = [
    {
      icon: <SearchIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'ابحث عن دكتور قريب منك',
      to: '/doctors',
    },
    {
      icon: <UsersRoundIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'مجتمع الأهالي',
      to: '/community',
    },
    {
      icon: <BookOpenIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'اسأل أخصائي',
      to: '/community/ask',
    },
    {
      icon: <FileTextIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'أسئلتي',
      to: '/community/my-questions',
    },
    {
      icon: <PlayCircleIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'تمرين تجريبي',
      to: '/exercise',
    },
    {
      icon: <TrophyIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'لوحة المتصدرين',
      to: '/leaderboard',
    },
    {
      icon: <KeyRoundIcon className="h-6 w-6" aria-hidden="true" />,
      label: 'تغيير كلمة المرور',
      to: '/change-password',
    },
  ];

  const tileClass =
    'flex min-h-[56px] items-center gap-3 rounded-2xl px-3 font-semibold text-ink transition-colors duration-200 hover:bg-primary-light hover:text-primary';

  function clearMessages() {
    setPageError('');
    setSuccessMessage('');
  }

  async function handleCancelBooking(bookingId: string) {
    setCancellingId(bookingId);
    setBookingError('');

    try {
      const updated = await bookingsApi.cancelBooking(bookingId);

      setBookings((current) =>
        current.map((booking) =>
          booking.id === bookingId ? updated : booking,
        ),
      );
    } catch (error) {
      setBookingError(getFriendlyError(error, 'إلغاء الحجز'));
    } finally {
      setCancellingId(null);
    }
  }

  async function handleAddChild(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();
    clearMessages();

    if (!addForm.name.trim() || !addForm.birthDate) {
      setPageError('من فضلك أدخلي اسم الطفل وتاريخ الميلاد.');
      return;
    }

    if (!addForm.gender) {
      setPageError('من فضلك اختاري النوع.');
      return;
    }

    const cleanEmail = addForm.email.trim();
    const cleanUsername = addForm.username.trim();

    if (!cleanEmail || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(cleanEmail)) {
      setPageError('من فضلك أدخلي بريدًا إلكترونيًا صحيحًا لحساب الطفل.');
      return;
    }

    if (cleanUsername.includes(' ')) {
      setPageError('اسم المستخدم يجب ألا يحتوي على مسافات.');
      return;
    }

    if (addForm.pin.length < 4 || addForm.pin.length > 50 || /\s/.test(addForm.pin)) {
      setPageError('كلمة مرور الطفل أو رمز الدخول يجب أن يكون 4 أحرف أو أرقام على الأقل وبدون مسافات.');
      return;
    }

    const dto: CreateChildDto = {
      name: addForm.name.trim(),
      birthDate: addForm.birthDate,
      gender: addForm.gender,
      learningDifficulty: addForm.learningDifficulty,
      email: cleanEmail,
      username: cleanUsername || cleanEmail,
      pin: addForm.pin,
    };

    try {
      setSaving(true);

      const createdChild = await childrenApi.addChild(dto);

      setChildren((current) => [...current, createdChild]);
      setAddForm(emptyChildForm);
      setShowAddForm(false);
      setSuccessMessage(`تمت إضافة حساب ${createdChild.name} بنجاح.`);
    } catch (error) {
      setPageError(getFriendlyError(error, 'إضافة الطفل'));
    } finally {
      setSaving(false);
    }
  }

  function startEditing(child: ChildDto) {
    clearMessages();
    setEditingChild(child);

    setEditForm({
      name: child.name,
      birthDate: child.birthDate.slice(0, 10),
      learningDifficulty:
        child.learningDifficulty === 'dyslexia' ? 'dyslexia' : 'unknown',
      avatar: child.avatar ?? '',
    });

    setShowAddForm(false);
    setPinChild(null);
  }

  async function handleUpdateChild(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (!editingChild) return;

    clearMessages();

    const dto: UpdateChildDto = {
      name: editForm.name.trim(),
      birthDate: editForm.birthDate,
      learningDifficulty: editForm.learningDifficulty,
      avatar: editForm.avatar.trim() || null,
    };

    try {
      setSaving(true);

      const updatedChild = await childrenApi.updateChild(
        editingChild.id,
        dto,
      );

      setChildren((current) =>
        current.map((child) =>
          child.id === updatedChild.id ? updatedChild : child,
        ),
      );

      setEditingChild(null);
      setSuccessMessage(`تم تحديث بيانات ${updatedChild.name} بنجاح.`);
    } catch (error) {
      setPageError(getFriendlyError(error, 'تعديل بيانات الطفل'));
    } finally {
      setSaving(false);
    }
  }

  function requestDeactivateChild(child: ChildDto) {
    clearMessages();
    setChildToDeactivate(child);
  }

  async function handleDeactivateChild() {
    if (!childToDeactivate) return;

    const child = childToDeactivate;
    clearMessages();

    try {
      setSaving(true);

      await childrenApi.deactivateChild(child.id);

      setChildren((current) =>
        current.map((item) =>
          item.id === child.id ? { ...item, isActive: false } : item,
        ),
      );

      setChildToDeactivate(null);
      setSuccessMessage(
        `تم تعطيل حساب ${child.name} بنجاح. لن يتمكن الطفل من تسجيل الدخول حاليًا.`,
      );
    } catch (error) {
      setPageError(getFriendlyError(error, 'تعطيل حساب الطفل'));
    } finally {
      setSaving(false);
    }
  }

  async function handleResetPin(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (!pinChild) return;

    clearMessages();

    if (newPin.length < 4 || newPin.length > 50 || /\s/.test(newPin)) {
      setPageError('كلمة المرور أو رمز الدخول الجديد يجب أن يكون 4 أحرف أو أرقام على الأقل وبدون مسافات.');
      return;
    }

    try {
      setSaving(true);

      await childrenApi.resetPin(pinChild.id, { pin: newPin });

      setPinChild(null);
      setNewPin('');
      setSuccessMessage(
        `تم تحديث بيانات الدخول الخاصة بـ ${pinChild.name} بنجاح.`,
      );
    } catch (error) {
      setPageError(getFriendlyError(error, 'تحديث كلمة مرور الطفل'));
    } finally {
      setSaving(false);
    }
  }

  function renderDifficultySelect(
    value: LearningDifficulty,
    onChange: (value: LearningDifficulty) => void,
  ) {
    return (
      <select
        value={value}
        onChange={(e) => onChange(e.target.value as LearningDifficulty)}
        className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink outline-none focus:border-primary"
      >
        {(Object.entries(difficultyLabels) as [LearningDifficulty, string][]).map(([key, label]) => (
          <option key={key} value={key}>
            {label}
          </option>
        ))}
      </select>
    );
  }

  return (
    <div className="min-h-screen w-full bg-cream">
      <AccountHeader />

      <main className="mx-auto max-w-[1100px] space-y-6 px-6 py-10">
        <header className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h1 className="text-4xl font-bold text-ink">
              أهلًا، {firstName}
            </h1>

            <p className="mt-1 flex items-center gap-2 text-ink-soft">
              <MapPinIcon className="h-5 w-5 text-primary" aria-hidden="true" />
              {[user.area, user.governorate].filter(Boolean).join('، ') || 'غير محدد'}
            </p>
          </div>

          <span
            className={`inline-flex items-center gap-2 rounded-full px-4 py-1.5 text-base font-bold ${headline.cls}`}
          >
            <span
              className={`h-2 w-2 rounded-full ${headline.dot}`}
              aria-hidden="true"
            />
            {headline.text}
          </span>
        </header>

        {pageError && (
          <div
            role="alert"
            className="flex items-start gap-3 rounded-2xl border border-error/30 bg-error-tint p-4 text-error shadow-sm"
          >
            <AlertCircleIcon className="mt-0.5 h-5 w-5 shrink-0" />

            <div className="min-w-0 flex-1">
              <p className="font-bold">لم تكتمل العملية</p>
              <p className="mt-1 text-sm">{pageError}</p>
            </div>

            <button
              type="button"
              onClick={() => setPageError('')}
              className="rounded-full p-1 transition hover:bg-error/10"
              aria-label="إغلاق رسالة الخطأ"
            >
              <XIcon className="h-5 w-5" />
            </button>
          </div>
        )}

        {successMessage && (
          <div
            role="status"
            className="flex items-start gap-3 rounded-2xl border border-success/30 bg-success-tint p-4 text-success-ink shadow-sm"
          >
            <CheckCircle2Icon className="mt-0.5 h-5 w-5 shrink-0" />

            <div className="min-w-0 flex-1">
              <p className="font-bold">تمت العملية بنجاح</p>
              <p className="mt-1 text-sm">{successMessage}</p>
            </div>

            <button
              type="button"
              onClick={() => setSuccessMessage('')}
              className="rounded-full p-1 transition hover:bg-success/10"
              aria-label="إغلاق رسالة النجاح"
            >
              <XIcon className="h-5 w-5" />
            </button>
          </div>
        )}

        <div className="grid gap-6 lg:grid-cols-3">
          {/* الأطفال */}
          <section
            aria-labelledby="children-title"
            className={`${card} lg:col-span-2`}
          >
            <div className="flex flex-wrap items-center justify-between gap-3">
              <h2
                id="children-title"
                className="flex items-center gap-2 text-2xl font-bold text-ink"
              >
                <BabyIcon className="h-6 w-6 text-primary" aria-hidden="true" />
                أطفالي
              </h2>

              <Button
                type="button"
                variant="accent"
                onClick={() => {
                  clearMessages();
                  setShowAddForm((current) => !current);
                  setEditingChild(null);
                  setPinChild(null);
                }}
              >
                <PlusIcon aria-hidden="true" />
                {showAddForm ? 'إغلاق' : 'إضافة طفل'}
              </Button>
            </div>

            {loadingChildren ? (
              <p className="mt-5 text-ink-soft">جاري تحميل بيانات الأطفال...</p>
            ) : children.length === 0 ? (
              <p className="mt-5 text-ink-soft">لسه ما أضفتش طفل.</p>
            ) : (
              <div className="mt-5 space-y-4">
                {children.map((child) => (
                  <div
                    key={child.id}
                    className="rounded-2xl border border-line bg-cream/60 p-5"
                  >
                    <div className="flex flex-wrap items-start gap-4">
                      <span
                        aria-hidden="true"
                        className="flex h-16 w-16 shrink-0 items-center justify-center overflow-hidden rounded-2xl bg-kid-sun text-2xl font-bold text-ink"
                      >
                        {child.avatar ? (
                          <img
                            src={child.avatar}
                            alt=""
                            className="h-full w-full object-cover"
                          />
                        ) : (
                          child.name.charAt(0)
                        )}
                      </span>

                      <div className="min-w-0 flex-1">
                        <p className="text-xl font-bold text-ink">
                          {child.name}
                        </p>

                        <p className="text-sm text-ink-soft">
                          العمر: {ageText(child.birthDate)}
                        </p>

                        {child.email && (
                          <p className="mt-1 text-sm text-ink-soft">
                            البريد الإلكتروني:{' '}
                            <span dir="ltr" className="font-semibold text-ink">
                              {child.email}
                            </span>
                          </p>
                        )}

                        <p className="mt-1 text-sm text-ink-soft">
                          اسم المستخدم: <span dir="ltr">{child.username}</span>
                        </p>

                        <p className="mt-1 text-sm text-ink-soft">
                          النوع: {genderLabels[child.gender.toLowerCase()] ?? child.gender}
                        </p>

                        <p className="mt-1 text-sm text-ink-soft">
                          صعوبة التعلم:{' '}
                          {difficultyLabels[child.learningDifficulty] ?? 'غير محدد'}
                        </p>

                        <div className="mt-2 flex flex-wrap items-center gap-2">
                          <span
                            className={`inline-flex rounded-full px-3 py-1 text-sm font-bold ${
                              child.isActive
                                ? 'bg-success-tint text-success-ink'
                                : 'bg-warning-tint text-warning-ink'
                            }`}
                          >
                            {child.isActive ? 'الحساب نشط' : 'الحساب معطّل'}
                          </span>
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-kid-sun/80 px-3.5 py-1 text-sm font-extrabold text-ink">
                            {toArabicDigits(child.points ?? 0)} نقطة
                          </span>
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-[#FFF0E6] px-3.5 py-1 text-sm font-bold text-[#C2410C]">
                            سلسلة {toArabicDigits(child.currentStreak ?? 0)} يوم
                          </span>
                          {childRanks[child.id] && (
                            <Link
                              to="/leaderboard"
                              className="inline-flex items-center gap-1.5 rounded-full bg-primary px-3.5 py-1 text-sm font-bold text-white hover:opacity-90"
                            >
                              <TrophyIcon className="h-3.5 w-3.5" aria-hidden="true" />
                              المركز #{toArabicDigits(childRanks[child.id].rank)}
                            </Link>
                          )}
                          <span className="rounded-full bg-primary-light px-3.5 py-1 text-sm font-bold text-primary">
                            {child.learningDifficulty !== 'unknown'
                              ? (difficultyLabels[child.learningDifficulty] ?? 'غير محدد')
                              : 'بانتظار التقييم'}
                          </span>
                        </div>
                      </div>
                    </div>

                    {(childAssignments[child.id]?.length ?? 0) > 0 && (
                      <div className="mt-4 rounded-xl border border-line/70 bg-surface p-3">
                        <p className="text-sm font-bold text-ink">التمارين المكلّفة</p>
                        <ul className="mt-2 space-y-2">
                          {childAssignments[child.id].map((assignment) => (
                            <li
                              key={assignment.assignmentId}
                              className="flex flex-wrap items-center justify-between gap-2 text-sm"
                            >
                              <span className="font-semibold text-ink">{assignment.title}</span>
                              {assignment.status === 'completed' ? (
                                <span className="rounded-full bg-success-tint px-3 py-0.5 text-xs font-bold text-success-ink">
                                  مكتمل
                                </span>
                              ) : (
                                <Link
                                  to={`/exercise?assignmentId=${encodeURIComponent(assignment.assignmentId)}`}
                                  className="inline-flex items-center gap-1 rounded-full bg-accent px-3 py-1 text-xs font-bold text-ink hover:bg-accent-hover"
                                >
                                  <PlayCircleIcon className="h-3.5 w-3.5" aria-hidden="true" />
                                  ابدأ التمرين
                                </Link>
                              )}
                            </li>
                          ))}
                        </ul>
                      </div>
                    )}

                    <div className="mt-4 flex flex-wrap gap-2 border-t border-line pt-4">
                      <Button
                        type="button"
                        variant="secondary"
                        onClick={() => startEditing(child)}
                        disabled={saving || !child.isActive}
                      >
                        <PencilIcon aria-hidden="true" />
                        تعديل البيانات
                      </Button>

                      <Button
                        type="button"
                        variant="secondary"
                        onClick={() => {
                          clearMessages();
                          setPinChild(child);
                          setNewPin('');
                          setEditingChild(null);
                          setShowAddForm(false);
                        }}
                        disabled={saving || !child.isActive}
                      >
                        <KeyRoundIcon aria-hidden="true" />
                        تغيير كلمة المرور
                      </Button>

                      {child.isActive && (
                        <Button
                          type="button"
                          variant="secondary"
                          onClick={() => requestDeactivateChild(child)}
                          disabled={saving}
                        >
                          <Trash2Icon aria-hidden="true" />
                          تعطيل الحساب
                        </Button>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            )}

            {/* إضافة طفل */}
            {showAddForm && (
              <form
                onSubmit={handleAddChild}
                className="mt-5 space-y-4 rounded-2xl border border-line bg-cream/60 p-5"
              >
                <div className="flex items-center justify-between gap-3">
                  <h3 className="text-xl font-bold text-ink">
                    إضافة طفل جديد
                  </h3>

                  <button
                    type="button"
                    onClick={() => setShowAddForm(false)}
                    className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                    aria-label="إغلاق"
                  >
                    <XIcon aria-hidden="true" />
                  </button>
                </div>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">اسم الطفل</span>
                  <input
                    required
                    value={addForm.name}
                    onChange={(e) =>
                      setAddForm({ ...addForm, name: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                    placeholder="اسم الطفل"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">تاريخ الميلاد</span>
                  <input
                    required
                    type="date"
                    max={new Date().toISOString().slice(0, 10)}
                    value={addForm.birthDate}
                    onChange={(e) =>
                      setAddForm({ ...addForm, birthDate: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">النوع</span>
                  <select
                    required
                    value={addForm.gender}
                    onChange={(e) =>
                      setAddForm({ ...addForm, gender: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                  >
                    <option value="">اختاري النوع</option>
                    <option value="male">ذكر</option>
                    <option value="female">أنثى</option>
                  </select>
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">صعوبة التعلم</span>
                  {renderDifficultySelect(
                    addForm.learningDifficulty,
                    (value) =>
                      setAddForm({ ...addForm, learningDifficulty: value }),
                  )}
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">
                    البريد الإلكتروني للطفل (لتسجيل الدخول)
                  </span>
                  <input
                    required
                    type="email"
                    dir="ltr"
                    value={addForm.email}
                    onChange={(e) =>
                      setAddForm({ ...addForm, email: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-end text-ink"
                    placeholder="child@example.com"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">
                    اسم المستخدم (اختياري)
                  </span>
                  <input
                    dir="ltr"
                    value={addForm.username}
                    onChange={(e) =>
                      setAddForm({ ...addForm, username: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-end text-ink"
                    placeholder="مثلاً: yassin_2018 (أو يترك فارغًا)"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">
                    كلمة المرور أو رمز الدخول (PIN)
                  </span>
                  <input
                    required
                    type="password"
                    dir="ltr"
                    value={addForm.pin}
                    onChange={(e) =>
                      setAddForm({ ...addForm, pin: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-end text-ink"
                    placeholder="4 أحرف أو أرقام على الأقل"
                  />
                </label>

                <Button type="submit" variant="accent" disabled={saving}>
                  {saving ? 'جاري الإضافة...' : 'إضافة الطفل'}
                </Button>
              </form>
            )}

            {/* تعديل بيانات الطفل */}
            {editingChild && (
              <form
                onSubmit={handleUpdateChild}
                className="mt-5 space-y-4 rounded-2xl border border-line bg-cream/60 p-5"
              >
                <div className="flex items-center justify-between gap-3">
                  <h3 className="text-xl font-bold text-ink">
                    تعديل بيانات {editingChild.name}
                  </h3>

                  <button
                    type="button"
                    onClick={() => setEditingChild(null)}
                    className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                    aria-label="إغلاق"
                  >
                    <XIcon aria-hidden="true" />
                  </button>
                </div>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">اسم الطفل</span>
                  <input
                    required
                    value={editForm.name}
                    onChange={(e) =>
                      setEditForm({ ...editForm, name: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">تاريخ الميلاد</span>
                  <input
                    required
                    type="date"
                    value={editForm.birthDate}
                    onChange={(e) =>
                      setEditForm({ ...editForm, birthDate: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                  />
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">صعوبة التعلم</span>
                  {renderDifficultySelect(
                    editForm.learningDifficulty,
                    (value) =>
                      setEditForm({ ...editForm, learningDifficulty: value }),
                  )}
                </label>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">
                    رابط الصورة (اختياري)
                  </span>
                  <input
                    value={editForm.avatar}
                    onChange={(e) =>
                      setEditForm({ ...editForm, avatar: e.target.value })
                    }
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-ink"
                    placeholder="رابط الصورة"
                  />
                </label>

                <Button type="submit" variant="accent" disabled={saving}>
                  {saving ? 'جاري الحفظ...' : 'حفظ التعديلات'}
                </Button>
              </form>
            )}

            {/* تغيير PIN */}
            {pinChild && (
              <form
                onSubmit={handleResetPin}
                className="mt-5 space-y-4 rounded-2xl border border-line bg-cream/60 p-5"
              >
                <div className="flex items-center justify-between gap-3">
                  <h3 className="text-xl font-bold text-ink">
                    تغيير كلمة المرور / رمز الدخول لـ {pinChild.name}
                  </h3>

                  <button
                    type="button"
                    onClick={() => setPinChild(null)}
                    className="rounded-full p-2 text-ink-soft hover:bg-primary-light"
                    aria-label="إغلاق"
                  >
                    <XIcon aria-hidden="true" />
                  </button>
                </div>

                <label className="block space-y-1">
                  <span className="font-semibold text-ink">
                    كلمة المرور / رمز الدخول الجديد
                  </span>
                  <input
                    required
                    type="password"
                    dir="ltr"
                    value={newPin}
                    onChange={(e) => setNewPin(e.target.value)}
                    className="min-h-[48px] w-full rounded-xl border border-line bg-surface px-3 text-end text-ink"
                    placeholder="4 أحرف أو أرقام على الأقل"
                  />
                </label>

                <Button type="submit" variant="accent" disabled={saving}>
                  {saving ? 'جاري التغيير...' : 'تأكيد التغيير'}
                </Button>
              </form>
            )}

            {!confirmedCase && (
              <p className="mt-4 flex items-start gap-2 text-sm text-ink-soft">
                <ShieldCheckIcon
                  className="mt-0.5 h-5 w-5 shrink-0 text-primary"
                  aria-hidden="true"
                />
                بعد ما الدكتور يؤكد التشخيص، بتتفتح تمارين طفلك ومجتمع الأهالي الخاص بصعوبته.
              </p>
            )}
          </section>

          {/* الاختصارات */}
          <section aria-labelledby="quick-title" className={card}>
            <h2 id="quick-title" className="text-2xl font-bold text-ink">
              اختصارات
            </h2>

            <ul className="mt-4 space-y-2">
              {tiles.map((tile) => (
                <li key={tile.label}>
                  {tile.to ? (
                    <Link to={tile.to} className={tileClass}>
                      <span className="text-primary">{tile.icon}</span>
                      {tile.label}
                    </Link>
                  ) : (
                    <a href={tile.href} className={tileClass}>
                      <span className="text-primary">{tile.icon}</span>
                      {tile.label}
                    </a>
                  )}
                </li>
              ))}

              <li>
                <button
                  type="button"
                  onClick={openPanel}
                  className={`${tileClass} w-full text-start`}
                >
                  <span className="text-primary">
                    <AccessibilityIcon
                      className="h-6 w-6"
                      aria-hidden="true"
                    />
                  </span>
                  إعدادات سهولة الوصول
                </button>
              </li>
            </ul>
          </section>

          {/* الحجوزات */}
          <section
            aria-labelledby="bookings-title"
            className={`${card} lg:col-span-3`}
          >
            <div className="flex flex-wrap items-center justify-between gap-3">
              <h2
                id="bookings-title"
                className="flex items-center gap-2 text-2xl font-bold text-ink"
              >
                <CalendarCheckIcon
                  className="h-6 w-6 text-primary"
                  aria-hidden="true"
                />
                حجوزاتي ({toArabicDigits(bookings.length)})
              </h2>

              <Button to="/doctors" variant="accent">
                <SearchIcon aria-hidden="true" />
                حجز موعد جديد
              </Button>
            </div>

            {bookingError && (
              <p
                role="alert"
                className="mt-4 rounded-2xl bg-error-tint px-4 py-3 text-sm font-semibold text-error"
              >
                {bookingError}
              </p>
            )}

            {loadingBookings ? (
              <div className="mt-5 h-32 animate-pulse rounded-2xl bg-cream" />
            ) : bookings.length === 0 ? (
              <div className="mt-5">
                <p className="text-ink-soft">
                  مفيش حجوزات لسه. ابدأ بالبحث عن دكتور قريب منك
                  {user.governorate ? ` في ${user.governorate}` : ''}.
                </p>

                <Button to="/doctors" variant="secondary" className="mt-4">
                  <SearchIcon aria-hidden="true" />
                  ابحث عن دكتور
                </Button>
              </div>
            ) : (
              <ul className="mt-4 grid gap-4 md:grid-cols-2">
                {bookings.map((booking) => (
                  <li
                    key={booking.id}
                    className="rounded-2xl border border-line bg-cream/60 p-4"
                  >
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <Link
                          to={`/doctors/${booking.doctorId}`}
                          className="text-lg font-bold text-ink hover:text-primary hover:underline"
                        >
                          {booking.doctorName}
                        </Link>

                        <p className="text-xs text-ink-soft">
                          {booking.doctorSpecialty}
                          {booking.clinicName ? ` · ${booking.clinicName}` : ''}
                        </p>
                      </div>
                    </div>

                    <div className="mt-3 flex items-center justify-between gap-2">
                      <span
                        className={`rounded-full px-3 py-0.5 text-sm font-bold ${
                          booking.status === 'confirmed'
                            ? 'bg-primary-light text-primary'
                            : booking.status === 'examined'
                              ? 'bg-success-tint text-success-ink'
                              : 'bg-error-tint text-error'
                        }`}
                      >
                        {booking.status === 'confirmed'
                          ? 'مؤكد'
                          : booking.status === 'examined'
                            ? 'تم الكشف'
                            : 'ملغي'}
                      </span>
                    </div>

                    <p className="mt-2 text-sm font-semibold text-ink">
                      الطفل: {booking.childName}
                    </p>

                    <p className="text-sm text-ink-soft">
                      {longDate(booking.date)} — {booking.slot}
                    </p>

                    {booking.clinicAddress && (
                      <p className="mt-1 text-xs text-ink-soft">
                        {booking.clinicAddress}
                      </p>
                    )}

                    {booking.notes && (
                      <p className="mt-2 rounded-xl bg-surface p-2 text-xs text-ink-soft">
                        ملاحظتك: {booking.notes}
                      </p>
                    )}

                    {booking.status === 'confirmed' && (
                      <div className="mt-3 flex justify-end">
                        <button
                          type="button"
                          disabled={cancellingId === booking.id}
                          onClick={() => handleCancelBooking(booking.id)}
                          className="min-h-[44px] rounded-full px-4 text-sm font-bold text-error hover:bg-error-tint disabled:opacity-50"
                        >
                          {cancellingId === booking.id
                            ? 'جاري الإلغاء…'
                            : 'إلغاء الحجز'}
                        </button>
                      </div>
                    )}
                  </li>
                ))}
              </ul>
            )}
          </section>

          {/* التشخيص والروشتة */}
          <section aria-labelledby="dx-title" className={card}>
            <h2
              id="dx-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <FileTextIcon className="h-6 w-6 text-primary" aria-hidden="true" />
              التشخيص والروشتة
            </h2>

            {latest ? (
              <div className="mt-4 space-y-2">
                <p className="text-lg font-bold text-ink">
                  {latest.confirmed
                    ? `${conditionLabel(latest.condition)} — ${
                        latest.severity ? severityLabels[latest.severity] : ''
                      }`
                    : 'لم يتأكد التشخيص'}
                </p>

                <p className="text-sm text-ink-soft">
                  {latest.doctorName} — {longDate(latest.createdAt.slice(0, 10))}
                </p>

                <p className="text-ink-soft">
                  <strong className="text-ink">التوصيات:</strong>{' '}
                  {latest.recommendations}
                </p>

                {latest.prescription && (
                  <p className="pt-1">
                    {latest.prescription.dataUrl ? (
                      <a
                        href={latest.prescription.dataUrl}
                        download={latest.prescription.name}
                        className="inline-flex min-h-[44px] items-center gap-2 rounded-full bg-primary-light px-4 font-bold text-primary hover:underline"
                      >
                        <ExternalLinkIcon
                          className="h-4 w-4"
                          aria-hidden="true"
                        />
                        تحميل الروشتة ({latest.prescription.name})
                      </a>
                    ) : (
                      <span className="inline-flex items-center gap-2 rounded-full bg-primary-light px-4 py-2 font-bold text-primary">
                        <FileTextIcon
                          className="h-4 w-4"
                          aria-hidden="true"
                        />
                        الروشتة: {latest.prescription.name}
                      </span>
                    )}
                  </p>
                )}
              </div>
            ) : (
              <div className="mt-5 flex items-start gap-3 rounded-2xl bg-cream/60 p-4 text-ink-soft">
                <LockIcon
                  className="mt-0.5 h-5 w-5 shrink-0"
                  aria-hidden="true"
                />
                <p>
                  هتظهر هنا بعد ما الدكتور يكشف على طفلك ويؤكد التشخيص.
                </p>
              </div>
            )}
          </section>

          {/* المتخصص المتابع */}
          <section aria-labelledby="sp-title" className={card}>
            <h2
              id="sp-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <UserRoundCheckIcon
                className="h-6 w-6 text-primary"
                aria-hidden="true"
              />
              المتخصص المتابع
            </h2>

            {confirmedCase?.specialistName ? (
              <div className="mt-4">
                <p className="text-lg font-bold text-ink">
                  {confirmedCase.specialistName}
                </p>
                <p className="text-sm text-ink-soft">
                  بيتابع تقدّم {confirmedCase.childName} وبيكلّفه بالتمارين.
                </p>
              </div>
            ) : (
              <div className="mt-5 flex items-start gap-3 rounded-2xl bg-cream/60 p-4 text-ink-soft">
                <LockIcon
                  className="mt-0.5 h-5 w-5 shrink-0"
                  aria-hidden="true"
                />
                <p>هيتعيّن لطفلك أخصائي متابعة بعد تأكيد التشخيص.</p>
              </div>
            )}
          </section>

          {/* المجتمع */}
          <section
            aria-labelledby="com-title"
            className={`${card} lg:col-span-3`}
          >
            <h2
              id="com-title"
              className="flex items-center gap-2 text-2xl font-bold text-ink"
            >
              <UsersRoundIcon
                className="h-6 w-6 text-primary"
                aria-hidden="true"
              />
              مجتمعي
            </h2>

            {confirmedCase?.condition ? (
              <div className="mt-4 flex flex-wrap items-center justify-between gap-3">
                <p className="text-ink-soft">
                  انضممت أوتوماتيك لمجتمع{' '}
                  <strong className="text-ink">
                    {conditionLabel(confirmedCase.condition)}
                  </strong>
                  . شارك وتعلّم من أهالي بنفس رحلتك.
                </p>

                <Button
                  to={`/community/${confirmedCase.condition}`}
                  variant="accent"
                >
                  ادخل المجتمع
                </Button>
              </div>
            ) : (
              <div className="mt-4 flex flex-wrap items-center justify-between gap-3">
                <p className="text-ink-soft">
                  تقدر تتابع وتشارك في مجتمع عُسر القراءة والاستشارات العامة مع أهالي وأخصائيين موثّقين.
                </p>

                <Button to="/community" variant="secondary">
                  تصفح المجتمعات
                </Button>
              </div>
            )}
          </section>
        </div>

        <p className="flex items-center gap-2 text-sm text-ink-soft">
          <ShieldCheckIcon
            className="h-5 w-5 shrink-0 text-primary"
            aria-hidden="true"
          />
          المنصة محتوى توعوي وداعم — لا تقدّم تشخيصًا. التشخيص من اختصاص
          الدكتور فقط.
        </p>
      </main>

      {/* نافذة تأكيد تعطيل حساب الطفل */}
      {childToDeactivate && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 px-4 py-6 backdrop-blur-sm"
          role="presentation"
          onClick={() => !saving && setChildToDeactivate(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="deactivate-title"
            aria-describedby="deactivate-description"
            className="w-full max-w-md rounded-3xl border border-line bg-surface p-6 shadow-2xl"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-2xl bg-warning-tint text-warning-ink">
              <AlertTriangleIcon className="h-8 w-8" />
            </div>

            <div className="mt-5 text-center">
              <h2
                id="deactivate-title"
                className="text-2xl font-bold text-ink"
              >
                تأكيد تعطيل الحساب
              </h2>

              <p
                id="deactivate-description"
                className="mt-3 leading-7 text-ink-soft"
              >
                هل أنتِ متأكدة إنك عايزة تعطّلي حساب الطفل؟
              </p>

              <p className="mt-2 text-lg font-bold text-ink">
                {childToDeactivate.name}
              </p>
            </div>

            <div className="mt-5 rounded-2xl border border-warning/20 bg-warning-tint/50 p-4 text-sm leading-6 text-warning-ink">
              <p className="font-bold">ماذا سيحدث بعد التعطيل؟</p>
              <p className="mt-1">
                لن يتمكن الطفل من تسجيل الدخول إلى حسابه، لكن بياناته ستظل
                محفوظة ويمكن إعادة تفعيل الحساب لاحقًا من خلال النظام.
              </p>
            </div>

            <div className="mt-6 flex flex-col-reverse gap-3 sm:flex-row">
              <button
                type="button"
                onClick={() => setChildToDeactivate(null)}
                disabled={saving}
                className="min-h-[48px] flex-1 rounded-xl border border-line bg-surface px-4 font-bold text-ink transition hover:bg-cream disabled:cursor-not-allowed disabled:opacity-60"
              >
                تراجع
              </button>

              <button
                type="button"
                onClick={handleDeactivateChild}
                disabled={saving}
                className="min-h-[48px] flex-1 rounded-xl bg-error px-4 font-bold text-white transition hover:brightness-95 disabled:cursor-not-allowed disabled:opacity-60"
              >
                {saving ? 'جاري تعطيل الحساب...' : 'نعم، عطّلي الحساب'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
