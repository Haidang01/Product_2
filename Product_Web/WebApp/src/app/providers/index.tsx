import { ReactNode } from 'react'
import { QueryClientProvider } from '@tanstack/react-query'
import { ReactQueryDevtools } from '@tanstack/react-query-devtools'
import { Toaster } from 'sonner'
import { ThemeProvider } from './ThemeProvider'
import { I18nProvider } from './I18nProvider'
import { AuthInitializer } from './AuthInitializer'
import { queryClient } from '../../shared/lib/react-query'
import useSettingStore from '../store/useSettingStore'

interface AppProvidersProps {
  children: ReactNode
}

export function AppProviders({ children }: AppProvidersProps) {
  const { mode } = useSettingStore()

  return (
    <QueryClientProvider client={queryClient}>
      {import.meta.env.VITE_NODE_ENV === 'development' && (
        <ReactQueryDevtools initialIsOpen={false} />
      )}

      <I18nProvider>
        <ThemeProvider>
          <AuthInitializer>{children}</AuthInitializer>

          {/* Toast Notifications */}
          <Toaster
            theme={mode}
            duration={3000}
            position='top-right'
            richColors
            closeButton
            expand={true}
          />
        </ThemeProvider>
      </I18nProvider>
    </QueryClientProvider>
  )
}
