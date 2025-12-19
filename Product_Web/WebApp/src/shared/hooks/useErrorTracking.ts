import { useCallback, useMemo } from 'react'

/**
 * Custom hook for error tracking and performance monitoring.
 * Provides a set of utility functions to track errors and performance metrics
 * with Sentry when enabled.
 */
export function useErrorTracking() {
  /**
   * Track an error in the application
   * @param error The error object or error message
   * @param context Additional context about the error
   * @returns The event ID if available, otherwise undefined
   */
  const trackError = useCallback(
    async (error: Error | string, context?: Record<string, any>) => {
      // Only attempt to use Sentry if it's enabled
      if (import.meta.env.VITE_ENABLE_SENTRY !== 'true') {
        console.error(error)
        return
      }

      try {
        const sentry = await import('@sentry/react')

        // Handle both Error objects and string messages
        if (typeof error === 'string') {
          return sentry.captureMessage(error, {
            level: 'error',
            ...(context ? { extra: context } : {}),
          })
        } else {
          return sentry.captureException(error, {
            ...(context ? { extra: context } : {}),
          })
        }
      } catch (err) {
        // Fallback to console if Sentry fails to load
        console.error('Failed to capture error with Sentry:', error)
        console.error('Original error:', error)
      }
    },
    []
  )

  /**
   * Track a performance span in the application
   * @param operation The name of the operation being performed
   * @param callback The function to execute and measure
   * @returns The result of the callback function
   */
  const trackPerformance = useCallback(
    async <T>(
      operation: string,
      callback: () => Promise<T> | T
    ): Promise<T> => {
      // Skip performance tracking if Sentry is disabled
      if (import.meta.env.VITE_ENABLE_SENTRY !== 'true') {
        return callback()
      }

      try {
        // Fallback to simpler performance tracking without transactions
        // Execute and time the callback
        const startTime = performance.now()
        const result = await callback()
        const duration = performance.now() - startTime

        if (duration > 1000) {
          // Longer than 1 second might be worth logging
          console.info(
            `Performance: Operation "${operation}" took ${duration.toFixed(2)}ms`
          )
        }

        return result
      } catch (error) {
        // Re-throw the error to preserve normal error flow
        throw error
      }
    },
    []
  )

  /**
   * Set user information for Sentry
   * @param user The user information to set
   */
  const setUser = useCallback(
    async (
      user: {
        id: string
        email?: string
        username?: string
        [key: string]: any
      } | null
    ) => {
      if (import.meta.env.VITE_ENABLE_SENTRY !== 'true') {
        return
      }

      try {
        const sentry = await import('@sentry/react')

        // Capture a console event to add user context
        const eventId = sentry.captureMessage('User context updated', {
          level: 'info',
          ...(user ? { user } : {}),
        })

        return eventId
      } catch (err) {
        console.warn('Failed to set user info in Sentry:', err)
      }
    },
    []
  )

  /**
   * Set a global tag for Sentry
   * @param key The tag key
   * @param value The tag value
   */
  const setTag = useCallback(async (key: string, value: string) => {
    if (import.meta.env.VITE_ENABLE_SENTRY !== 'true') {
      return
    }

    try {
      const sentry = await import('@sentry/react')

      // Capture a message with tag context
      const tags: Record<string, string> = {}
      tags[key] = value

      const eventId = sentry.captureMessage('Tag updated', {
        level: 'info',
        tags: tags,
      })

      return eventId
    } catch (err) {
      console.warn('Failed to set tag in Sentry:', err)
    }
  }, [])

  return useMemo(
    () => ({
      trackError,
      trackPerformance,
      setUser,
      setTag,
    }),
    [trackError, trackPerformance, setUser, setTag]
  )
}
