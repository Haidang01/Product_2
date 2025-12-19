import { ReactNode, useEffect } from 'react'
import { useAuthStore } from '../store/authStore'
import { SplashScreen } from '@/shared/components/ui/SplashScreen'

interface AuthInitializerProps {
  children: ReactNode
}

export function AuthInitializer({ children }: AuthInitializerProps) {
  const { isInitialized, initializeAuth, userInfo, isAuthenticated } = useAuthStore()

  // Gọi initializeAuth khi component được mount
  useEffect(() => {
    console.log('🚀 AuthInitializer: Starting initialization')
    initializeAuth()
  }, [initializeAuth])


  // Hiển thị loading screen trong khi chờ xác thực
  if (!isInitialized) {
    return <SplashScreen />
  }

  return <>{children}</>
}
