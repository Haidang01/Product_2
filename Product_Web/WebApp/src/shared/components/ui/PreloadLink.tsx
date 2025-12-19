import { Link, LinkProps } from 'react-router-dom'
import { ComponentType, forwardRef, useCallback, ReactNode } from 'react'

type PreloadableComponent = ComponentType<any> & {
  preload?: () => void
}

interface PreloadLinkProps extends LinkProps {
  component?: PreloadableComponent
  children: ReactNode
}

/**
 * Component Link nâng cao với khả năng preload
 * Tự động preload component khi hover hoặc focus vào link
 */
export const PreloadLink = forwardRef<HTMLAnchorElement, PreloadLinkProps>(
  ({ component, children, ...props }, ref) => {
    const handlePreload = useCallback(() => {
      if (
        component &&
        'preload' in component &&
        typeof component.preload === 'function'
      ) {
        component.preload()
      }
    }, [component])

    return (
      <Link
        ref={ref}
        onMouseEnter={handlePreload}
        onFocus={handlePreload}
        {...props}
      >
        {children}
      </Link>
    )
  }
)

PreloadLink.displayName = 'PreloadLink'
