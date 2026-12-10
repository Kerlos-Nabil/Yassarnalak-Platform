import { useEffect } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';

import { Landing } from './pages/Landing';
import { ChildExercise } from './pages/ChildExercise';
import { ChildDashboard } from './pages/ChildDashboard';
import { ChildExercises } from './pages/ChildExercises';
import { SpecialistDashboard } from './pages/SpecialistDashboard';
import { ExerciseLibrary } from './pages/ExerciseLibrary';
import { SpecialistEvaluations } from './pages/SpecialistEvaluations';
import { ExerciseStudio } from './pages/ExerciseStudio';
import { SignUp } from './pages/SignUp';
import { Login } from './pages/Login';
import { ForgotPassword } from './pages/ForgotPassword';
import { Doctors } from './pages/Doctors';
import { DoctorProfile } from './pages/DoctorProfile';
import { DoctorHome } from './pages/DoctorHome';
import { DiagnosisForm } from './pages/DiagnosisForm';
import { Communities } from './pages/Communities';
import { CommunityPage } from './pages/CommunityPage';
import { AskQuestionPage } from './pages/AskQuestionPage';
import { MyQuestionsPage } from './pages/MyQuestionsPage';
import { SpecialistQuestionsPage } from './pages/SpecialistQuestionsPage';
import { ParentProfile } from './pages/ParentProfile';
import { Leaderboard } from './pages/Leaderboard';
import { AdminDashboard } from './pages/AdminDashboard';
import { PendingReview } from './pages/PendingReview';
import { ResetPassword } from './pages/ResetPassword';
import { ChangePassword } from './pages/ChangePassword';
import { AuthProvider } from './auth/AuthContext';
import { GuestOnly, RequireAuth } from './auth/RequireAuth';

import { AccessibilityProvider } from './a11y/AccessibilityProvider';
import { AccessibilityWidget } from './a11y/AccessibilityWidget';
import { DyslexiaDetails } from './pages/DyslexiaDetails';
import { PlatformInfo } from './pages/PlatformInfo';
export function App() {
  useEffect(() => {
    document.documentElement.dir = 'rtl';
    document.documentElement.lang = 'ar';
  }, []);

  return (
    <AuthProvider>
      <AccessibilityProvider>
        <div
          dir="rtl"
          lang="ar"
          className="min-h-screen w-full bg-cream font-sans text-ink"
        >
          <BrowserRouter>
            <Routes>
              <Route path="/" element={<Landing />} />

              <Route path="/exercise" element={<ChildExercise />} />

              <Route
                path="/child"
                element={
                  <RequireAuth roles={['child']}>
                    <ChildDashboard />
                  </RequireAuth>
                }
              />

              <Route
                path="/child/exercises"
                element={
                  <RequireAuth roles={['child']}>
                    <ChildExercises />
                  </RequireAuth>
                }
              />

              <Route
                path="/login"
                element={
                  <GuestOnly>
                    <Login />
                  </GuestOnly>
                }
              />

              <Route
                path="/reset-password"
                element={
                  <GuestOnly>
                    <ResetPassword />
                  </GuestOnly>
                }
              />

              <Route
                path="/change-password"
                element={
                  <RequireAuth roles={['parent', 'doctor', 'specialist', 'admin']}>
                    <ChangePassword />
                  </RequireAuth>
                }
              />
              <Route path="/dyslexia" element={<DyslexiaDetails />} />
              <Route path="/about" element={<PlatformInfo section="about" />} />
              <Route path="/privacy" element={<PlatformInfo section="privacy" />} />
              <Route path="/contact" element={<PlatformInfo section="contact" />} />
              <Route path="/signup" element={<SignUp />} />

              <Route
                path="/forgot-password"
                element={
                  <GuestOnly>
                    <ForgotPassword />
                  </GuestOnly>
                }
              />

              <Route
                path="/profile"
                element={
                  <RequireAuth roles={['parent']}>
                    <ParentProfile />
                  </RequireAuth>
                }
              />

              <Route
                path="/leaderboard"
                element={
                  <RequireAuth roles={['child', 'parent', 'doctor', 'specialist', 'admin']}>
                    <Leaderboard />
                  </RequireAuth>
                }
              />

              <Route
                path="/admin"
                element={
                  <RequireAuth roles={['admin']}>
                    <AdminDashboard />
                  </RequireAuth>
                }
              />

              <Route
                path="/pending"
                element={
                  <RequireAuth roles={['doctor', 'specialist']}>
                    <PendingReview />
                  </RequireAuth>
                }
              />

              <Route path="/doctors" element={<Doctors />} />

              <Route path="/doctors/:id" element={<DoctorProfile />} />

              <Route
                path="/doctor"
                element={
                  <RequireAuth roles={['doctor']} approvedOnly>
                    <DoctorHome />
                  </RequireAuth>
                }
              />

              <Route
                path="/doctor/case/:bookingId"
                element={
                  <RequireAuth roles={['doctor']} approvedOnly>
                    <DiagnosisForm />
                  </RequireAuth>
                }
              />

              <Route
                path="/community"
                element={
                  <RequireAuth
                    roles={['parent', 'doctor', 'specialist']}
                    approvedOnly
                  >
                    <Communities />
                  </RequireAuth>
                }
              />

              <Route
                path="/community/ask"
                element={
                  <RequireAuth roles={['parent']}>
                    <AskQuestionPage />
                  </RequireAuth>
                }
              />

              <Route
                path="/community/my-questions"
                element={
                  <RequireAuth roles={['parent']}>
                    <MyQuestionsPage />
                  </RequireAuth>
                }
              />

              <Route
                path="/community/:key"
                element={
                  <RequireAuth
                    roles={['parent', 'specialist']}
                    approvedOnly
                  >
                    <CommunityPage />
                  </RequireAuth>
                }
              />

              <Route
                path="/dashboard"
                element={
                  <RequireAuth roles={['specialist']} approvedOnly>
                    <SpecialistDashboard />
                  </RequireAuth>
                }
              />

              <Route
                path="/specialist/exercises"
                element={
                  <RequireAuth roles={['doctor', 'specialist']} approvedOnly>
                    <ExerciseLibrary />
                  </RequireAuth>
                }
              />

              <Route
                path="/specialist/evaluations"
                element={
                  <RequireAuth roles={['doctor', 'specialist']} approvedOnly>
                    <SpecialistEvaluations />
                  </RequireAuth>
                }
              />

              <Route
                path="/specialist/questions"
                element={
                  <RequireAuth roles={['specialist']} approvedOnly>
                    <SpecialistQuestionsPage />
                  </RequireAuth>
                }
              />

              <Route
                path="/studio"
                element={
                  <RequireAuth
                    roles={['doctor', 'specialist']}
                    approvedOnly
                  >
                    <ExerciseStudio />
                  </RequireAuth>
                }
              />

              <Route path="*" element={<Navigate to="/" replace />} />
            </Routes>
          </BrowserRouter>
        </div>

        <AccessibilityWidget />
      </AccessibilityProvider>
    </AuthProvider>
  );
}
