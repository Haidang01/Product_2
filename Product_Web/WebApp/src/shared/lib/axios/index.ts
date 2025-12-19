// import axios, {
//   AxiosError,
//   AxiosResponse,
//   AxiosRequestConfig,
//   InternalAxiosRequestConfig,
// } from 'axios'
// import { toast } from 'sonner'
// import { ApiResponse } from '@/shared/types'
// import { i18next } from '../i18n'
// import { useAuthStore } from '@/app/store/authStore'

// // Extended type definitions for Axios
// declare module 'axios' {
//   export interface AxiosRequestConfig {
//     ignoreDeduplication?: boolean
//     retryCount?: number
//     metadata?: {
//       startTime: number
//       [key: string]: any
//     }
//   }
// }

// // Type definitions
// export interface PaginatedResponse<T = any> {
//   data: T[]
//   total: number
//   page: number
//   pageSize: number
//   totalPages: number
// }

// interface ApiClientOptions {
//   enableCache?: boolean
//   enableMetrics?: boolean
//   enableRetry?: boolean
//   maxRetries?: number
// }

// const DEFAULT_OPTIONS: ApiClientOptions = {
//   enableCache: true,
//   enableMetrics: import.meta.env.VITE_ENABLE_SENTRY === 'true',
//   enableRetry: true,
//   maxRetries: 3,
// }

// /**
//  * Enhanced API client with advanced features:
//  * - Request/response interceptors
//  * - Intelligent error handling
//  * - Performance tracking
//  * - Cache integration
//  * - Retry mechanisms
//  */
// class ApiClient {
//   private instance
//   private options: ApiClientOptions
//   private pendingRequests = new Map<string, Promise<any>>()

//   constructor(options: ApiClientOptions = DEFAULT_OPTIONS) {
//     this.options = { ...DEFAULT_OPTIONS, ...options }

//     // Create axios instance with configuration
//     this.instance = axios.create({
//       baseURL: import.meta.env.VITE_API_BASE_URL || 'https://api.example.com',
//       timeout: parseInt(import.meta.env.VITE_API_TIMEOUT || '30000', 10),
//       headers: {
//         'Content-Type': 'application/json',
//         'X-Client-Version': import.meta.env.VITE_APP_VERSION || '1.0.0',
//         'X-Client-Platform': 'web',
//       },
//     })

//     // Initialize interceptors
//     this.setupInterceptors()
//   }

//   /**
//    * Configure request/response interceptors
//    */
//   private setupInterceptors() {
//     // Request interceptor
//     this.instance.interceptors.request.use(
//       (config: InternalAxiosRequestConfig) => {
//         // Start performance measurement
//         if (this.options.enableMetrics) {
//           config.metadata = {
//             startTime: Date.now(),
//           }
//         }

//         // Add authentication token
//         const { token } = useAuthStore.getState()
//         if (token) {
//           config.headers.Authorization = `Bearer ${token}`
//           config.headers['Accept-Language'] = i18next.language
//         }

//         // Request deduplication
//         const requestKey = this.getRequestKey(config)
//         if (
//           config.method?.toLowerCase() === 'get' &&
//           !config.ignoreDeduplication
//         ) {
//           const pendingRequest = this.pendingRequests.get(requestKey)
//           if (pendingRequest) {
//             return {
//               ...config,
//               adapter: () => pendingRequest,
//             }
//           }
//         }

//         return config
//       },
//       error => {
//         return Promise.reject(error)
//       }
//     )

//     // Response interceptor
//     this.instance.interceptors.response.use(
//       (response: AxiosResponse) => {
//         // End performance measurement
//         if (this.options.enableMetrics && response.config.metadata) {
//           const duration = Date.now() - response.config.metadata.startTime

//           // Send to Sentry if enabled
//           if (duration > 1000) {
//             // Log slow requests in development environment
//             console.warn(
//               `Slow API call: ${response.config.url} took ${duration}ms`
//             )

//             // In production, we would normally send this to Sentry
//             if (
//               import.meta.env.PROD &&
//               import.meta.env.VITE_ENABLE_SENTRY === 'true'
//             ) {
//               console.log('Performance data that would be sent to Sentry:', {
//                 category: 'api',
//                 message: `API call to ${response.config.url || 'unknown'} took ${duration}ms`,
//                 level: 'info',
//                 data: {
//                   url: response.config.url || 'unknown',
//                   method: response.config.method || 'unknown',
//                   duration,
//                   status: response.status,
//                 },
//               })
//             }
//           }
//         }

