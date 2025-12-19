// Import Dependencies
import { useAuthStore } from '@/app/store/authStore'
import { REDIRECT_URL_KEY, HOME_PATH } from '@/shared/constants'
import { Navigate, useOutlet } from 'react-router-dom'

// Local Imports

// ----------------------------------------------------------------------

export default function GhostGuard() {
  const outlet = useOutlet()
  const { isAuthenticated } = useAuthStore()

  const url = `${new URLSearchParams(window.location.search).get(
    REDIRECT_URL_KEY
  )}`

  if (isAuthenticated) {
    console.log('✅ Authenticated, redirecting from login')
    if (url && url !== '' && url !== 'null') {
      console.log('🔄 Redirecting to:', url)
      return <Navigate to={url} />
    }
    console.log('🏠 Redirecting to home')
    return <Navigate to={HOME_PATH} />
  }

  console.log('👻 Not authenticated, showing login page')
  return <>{outlet}</>
}
