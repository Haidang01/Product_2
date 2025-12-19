import {
  Suspense,
  ReactNode,
  forwardRef,
  ComponentType,
  ForwardRefExoticComponent,
  RefAttributes,
} from 'react'
import { ErrorBoundary } from 'react-error-boundary'
import { GlobalLoader } from './GlobalLoader'

// ==============================|| LOADABLE - LAZY LOADING ||============================== //

interface LoadableOptions {
  fallback?: ReactNode
  errorFallback?: ReactNode
  ssr?: boolean
  preload?: boolean
  /** Additional a11y attributes */
  a11y?: {
    /** Aria-label for loading state */
    loadingLabel?: string
    /** Announce loading status to screen readers */
    announceLoading?: boolean
  }
}

type LoadableComponent<P, R> = ForwardRefExoticComponent<
  P & RefAttributes<R>
> & {
  preload?: () => Promise<any>
}

/**
 * Enhanced Loadable wrapper supporting lazy loading components
 * - Integrates Suspense with customizable fallback
 * - Supports error boundaries
 * - Provides preload capability
 * - Enhanced accessibility support
 * - Supports ref forwarding
 *
 * @param Component Component to lazy load
 * @param options Options like fallback, errorFallback, preload, a11y settings
 */
export function Loadable<P extends object = {}, R = any>(
  Component: ComponentType<P>,
  options?: LoadableOptions
): LoadableComponent<P, R> {
  const {
    fallback = <GlobalLoader open={true} />,
    errorFallback = null,
    preload = false,
    a11y = {
      loadingLabel: 'Loading content',
      announceLoading: true,
    },
  } = options || {}

  // Create forwarded component with enhanced error handling
  const LoadableComponent = forwardRef<R, P>((props, ref) => {
    const LoadingComponent = (
      <div
        role={a11y.announceLoading ? 'status' : undefined}
        aria-live={a11y.announceLoading ? 'polite' : undefined}
        aria-label={a11y.loadingLabel}
      >
        {fallback}
      </div>
    )

    // Use a type assertion to safely pass both props and ref
    const componentProps = { ...props, ref } as any

    return (
      <ErrorBoundary
        fallbackRender={({ error }) =>
          errorFallback || (
            <div role='alert'>
              <h2>Error loading component</h2>
              <p>{error.message}</p>
            </div>
          )
        }
      >
        <Suspense fallback={LoadingComponent}>
          <Component {...componentProps} />
        </Suspense>
      </ErrorBoundary>
    )
  })

  // Set display name for better debugging
  const componentName = Component.displayName || Component.name || 'Component'
  LoadableComponent.displayName = `Loadable(${componentName})`

  // Add preload method (if Component supports it)
  if (preload && 'preload' in Component) {
    ;(LoadableComponent as LoadableComponent<P, R>).preload = (
      Component as any
    ).preload
  }

  return LoadableComponent as LoadableComponent<P, R>
}
