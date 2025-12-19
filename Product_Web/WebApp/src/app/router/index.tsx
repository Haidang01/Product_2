import { RouterProvider } from 'react-router-dom'
import router from './router'

/**
 * AppRouter component that provides the router context to the application
 * Uses the router configuration from router.tsx
 */
export function AppRouter() {
  return <RouterProvider router={router} />
}
