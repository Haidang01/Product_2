import { RouteObject } from 'react-router-dom'
import { Navigate } from 'react-router-dom'
import GhostGuard from '@/middleware/GhostGuard'
import { Loadable } from '@/shared/components/ui'
import { lazyModule } from '@/shared/utils/lazy-import'

/**
 * Ghost routes configuration
 * These routes are accessible only for non-authenticated users
 * Used for authentication pages like login, signup, etc.
 */

// Lazy load login page
const LoginPage = lazyModule(
  () =>
    import(/* webpackChunkName: "auth-login" */ '@/app/pages/Auth/LoginPage')
)

// Wrap with Loadable to support preload and fallback UI
const OptimizedLoginPage = Loadable(LoginPage, {
  preload: true, // Tự động preload để tăng UX
})

// Optional: preload login page sau khi trang chính tải xong
if (typeof window !== 'undefined') {
  const preloadLogin = () => {
    OptimizedLoginPage.preload?.()
  }

  // Preload sau khi window load, tránh ảnh hưởng initial load
  window.addEventListener('load', () => {
    setTimeout(preloadLogin, 2000)
  })
}

const ghostRoutes: RouteObject = {
  id: 'ghost',
  Component: GhostGuard,
  children: [
    {
      path: '/',
      element: <Navigate to='/login' replace />,
    },
    {
      path: '/login',
      element: <OptimizedLoginPage />,
    },
  ],
}

export { ghostRoutes }
