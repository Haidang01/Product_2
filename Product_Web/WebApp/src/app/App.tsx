import { lazy } from 'react'
import { ErrorBoundary } from 'react-error-boundary'
import { AppProviders } from './providers'
import { AppRouter } from './router'
import { ErrorFallback } from '../shared/components/error'
import { GlobalLoader } from '../shared/components/ui'

// Dynamically load the Sentry-enhanced error fallback when Sentry is enabled
const ErrorFallbackComponent =
  import.meta.env.VITE_ENABLE_SENTRY === 'true'
    ? lazy(() =>
        import('../shared/components/error/SentryErrorFallback').then(
          module => ({
            default: module.ErrorFallback,
          })
        )
      )
    : ErrorFallback

/**
 * Root application component with error handling and suspense boundaries
 * Features:
 * - Enhanced error boundary with Sentry integration
 * - Optimized code splitting with suspense
 * - Accessibility improvements
 */
export function App() {
  return (
    <ErrorBoundary FallbackComponent={ErrorFallbackComponent}>
      <AppProviders>
        <AppRouter />
        <GlobalLoader />
      </AppProviders>
    </ErrorBoundary>
  )
}
