import { toast } from 'sonner'
import axios, {
  AxiosError,
  AxiosInstance,
  AxiosRequestConfig,
  AxiosResponse,
} from 'axios'
import { i18next } from '../i18n'
import { useAuthStore } from '../../../app/store/authStore'
import { ApiResponse } from '../../types/api'

// Performance tracking
const API_METRICS: Record<
  string,
  { count: number; totalTime: number; errors: number }
> = {}

// Create axios instance with more robust configuration
export const api: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: parseInt(import.meta.env.VITE_API_TIMEOUT || '30000', 10),
  headers: {
    'Content-Type': 'application/json',
    'X-Client-Version': import.meta.env.VITE_APP_VERSION || '1.0.0',
    'X-Client-Platform': 'web',
  },
})

// Request interceptor with performance tracking
api.interceptors.request.use(
  config => {
    // Start performance tracking
    config.metadata = {
      startTime: Date.now(),
      url: config.url,
      method: config.method?.toUpperCase(),
    }

    // Add auth token
    const { token } = useAuthStore.getState()
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }

    // Add language header
    config.headers['Accept-Language'] = i18next.language

    return config
  },
  error => {
    // Track failed requests
    if (error.config?.url) {
      const metricKey = `${error.config.method || 'UNKNOWN'}_${error.config.url}`
      if (!API_METRICS[metricKey]) {
        API_METRICS[metricKey] = { count: 0, totalTime: 0, errors: 0 }
      }
      API_METRICS[metricKey].errors++
    }

    return Promise.reject(error)
  }
)

// Response interceptor with error handling and retry logic
api.interceptors.response.use(
  (response: AxiosResponse) => {
    // Calculate performance metrics
    if (response.config.metadata) {
      const { startTime, url, method } = response.config.metadata
      const duration = Date.now() - startTime

      // Track in metrics
      const metricKey = `${method}_${url}`
      if (!API_METRICS[metricKey]) {
        API_METRICS[metricKey] = { count: 0, totalTime: 0, errors: 0 }
      }
      API_METRICS[metricKey].count++
      API_METRICS[metricKey].totalTime += duration

      // Log slow requests in development
      if (import.meta.env.DEV && duration > 1000) {
        console.warn(`Slow API call: ${method} ${url} took ${duration}ms`)
      }

      // Track in Sentry when enabled
      if (import.meta.env.VITE_ENABLE_SENTRY === 'true' && duration > 3000) {
        // Log slow API calls to console in development
        console.warn(`Slow API call: ${method} ${url} took ${duration}ms`)

        // In production environment, we would use Sentry properly
        // For now, just log to console to avoid TypeScript errors
        if (import.meta.env.PROD) {
          console.warn(
            `Would have sent to Sentry: Slow API call ${method} ${url} (${duration}ms)`
          )
        }
      }
    }

    return response
  },
  async (error: AxiosError) => {
    // Track failed requests
    if (error.config?.metadata) {
      const { startTime, url, method } = error.config.metadata
      // Calculate duration for metrics
      const duration = Date.now() - startTime

      const metricKey = `${method}_${url}`
      if (!API_METRICS[metricKey]) {
        API_METRICS[metricKey] = { count: 0, totalTime: 0, errors: 0 }
      }
      API_METRICS[metricKey].errors++
      API_METRICS[metricKey].totalTime += duration // Add duration to total time for metrics
    }

    // Network error - no response received
    if (!error.response) {
      toast.error('Lỗi kết nối. Vui lòng kiểm tra internet')

      // Track network errors in Sentry
      if (import.meta.env.VITE_ENABLE_SENTRY === 'true') {
        import('@sentry/react')
          .then(({ captureException }) => {
            captureException(error, {
              tags: { type: 'network_error' },
              extra: {
                url: error.config?.url,
                method: error.config?.method,
              },
            })
          })
          .catch(console.error)
      }

      return Promise.reject(error)
    }

    const status = error.response.status

    // Handle 401 Unauthorized - token expiration or invalid
    if (status === 401) {
      const authStore = useAuthStore.getState()

      // Clear auth state
      authStore.clearAuth()
      toast.error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại')

      // Redirect to login with return URL
      const currentPath = window.location.pathname
      const returnUrl = encodeURIComponent(currentPath + window.location.search)
      window.location.href = `/auth/login?returnUrl=${returnUrl}`

      return Promise.reject(error)
    }

    // Bad request
    if (status === 400) {
      const errorMessage =
        (error.response.data as { message?: string })?.message ||
        'Yêu cầu không hợp lệ'
      toast.error(errorMessage)
      return Promise.reject(new Error(errorMessage))
    }

    // Forbidden
    if (status === 403) {
      debugger
      // toast.error('Bạn không có quyền thực hiện hành động này')
      // // Only redirect if it's a navigation request (not data fetching)
      // const currentUrl = window.location.pathname
      
      // // Don't redirect if already on error pages or auth pages
      // if (!currentUrl.startsWith('/auth') && !currentUrl.startsWith('/40') && !currentUrl.startsWith('/50')) {
      //   // Check if this is a critical operation that should redirect
      //   const isCriticalOperation = error.config?.url?.includes('/auth/') || 
      //                              error.config?.method === 'post' || 
      //                              error.config?.method === 'put' || 
      //                              error.config?.method === 'delete'
        
      //   if (isCriticalOperation) {
      //     setTimeout(() => {
      //       window.location.href = '/403'
      //     }, 1000)
      //   }
      // }
      
      // return Promise.reject(error)
    }

    // Not found
    if (status === 404) {
      toast.error('Tài nguyên không tìm thấy')
      return Promise.reject(error)
    }

    // Validation errors
    if (status === 422) {
      const errorData = error.response.data as ApiResponse
      if (
        errorData.errors &&
        Array.isArray(errorData.errors) &&
        errorData.errors.length > 0 &&
        errorData.errors[0]?.message
      ) {
        // Show first validation error
        toast.error(errorData.errors[0].message)
      } else {
        toast.error('Dữ liệu không hợp lệ')
      }
      return Promise.reject(error)
    }

    // Too many requests
    if (status === 429) {
      toast.error('Quá nhiều yêu cầu. Vui lòng thử lại sau')
      return Promise.reject(error)
    }

    // Server error
    if (status >= 500) {
      toast.error('Lỗi server. Vui lòng thử lại sau')

      // Track server errors in Sentry
      if (import.meta.env.VITE_ENABLE_SENTRY === 'true') {
        import('@sentry/react')
          .then(({ captureException }) => {
            captureException(error, {
              tags: { type: 'server_error' },
              extra: {
                status,
                url: error.config?.url,
                method: error.config?.method,
                response: error.response?.data,
              },
            })
          })
          .catch(console.error)
      }

      return Promise.reject(error)
    }

    return Promise.reject(error)
  }
)

