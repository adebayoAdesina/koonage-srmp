import { Navigate, Outlet, Route, Routes } from 'react-router'
import { useAppSelector } from '@/app/store'
import { AppLayout } from '@/components/layout/AppLayout'
import type { UserRole } from '@/features/auth/authSlice'
import { AccountPage } from '@/pages/AccountPage'
import { DashboardPage } from '@/pages/DashboardPage'
import { ForgotPasswordPage } from '@/pages/ForgotPasswordPage'
import { LoginPage } from '@/pages/LoginPage'
import { NewRequestPage } from '@/pages/NewRequestPage'
import { NotFoundPage } from '@/pages/NotFoundPage'
import { RegisterPage } from '@/pages/RegisterPage'
import { RequestDetailPage } from '@/pages/RequestDetailPage'
import { RequestsPage } from '@/pages/RequestsPage'
import { ResetPasswordPage } from '@/pages/ResetPasswordPage'
import { TeamPage } from '@/pages/TeamPage'

// UX only: the API must enforce the same rules
function RequireAuth({ role }: { role?: UserRole }) {
  const user = useAppSelector((state) => state.auth.user)
  if (!user) return <Navigate to="/login" replace />
  if (role && user.role !== role) return <Navigate to="/" replace />
  return <Outlet />
}

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />
      <Route element={<RequireAuth />}>
        <Route element={<AppLayout />}>
          <Route index element={<DashboardPage />} />
          <Route path="requests" element={<RequestsPage />} />
          <Route path="requests/:id" element={<RequestDetailPage />} />
          <Route path="account" element={<AccountPage />} />
          <Route element={<RequireAuth role="Customer" />}>
            <Route path="requests/new" element={<NewRequestPage />} />
          </Route>
          <Route element={<RequireAuth role="Administrator" />}>
            <Route path="team" element={<TeamPage />} />
          </Route>
        </Route>
      </Route>
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  )
}
