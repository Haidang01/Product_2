import { RouteObject } from 'react-router-dom'
import { Navigate } from 'react-router-dom'
import { Loadable } from '@/shared/components/ui'
import { lazyModule } from '@/shared/utils'

const Error404Page = lazyModule(() =>
  import(/* webpackChunkName: "error-404" */ '@/shared/components/error/404')
)
const Error403Page = lazyModule(() =>
  import(/* webpackChunkName: "error-403" */ '@/shared/components/error/403')
)

const LoadableError404Page = Loadable(Error404Page, {
  preload: true,
})
const LoadableError403Page = Loadable(Error403Page, {
  preload: true,
})

/**
 * Public routes configuration
 * These routes are accessible without authentication
 * Includes error pages, authentication pages, and other public content
 */
const publicRoutes: RouteObject = {
  id: 'public',
  children: [
    {
      path: '/403',
      element: <LoadableError403Page />,
    },
    {
      path: '/404',
      element: <LoadableError404Page />,
    },
    {
      path: '*',
      element: <Navigate to='/404' replace />,
    },
  ],
}

export { publicRoutes }