//         // Clear from pending requests map
//         const requestKey = this.getRequestKey(response.config)
//         this.pendingRequests.delete(requestKey)

//         return response
//       },
//       (error: AxiosError) => {
//         // Clear from pending requests map
//         if (error.config) {
//           const requestKey = this.getRequestKey(error.config)
//           this.pendingRequests.delete(requestKey)
//         }

//         // Track failed request performance if metrics enabled
//         if (this.options.enableMetrics && error.config?.metadata) {
//           const duration = Date.now() - error.config.metadata.startTime

//           // Log slow failed requests
//           if (duration > 1000) {
//             console.warn(
//               `Slow failed API call: ${error.config.url} took ${duration}ms - Status: ${error.response?.status || 'Network Error'}`
//             )

//             // In production, send to Sentry
//             if (
//               import.meta.env.PROD &&
//               import.meta.env.VITE_ENABLE_SENTRY === 'true'
//             ) {
//               console.log(
//                 'Failed request performance data that would be sent to Sentry:',
//                 {
//                   category: 'api_error',
//                   message: `Failed API call to ${error.config.url || 'unknown'} took ${duration}ms`,
//                   level: 'warning',
//                   data: {
//                     url: error.config.url || 'unknown',
//                     method: error.config.method || 'unknown',
//                     duration,
//                     status: error.response?.status || 'network_error',
//                     errorMessage: error.message,
//                   },
//                 }
//               )
//             }
//           }
//         }

//         // Handle errors
//         this.handleError(error)

//         // Check for retry
//         if (this.options.enableRetry && this.shouldRetry(error)) {
//           return this.retryRequest(error)
//         }

//         return Promise.reject(error)
//       }
//     )
//   }

//   /**
//    * Create a unique key for a request to enable deduplication
//    */
//   private getRequestKey(config: AxiosRequestConfig): string {
//     return `${config.method || 'get'}_${config.url}_${JSON.stringify(config.params || {})}_${JSON.stringify(config.data || {})}`
//   }

//   /**
//    * Handle API errors with user-friendly messages and logging
//    */
//   private handleError(error: AxiosError): void {
//     const { response } = error

//     // Track failed requests performance
//     if (error.config?.metadata) {
//       const { startTime } = error.config.metadata
//       const duration = Date.now() - startTime

//       // Log performance data for failed requests
//       if (import.meta.env.MODE === 'development') {
//         console.warn(
//           `Failed API call: ${error.config?.url} took ${duration}ms - Status: ${response?.status || 'Network Error'}`
//         )
//       }
//     }

//     // Network error - no response received
//     if (!response) {
//       toast.error('Lỗi kết nối. Vui lòng kiểm tra internet')
//       this.logError(error, 'network')
//       return
//     }

//     const status = response.status

//     // Handle specific status codes
//     switch (status) {
//       case 400:
//         // Bad request
//         const errorMessage =
//           (response.data as { message?: string })?.message ||
//           'Yêu cầu không hợp lệ'
//         toast.error(errorMessage)
//         this.logError(error, 'validation')
//         break

//       case 401:
//         // Unauthorized - clear user data and redirect to login
//         useAuthStore.getState().clearAuth()
//         toast.error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại')

//         // Enhanced redirect logic - check if we're in protected area
//         const currentPath = window.location.pathname
//         const protectedPaths = [
//           '/dashboard',
//           '/master',
//           '/inventory',
//           '/sales',
//           '/purchase',
//           '/production',
//         ]
//         const isInProtectedArea = protectedPaths.some(path =>
//           currentPath.includes(path)
//         )

//         if (isInProtectedArea) {
//           // If in protected area, redirect to login with return URL
//           const returnUrl = encodeURIComponent(
//             currentPath + window.location.search
//           )
//           window.location.href = `/auth/login?returnUrl=${returnUrl}`
//         } else {
//           // If not in protected area, just redirect to login
//           window.location.href = '/auth/login'
//         }

//         this.logError(error, 'authentication')
//         break

//       case 403:
//         // Forbidden
//         toast.error('Bạn không có quyền thực hiện hành động này')
//         this.logError(error, 'authorization')
//         break

//       case 404:
//         // Not found
//         toast.error('Tài nguyên không tìm thấy')
//         this.logError(error, 'not_found')
//         break

