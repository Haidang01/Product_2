import { create } from 'zustand'

interface LoadingState {
  isLoading: boolean
  message?: string
  size?: number
  
  // Actions
  showLoading: (message?: string, size?: number) => void
  hideLoading: () => void
  setLoading: (loading: boolean, message?: string, size?: number) => void
}

/**
 * 🎯 GLOBAL LOADING STORE - Quản lý loading state toàn app
 * 
 * @example
 * // Hiển thị loading
 * useLoadingStore.getState().showLoading('Đang tải dữ liệu...')
 * 
 * // Ẩn loading  
 * useLoadingStore.getState().hideLoading()
 * 
 * // Trong component
 * const { isLoading, showLoading, hideLoading } = useLoadingStore()
 */
export const useLoadingStore = create<LoadingState>((set) => ({
  isLoading: false,
  message: undefined,
  size: 60,

  showLoading: (message?: string, size = 60) =>
    set({
      isLoading: true,
      message,
      size,
    }),

  hideLoading: () =>
    set({
      isLoading: false,
      message: undefined,
    }),

  setLoading: (loading: boolean, message?: string, size = 60) =>
    set({
      isLoading: loading,
      message: loading ? message : undefined,
      size: loading ? size : 60,
    }),
}))

/**
 * 🎯 HELPER FUNCTIONS - Dùng ngoài React component
 */
export const globalLoading = {
  show: (message?: string, size?: number) => {
    useLoadingStore.getState().showLoading(message, size)
  },
  
  hide: () => {
    useLoadingStore.getState().hideLoading()
  },
  
  set: (loading: boolean, message?: string, size?: number) => {
    useLoadingStore.getState().setLoading(loading, message, size)
  },
}