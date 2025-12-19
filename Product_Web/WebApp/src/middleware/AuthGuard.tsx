// Import Dependencies
import { useAuthStore } from '@/app/store/authStore'
import { GHOST_ENTRY_PATH, REDIRECT_URL_KEY } from '@/shared/constants'
import { Navigate, useLocation, useOutlet } from 'react-router-dom'

// Local Imports
// ----------------------------------------------------------------------

export default function AuthGuard() {
  const outlet = useOutlet()
  const { isAuthenticated } = useAuthStore()

  const location = useLocation()

  console.log('🛡️ AuthGuard check:', { isAuthenticated, pathname: location.pathname })

  if (!isAuthenticated) {
    console.log('❌ Not authenticated, redirecting to login')
    return (
      <Navigate
        to={`${GHOST_ENTRY_PATH}?${REDIRECT_URL_KEY}=${location.pathname}`}
        replace
      />
    )
  }

  console.log('✅ Authenticated, rendering protected content')
  return <>{outlet}</>
}
