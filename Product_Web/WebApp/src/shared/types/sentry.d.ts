// Type definitions for @sentry/react
declare module '@sentry/react' {
  export interface SentryIntegration {
    name: string
    [key: string]: any
  }

  export interface SentryOptions {
    dsn?: string
    environment?: string
    release?: string
    debug?: boolean
    integrations?: SentryIntegration[]
    tracesSampleRate?: number
    replaysSessionSampleRate?: number
    replaysOnErrorSampleRate?: number
    [key: string]: any
  }

  export interface CaptureContext {
    level?: 'fatal' | 'error' | 'warning' | 'log' | 'info' | 'debug'
    tags?: Record<string, string>
    extra?: Record<string, any>
    fingerprint?: string[]
    user?: {
      id?: string
      email?: string
      ip_address?: string
      username?: string
      [key: string]: any
    }
    contexts?: Record<string, Record<string, any>>
    [key: string]: any
  }

  export interface ReplayOptions {
    maskAllText?: boolean
    blockAllMedia?: boolean
    [key: string]: any
  }

  export function init(options: SentryOptions): void

  export function captureException(
    exception: any,
    context?: CaptureContext
  ): string

  export function captureMessage(
    message: string,
    context?: CaptureContext
  ): string

  export function captureEvent(event: any): string

  export function withProfiler<P>(
    component: React.ComponentType<P>,
    options?: { name?: string }
  ): React.ComponentType<P>

  export function browserTracingIntegration(options?: any): SentryIntegration

  export function replayIntegration(options?: ReplayOptions): SentryIntegration

  export function withErrorBoundary<P>(
    component: React.ComponentType<P>,
    options?: {
      fallback?:
        | React.ReactElement
        | ((
            error: Error,
            componentStack: string,
            resetError: () => void
          ) => React.ReactElement)
      onError?: (error: Error, componentStack: string, eventId: string) => void
    }
  ): React.ComponentType<P>

  export const ErrorBoundary: React.ComponentClass<{
    fallback?:
      | React.ReactElement
      | ((
          error: Error,
          componentStack: string,
          resetError: () => void
        ) => React.ReactElement)
    onError?: (error: Error, componentStack: string, eventId: string) => void
    children?: React.ReactNode
  }>

  export function showReportDialog(options?: {
    eventId?: string
    dsn?: string
    user?: {
      email?: string
      name?: string
    }
    lang?: string
    title?: string
    subtitle?: string
    subtitle2?: string
    labelName?: string
    labelEmail?: string
    labelComments?: string
    labelClose?: string
    labelSubmit?: string
    errorGeneric?: string
    errorFormEntry?: string
    successMessage?: string
    onLoad?: () => void
  }): void

  export function captureUserFeedback(arg0: {
    event_id: any
    name: string
    email: string
    comments: string
  }) {
    throw new Error('Function not implemented.')
  }

  export function lastEventId(): any {
    throw new Error('Function not implemented.')
  }

  export function addMeasurement(
    name: any,
    roundedValue: number,
    rating: string
  ) {
    throw new Error('Function not implemented.')
  }

  export function addBreadcrumb(arg0: {
    category: string
    message: string
    data: { value: number }
    level: string
  }) {
    throw new Error('Function not implemented.')
  }
}
