import { Navigate, useLocation } from 'react-router-dom'
import { ReactNode } from 'react'
import { useAuthStore } from '@/app/store/authStore'

interface ProtectedRouteProps {
  children: ReactNode
  redirectTo?: string
}

export const ProtectedRoute = ({
  children,
  redirectTo = '/auth/login',
}: ProtectedRouteProps) => {
  const { isAuthenticated } = useAuthStore()
  const location = useLocation()

  if (!isAuthenticated) {
    // Save the attempted location for redirect after login
    const returnUrl = encodeURIComponent(location.pathname + location.search)
    return <Navigate to={`${redirectTo}?returnUrl=${returnUrl}`} replace />
  }

  return <>{children}</>
}

export default ProtectedRoute