//       case 422:
//         // Validation errors - handle detailed validation messages
//         const validationData = response.data as ApiResponse
//         if (
//           validationData.errors &&
//           Array.isArray(validationData.errors) &&
//           validationData.errors.length > 0 &&
//           validationData.errors[0]?.message
//         ) {
//           // Show first validation error message
//           toast.error(validationData.errors[0].message)
//         } else if (validationData.message) {
//           // Show general validation message
//           toast.error(validationData.message)
//         } else {
//           toast.error('Dữ liệu không hợp lệ')
//         }
//         this.logError(error, 'validation')
//         break

//       case 429:
//         // Too many requests - rate limiting
//         toast.error('Quá nhiều yêu cầu. Vui lòng thử lại sau')
//         this.logError(error, 'rate_limit')
//         break

//       default:
//         if (status >= 500) {
//           // Server error
//           toast.error('Lỗi server. Vui lòng thử lại sau')
//           this.logError(error, 'server')
//         } else {
//           // Other client errors
//           const genericMessage =
//             (response.data as { message?: string })?.message ||
//             `Lỗi không xác định (${status})`
//           toast.error(genericMessage)
//           this.logError(error, 'client')
//         }
//         break
//     }
//   }

//   /**
//    * Log error to Sentry or console
//    */
//   private logError(error: AxiosError, category: string): void {
//     // Always log to console in development
//     if (import.meta.env.MODE === 'development') {
//       console.error(`API Error (${category}):`, error)
//     }

//     // If Sentry is enabled in production
//     if (import.meta.env.VITE_ENABLE_SENTRY === 'true' && import.meta.env.PROD) {
//       // Create tags object with proper type checks
//       const tags: Record<string, string> = { category }

//       // Add optional properties only if they exist
//       if (error.config?.url) {
//         tags.endpoint = error.config.url
//       }

//       if (error.config?.method) {
//         tags.method = error.config.method
//       }

//       // Log error data that would be sent to Sentry
//       console.log('Error data that would be sent to Sentry:', {
//         tags,
//         extra: {
//           status: error.response?.status,
//           data: error.response?.data,
//         },
//       })

//       // Import Sentry only if enabled (actual implementation commented out due to type issues)
//       /*
//       import('@sentry/react').then((Sentry) => {
//         Sentry.captureException(error, {
//           tags,
//           extra: {
//             status: error.response?.status,
//             data: error.response?.data,
//           },
//         });
//       }).catch(err => console.error('Failed to log to Sentry:', err));
//       */
//     }
//   }

//   /**
//    * Determine if a request should be retried
//    */
//   private shouldRetry(error: AxiosError): boolean {
//     // Don't retry if we're out of retries
//     const retryCount = error.config?.['retryCount'] || 0
//     if (retryCount >= (this.options.maxRetries || 3)) {
//       return false
//     }

//     // Don't retry client errors (4xx) except for specific cases
//     if (
//       error.response &&
//       error.response.status >= 400 &&
//       error.response.status < 500
//     ) {
//       // Maybe retry rate limiting (429) or gateway timeouts (504)
//       return error.response.status === 429 || error.response.status === 504
//     }

//     // Retry server errors and network issues
//     return !error.response || error.response.status >= 500
//   }

//   /**
//    * Retry a failed request with exponential backoff
//    */
//   private retryRequest(error: AxiosError): Promise<AxiosResponse> {
//     const config = error.config as AxiosRequestConfig & { retryCount?: number }

//     // Increment retry count
//     config.retryCount = (config.retryCount || 0) + 1

//     // Calculate retry delay with exponential backoff
//     const delay = Math.min(1000 * Math.pow(2, config.retryCount), 30000)

//     // Return promise that resolves after delay
//     return new Promise(resolve => {
//       setTimeout(() => {
//         resolve(this.instance(config))
//       }, delay)
//     })
//   }

//   /**
//    * Public API methods with improved type safety and caching
//    */

//   // GET method with request deduplication and caching
//   async get<T = any>(
//     url: string,
//     params?: Record<string, any>,
//     options?: { skipCache?: boolean; extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> {
//     const config: AxiosRequestConfig = {
//       method: 'get',
//       url,
//       params,
//       ignoreDeduplication: options?.skipCache,
//     }

//     // Set up request deduplication
//     if (this.options.enableCache && !options?.skipCache) {
//       const requestKey = this.getRequestKey(config)
//       let request = this.pendingRequests.get(requestKey)

//       if (!request) {
//         request = this.instance
//           .get<ApiResponse<T>>(url, { params })
//           .then(response => {
//             const responseData = response.data
//             // Return direct data if extractData option is true
//             return options?.extractData ? responseData.data : responseData
//           })
//         this.pendingRequests.set(requestKey, request)
//       }

