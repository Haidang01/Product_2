import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import { isTokenValid, setSession } from '@/shared/utils/jwt'
import { UserInfo } from '@/shared/types/auth'

interface AuthState {
  token: string | null
  userInfo: UserInfo | null
  isAuthenticated: boolean
  isLoading: boolean
  isInitialized: boolean
  error: string | null
  permissions?: Record<string, boolean> | null
}

interface AuthActions {
  initializeAuth: () => Promise<void>
  setAuth: (authData: { token: string; userInfo: UserInfo }) => void
  clearAuth: () => void
  setLoading: (loading: boolean) => void
  setError: (error: string | null) => void
  debugState: () => void
}

type AuthStore = AuthState & AuthActions

export const useAuthStore = create<AuthStore>()(
  persist(
    set => ({
      // ----- State -----
      token: null,
      userInfo: null,
      permissions: null,
      isAuthenticated: false,
      isLoading: false,
      isInitialized: false,
      error: null,

      // ----- Actions -----

      initializeAuth: async () => {
        try {
          // Debug state before initialization
          console.log('🚀 Starting auth initialization...')
          useAuthStore.getState().debugState()

          // Lấy current state để kiểm tra xem đã có dữ liệu persist chưa
          const currentState = useAuthStore.getState()
          console.log('🔄 Khôi phục auth state:', currentState)

          const token = localStorage.getItem('authToken') || currentState.token

          // Đảm bảo token tồn tại trước khi kiểm tra tính hợp lệ
          if (!token) {
            // Không có token - đặt trạng thái đã khởi tạo nhưng chưa xác thực
            set({ isInitialized: true, isAuthenticated: false })
            return
          }

          // Chỉ kiểm tra tính hợp lệ của token ở phía client (không gọi server)
          const isValid = isTokenValid(token)

          if (!isValid) {
            // Token không hợp lệ ở phía client - xóa token và đặt trạng thái đã khởi tạo nhưng chưa xác thực
            setSession(null)
            set({
              isInitialized: true,
              isAuthenticated: false,
              token: null,
              userInfo: null,
            })
            return
          }

          // Token hợp lệ ở phía client - thiết lập session
          setSession(token)

          // Nếu userInfo đã có trong state (từ persist), dùng nó
          // Nếu không, thử lấy từ localStorage
          let userInfo = currentState.userInfo
          if (!userInfo) {
            const storedUserInfo = localStorage.getItem('userInfo')
            if (storedUserInfo) {
              try {
                userInfo = JSON.parse(storedUserInfo)
              } catch (error) {
                console.error('Failed to parse stored user info:', error)
              }
            }
          }

          console.log('✅ Auth khôi phục thành công:', {
            token: !!token,
            userInfo,
          })

          set({
            token,
            userInfo,
            isAuthenticated: true,
            isInitialized: true,
          })

          // Debug state after initialization
          console.log('✅ Auth initialization completed')
          useAuthStore.getState().debugState()
        } catch (error) {
          // Bắt mọi lỗi không mong muốn để tránh ứng dụng bị treo
          console.error('Auth initialization error:', error)
          set({ isInitialized: true, isAuthenticated: false })
        }
      },

      // Simple state setters
      setAuth: (authData: { token: string; userInfo: UserInfo }) => {
        setSession(authData.token)
        set({
          token: authData.token,
          userInfo: authData.userInfo,
          isAuthenticated: true,
          isLoading: false,
          error: null,
        })
      },

      setLoading: (loading: boolean) => {
        set({ isLoading: loading })
      },

      setError: (error: string | null) => {
        set({ error, isLoading: false })
      },

      clearAuth: () => {
        setSession(null)
        set({
          token: null,
          userInfo: null,
          permissions: null,
          isAuthenticated: false,
          error: null,
        })
      },

      debugState: () => {
        const state = useAuthStore.getState()
        console.log('🔍 AuthStore Debug:', {
          isAuthenticated: state.isAuthenticated,
          isInitialized: state.isInitialized,
          hasToken: !!state.token,
          hasUserInfo: !!state.userInfo,
          userInfo: state.userInfo,
          localStorage: {
            'auth-store': localStorage.getItem('auth-store'),
            authToken: localStorage.getItem('authToken'),
            userInfo: localStorage.getItem('userInfo'),
          },
        })
      },
    }),
    {
      name: 'auth-store', // key lưu vào localStorage
      partialize: state => ({
        token: state.token,
        userInfo: state.userInfo,
        permissions: state.permissions,
        isAuthenticated: state.isAuthenticated,
      }),
    }
  )
)
