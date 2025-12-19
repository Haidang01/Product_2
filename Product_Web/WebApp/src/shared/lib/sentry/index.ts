import * as Sentry from '@sentry/react'

/**
 * Initialize Sentry with best practices for React applications
 *
 * @param options Additional configuration options
 * @returns Whether Sentry was successfully initialized
 */
export function initializeSentry(): boolean {
  const dsn = import.meta.env.VITE_SENTRY_DSN

  // Don't initialize if DSN is missing
  if (!dsn) {
    if (import.meta.env.DEV) {
      console.warn('Sentry initialization skipped: No DSN provided')
    }
    return false
  }

  // Initialize Sentry
  Sentry.init({
    dsn,
    environment:
      import.meta.env.VITE_SENTRY_ENVIRONMENT || import.meta.env.MODE,
    release: import.meta.env.VITE_APP_VERSION || '1.0.0',

    // Enable integrations
    integrations: [
      Sentry.browserTracingIntegration(),
      Sentry.replayIntegration({
        maskAllText: false,
        blockAllMedia: true,
      }),
    ],

    // Performance monitoring
    tracesSampleRate: 1.0,

    // Session replay for debugging
    replaysSessionSampleRate: 0.1, // Sample 10% of sessions
    replaysOnErrorSampleRate: 1.0, // Sample 100% of sessions with errors
  })

  return true
}
