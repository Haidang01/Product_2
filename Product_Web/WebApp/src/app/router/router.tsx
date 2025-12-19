// Import Dependencies
import { createBrowserRouter, RouteObject } from 'react-router-dom'

// Local Imports
import { protectedRoutes } from './protected'
import { ghostRoutes } from './ghost'
import { publicRoutes } from './public'
import { SplashScreen } from '@/shared/components/ui/SplashScreen'
import RootErrorBoundary from '@/shared/components/error/RootErrorBoundary'
import Root from '../../shared/components/layout/Root'

/**
 * Main application router configuration
 * Combines protected, ghost, and public routes under a common root
 */

// Use explicit type annotation to avoid TypeScript errors with the router
const router = createBrowserRouter(
  [
    {
      id: 'root',
      Component: Root,
      hydrateFallbackElement: <SplashScreen />,
      ErrorBoundary: RootErrorBoundary,
      children: [protectedRoutes, ghostRoutes, publicRoutes] as RouteObject[],
    },
  ],
  {
    basename: import.meta.env.BASE_URL || '/',
  }
) as unknown as ReturnType<typeof createBrowserRouter>

export default router
