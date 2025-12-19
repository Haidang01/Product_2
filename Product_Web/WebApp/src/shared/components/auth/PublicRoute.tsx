import { Navigate, useLocation } from 'react-router-dom'
import { ReactNode } from 'react'
import { useAuthStore } from '@/app/store/authStore'
import { getUserInfo } from '@/shared/utils/userUtils'

interface PublicRouteProps {
  children: ReactNode
  redirectTo?: string
}

export const PublicRoute = ({
  children,
  redirectTo = '/dashboard',
}: PublicRouteProps) => {
  const { isAuthenticated } = useAuthStore()
  const location = useLocation()
  const { token } = getUserInfo()

  // Check if user is already authenticated
  const isUserAuthenticated = isAuthenticated || !!token

  if (isUserAuthenticated) {
    // Get return URL from query params or use default redirect
    const searchParams = new URLSearchParams(location.search)
    const returnUrl = searchParams.get('returnUrl')

    if (returnUrl) {
      return <Navigate to={decodeURIComponent(returnUrl)} replace />
    }

    return <Navigate to={redirectTo} replace />
  }

  return <>{children}</>
}

export default PublicRoute