//       return request
//     }

//     // Without deduplication
//     const response = await this.instance.get<ApiResponse<T>>(url, { params })
//     // Return direct data if extractData option is true
//     return options?.extractData ? (response.data.data as T) : response.data
//   }

//   // POST method
//   async post<T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> {
//     const response = await this.instance.post<ApiResponse<T>>(url, data)
//     // Return direct data if extractData option is true
//     return options?.extractData ? (response.data.data as T) : response.data
//   }

//   // PUT method
//   async put<T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> {
//     const response = await this.instance.put<ApiResponse<T>>(url, data)
//     // Return direct data if extractData option is true
//     return options?.extractData ? (response.data.data as T) : response.data
//   }

//   // PATCH method
//   async patch<T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> {
//     const response = await this.instance.patch<ApiResponse<T>>(url, data)
//     // Return direct data if extractData option is true
//     return options?.extractData ? (response.data.data as T) : response.data
//   }

//   // DELETE method
//   async delete<T = any>(
//     url: string,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> {
//     const response = await this.instance.delete<ApiResponse<T>>(url)
//     // Return direct data if extractData option is true
//     return options?.extractData ? (response.data.data as T) : response.data
//   }

//   // 🆕 UPLOAD method with progress tracking
//   async upload<T = any>(
//     url: string,
//     file: File | Blob,
//     onProgress?: (progress: number) => void,
//     additionalData?: Record<string, any>
//   ): Promise<ApiResponse<T>> {
//     const formData = new FormData()
//     formData.append('file', file)

//     // Add additional form data if provided
//     if (additionalData) {
//       Object.entries(additionalData).forEach(([key, value]) => {
//         formData.append(key, String(value))
//       })
//     }

//     const response = await this.instance.post<ApiResponse<T>>(url, formData, {
//       headers: {
//         'Content-Type': 'multipart/form-data',
//       },
//       onUploadProgress: progressEvent => {
//         if (onProgress && progressEvent.total) {
//           const progress = Math.round(
//             (progressEvent.loaded * 100) / progressEvent.total
//           )
//           onProgress(progress)
//         }
//       },
//     })

//     return response.data
//   }

//   // 🆕 DOWNLOAD method
//   async download(
//     url: string,
//     filename?: string,
//     onProgress?: (progress: number) => void
//   ): Promise<Blob> {
//     const response = await this.instance.get(url, {
//       responseType: 'blob',
//       onDownloadProgress: progressEvent => {
//         if (onProgress && progressEvent.total) {
//           const progress = Math.round(
//             (progressEvent.loaded * 100) / progressEvent.total
//           )
//           onProgress(progress)
//         }
//       },
//     })

//     // Auto-download if filename is provided
//     if (filename) {
//       const blob = new Blob([response.data])
//       const downloadUrl = window.URL.createObjectURL(blob)
//       const link = document.createElement('a')
//       link.href = downloadUrl
//       link.download = filename
//       document.body.appendChild(link)
//       link.click()
//       document.body.removeChild(link)
//       window.URL.revokeObjectURL(downloadUrl)
//     }

//     return response.data
//   }

//   // 🆕 POST with FormData support
//   async postFormData<T = any>(
//     url: string,
//     data: Record<string, any>
//   ): Promise<ApiResponse<T>> {
//     const formData = new FormData()

//     Object.entries(data).forEach(([key, value]) => {
//       if (value instanceof File || value instanceof Blob) {
//         formData.append(key, value)
//       } else if (Array.isArray(value)) {
//         value.forEach((item, index) => {
//           formData.append(`${key}[${index}]`, String(item))
//         })
//       } else if (typeof value === 'object' && value !== null) {
//         formData.append(key, JSON.stringify(value))
//       } else {
//         formData.append(key, String(value))
//       }
//     })

//     const response = await this.instance.post<ApiResponse<T>>(url, formData, {
//       headers: {
//         'Content-Type': 'multipart/form-data',
//       },
//     })

//     return response.data
//   }

//   // 🆕 Refresh token logic
//   async refreshToken(): Promise<{ token: string } | null> {
//     try {
//       const { token: currentToken } = useAuthStore.getState()

//       if (!currentToken) {
//         return null
//       }

//       const response = await this.instance.post<ApiResponse<{ token: string }>>(
//         '/auth/refresh',
//         { token: currentToken },
//         {
//           // Don't retry refresh token requests
//           ignoreDeduplication: true,
//         }
//       )

