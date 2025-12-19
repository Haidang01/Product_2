// Import Dependencies
import { Outlet, ScrollRestoration } from 'react-router-dom'
import { useAuthStore } from '../../../app/store/authStore'
import { SplashScreen } from '@/shared/components/ui/SplashScreen'

// Local Imports

function Root() {
  const { isInitialized } = useAuthStore()
  if (!isInitialized) {
    return <SplashScreen />
  }

  return (
    <>
      <ScrollRestoration />
      <Outlet />
    </>
  )
}

export default Root
