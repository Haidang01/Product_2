import { useMutation } from '@tanstack/react-query'
import { toast } from 'sonner'
import { useNavigate } from 'react-router-dom'
import { authService } from '@/shared/api/services/authService'
import { useAuthStore } from '@/app/store/authStore'
import { queryClient, queryKeys } from '@/shared/lib/react-query/QueryProvider'
import { LoginRequest } from '@/shared/types'

/**
 * Custom hook for login functionality with support for additional callbacks
 * Separates login logic from store - store only manages state
 */
export function useLogin(
  onLoginSuccess?: (response: any, credentials: LoginRequest) => void
) {
  const { setAuth, setLoading, setError } = useAuthStore()

  return useMutation({
    mutationFn: (credentials: LoginRequest) => {
      setLoading(true)
      setError(null)
      return authService
        .login(credentials)
        .then(response => ({ response, credentials }))
    },
    onSuccess: ({ response, credentials }) => {
      console.log('Login successful:', response)

      // Update auth store with login data
      setAuth({
        token: response.token,
        userInfo: response.userInfo,
      })

      // Cache user data in React Query
      queryClient.setQueryData(queryKeys.auth.user, response.userInfo)

      // Load permissions in background
      authService
        .getPermissions(response.userInfo.groupCode)
        .then(permissions => {
          queryClient.setQueryData(queryKeys.auth.permissions, permissions)
        })
        .catch(err => console.warn('Failed to fetch permissions:', err))

      // Call additional callback if provided
      if (onLoginSuccess) {
        onLoginSuccess(response, credentials)
      }

      // Show success message
      toast.success('Đăng nhập thành công!')
    },
  })
}

/**
 * Custom hook for logout functionality
 * No API call needed - just clear local auth data
 */
export function useLogout() {
  const { clearAuth } = useAuthStore()
  const navigate = useNavigate()

  const logout = () => {
    // Clear auth store
    clearAuth()

    // Clear auth-related queries from cache
    queryClient.removeQueries({ queryKey: queryKeys.auth.user })
    queryClient.removeQueries({ queryKey: queryKeys.auth.permissions })

    // Navigate to login
    navigate('/login', { replace: true })

    // Show success message
    toast.success('Đã đăng xuất thành công')
  }

  return { logout }
}