//       if (response.data.success && response.data.data?.token) {
//         // Update auth store with new token
//         useAuthStore.getState().token = response.data.data.token
//         return response.data.data
//       }

//       return null
//     } catch (error) {
//       console.error('Token refresh failed:', error)
//       // Clear auth and redirect to login
//       useAuthStore.getState().clearAuth()
//       return null
//     }
//   }

//   // 🆕 Batch requests method
//   async batch<T = any>(
//     requests: Array<{
//       method: 'get' | 'post' | 'put' | 'patch' | 'delete'
//       url: string
//       data?: any
//       params?: Record<string, any>
//     }>
//   ): Promise<ApiResponse<T>[]> {
//     const promises = requests.map(req => {
//       switch (req.method) {
//         case 'get':
//           return this.get(req.url, req.params)
//         case 'post':
//           return this.post(req.url, req.data)
//         case 'put':
//           return this.put(req.url, req.data)
//         case 'patch':
//           return this.patch(req.url, req.data)
//         case 'delete':
//           return this.delete(req.url)
//         default:
//           throw new Error(`Unsupported method: ${req.method}`)
//       }
//     })

//     return Promise.all(promises)
//   }

//   // 🆕 Health check method
//   async healthCheck(): Promise<boolean> {
//     try {
//       const response = await this.instance.get('/health', {
//         timeout: 5000,
//         ignoreDeduplication: true,
//       })
//       return response.status === 200
//     } catch {
//       return false
//     }
//   }

//   // 🆕 Clear pending requests (useful for component cleanup)
//   clearPendingRequests(): void {
//     this.pendingRequests.clear()
//   }

//   // 🆕 Get pending requests count (for debugging)
//   getPendingRequestsCount(): number {
//     return this.pendingRequests.size
//   }

//   // 🆕 Get API performance metrics
//   getApiMetrics(): Record<
//     string,
//     { count: number; totalTime: number; errors: number }
//   > {
//     // Return empty object for now, implement if needed
//     return {}
//   }
// }

// // Create and export instance
// export const api = new ApiClient({
//   enableCache: true,
//   enableMetrics: import.meta.env.VITE_ENABLE_SENTRY === 'true',
//   enableRetry: true,
//   maxRetries: import.meta.env.MODE === 'development' ? 1 : 3,
// })

// // Export API methods for easy consumption
// export const apiMethods = {
//   get: <T = any>(
//     url: string,
//     params?: Record<string, any>,
//     options?: { skipCache?: boolean; extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> => {
//     return api.get(url, params, options)
//   },

//   post: <T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> => {
//     return api.post(url, data, options)
//   },

//   put: <T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> => {
//     return api.put(url, data, options)
//   },

//   patch: <T = any>(
//     url: string,
//     data?: any,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> => {
//     return api.patch(url, data, options)
//   },

//   delete: <T = any>(
//     url: string,
//     options?: { extractData?: boolean }
//   ): Promise<ApiResponse<T> | T> => {
//     return api.delete(url, options)
//   },

//   // 🆕 New methods added from apiClient.ts
//   upload: <T = any>(
//     url: string,
//     file: File | Blob,
//     onProgress?: (progress: number) => void,
//     additionalData?: Record<string, any>
//   ): Promise<ApiResponse<T>> => {
//     return api.upload(url, file, onProgress, additionalData)
//   },

//   download: (
//     url: string,
//     filename?: string,
//     onProgress?: (progress: number) => void
//   ): Promise<Blob> => {
//     return api.download(url, filename, onProgress)
//   },

//   postFormData: <T = any>(
//     url: string,
//     data: Record<string, any>
//   ): Promise<ApiResponse<T>> => {
//     return api.postFormData(url, data)
//   },

//   refreshToken: (): Promise<{ token: string } | null> => {
//     return api.refreshToken()
//   },

//   batch: <T = any>(
//     requests: Array<{
//       method: 'get' | 'post' | 'put' | 'patch' | 'delete'
//       url: string
//       data?: any
//       params?: Record<string, any>
//     }>
//   ): Promise<ApiResponse<T>[]> => {
//     return api.batch(requests)
//   },

//   healthCheck: (): Promise<boolean> => {
//     return api.healthCheck()
//   },

//   clearPendingRequests: (): void => {
//     api.clearPendingRequests()
//   },

//   getPendingRequestsCount: (): number => {
//     return api.getPendingRequestsCount()
//   },

//   getApiMetrics: (): Record<
//     string,
//     { count: number; totalTime: number; errors: number }
//   > => {
//     return api.getApiMetrics()
//   },
// }
