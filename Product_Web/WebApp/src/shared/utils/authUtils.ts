import { getUserInfo } from './userUtils'
import { useAuthStore } from '@/app/store/authStore'

/**
 * Check if user is currently authenticated
 * Checks both auth store state and stored token
 */
export const isAuthenticated = (): boolean => {
  const { isAuthenticated: storeAuth } = useAuthStore.getState()
  const { token } = getUserInfo()

  return storeAuth || !!token
}

/**
 * Check if current route requires authentication
 */
export const isProtectedRoute = (pathname: string): boolean => {
  const publicRoutes = [
    '/auth/login',
    '/auth/register',
    '/auth/forgot-password',
  ]
  const publicPaths = ['/public', '/docs', '/api-docs']

  // Check if it's explicitly a public route
  if (publicRoutes.includes(pathname)) {
    return false
  }

  // Check if it starts with a public path
  if (publicPaths.some(path => pathname.startsWith(path))) {
    return false
  }

  // All other routes are protected by default
  return true
}

/**
 * Get redirect URL for unauthenticated users trying to access protected routes
 */
export const getLoginRedirectUrl = (currentPath: string): string => {
  if (isProtectedRoute(currentPath)) {
    const returnUrl = encodeURIComponent(currentPath + window.location.search)
    return `/auth/login?returnUrl=${returnUrl}`
  }

  return '/auth/login'
}

/**
 * Clear all authentication data
 */
export const clearAuthData = (): void => {
  // Clear localStorage
  localStorage.removeItem('user')
  localStorage.removeItem('token')
  localStorage.removeItem('permissions')

  // Clear sessionStorage if used
  sessionStorage.removeItem('user')
  sessionStorage.removeItem('token')

  // Clear auth store
  useAuthStore.getState().clearAuth()
}