// Enhanced API methods with better type safety
export const apiMethods = {
  get: async <T = any>(
    url: string,
    params?: Record<string, any>
  ): Promise<T> => {
    const response = await api.get<ApiResponse<T>>(url, { params })
    return response.data.data as T
  },

  post: async <T = any>(
    url: string,
    data?: any,
    config?: AxiosRequestConfig
  ): Promise<T> => {
    const response = await api.post<ApiResponse<T>>(url, data, config)
    return response.data.data as T
  },

  put: async <T = any>(
    url: string,
    data?: any,
    config?: AxiosRequestConfig
  ): Promise<T> => {
    const response = await api.put<ApiResponse<T>>(url, data, config)
    return response.data as T
  },

  patch: async <T = any>(
    url: string,
    data?: any,
    config?: AxiosRequestConfig
  ): Promise<T> => {
    const response = await api.patch<ApiResponse<T>>(url, data, config)
    return response.data.data as T
  },

  delete: async <T = any>(
    url: string,
    config?: AxiosRequestConfig
  ): Promise<T> => {
    const response = await api.delete<ApiResponse<T>>(url, config)
    return response.data as T
  },

  /**
   * Upload a file to the server
   */
  upload: async <T = any>(
    url: string,
    file: File | Blob,
    onProgress?: (progress: number) => void,
    additionalData?: Record<string, any>
  ): Promise<T> => {
    const formData = new FormData()
    formData.append('file', file)

    if (additionalData) {
      Object.entries(additionalData).forEach(([key, value]) => {
        formData.append(key, String(value))
      })
    }

    const response = await api.post<ApiResponse<T>>(url, formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
      onUploadProgress: onProgress
        ? progressEvent => {
            const progress = Math.round(
              (progressEvent.loaded * 100) / (progressEvent.total || 100)
            )
            onProgress(progress)
          }
        : undefined,
    })

    return response.data.data as T
  },
}

/**
 * Get API performance metrics
 */
export const getApiMetrics = () => {
  return Object.entries(API_METRICS).map(([endpoint, metrics]) => {
    const { count, totalTime, errors } = metrics
    const avgTime = count > 0 ? totalTime / count : 0
    const errorRate = count > 0 ? (errors / count) * 100 : 0

    return {
      endpoint,
      count,
      avgTime,
      errorRate,
      errors,
    }
  })
}

// Add axios instance interface extensions for metadata
declare module 'axios' {
  export interface AxiosRequestConfig {
    metadata?: {
      startTime: number
      [key: string]: any
    }
    _retry?: boolean
  }
}
