// Import Dependencies
import { APP_NAME } from '@/shared/constants/app'
import { useDocumentTitle } from '@/shared/hooks/useDocumentTitle'
import { ElementType, Fragment, ReactNode } from 'react'

// Local Imports

// ----------------------------------------------------------------------

type PageProps<T extends ElementType = typeof Fragment> = {
  title?: string
  component?: T
  children: ReactNode
} & React.ComponentPropsWithoutRef<T>

function Page<T extends ElementType = typeof Fragment>({
  title = '',
  component,
  children,
  ...rest
}: PageProps<T>) {
  const Component: ElementType = component || Fragment
  useDocumentTitle(`${title} - ${APP_NAME}`)

  return <Component {...rest}>{children}</Component>
}

export { Page }
