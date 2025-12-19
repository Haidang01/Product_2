import {
  useQuery,
  useMutation,
  UseQueryOptions,
  UseMutationOptions,
} from '@tanstack/react-query'
import { AxiosError } from 'axios'
import { toast } from 'sonner'
import { apiMethods } from '../lib/axios/apiClient'
import { useErrorTracking } from './useErrorTracking'

// Type cho API error
interface ApiErrorResponse {
  success: false
  message?: string
  errors?: Array<{ message: string; code?: string; field?: string }>
}

/**
 * Custom hook để fetch data với React Query
 */
export function useApiQuery<TData = unknown>(
  queryKey: string[],
  url: string,
  params?: Record<string, any>,
  options?: Omit<
    UseQueryOptions<TData, AxiosError<ApiErrorResponse>, TData>,
    'queryKey' | 'queryFn'
  >
) {
  const { trackError } = useErrorTracking()

  return useQuery<TData, AxiosError<ApiErrorResponse>>({
    queryKey,
    queryFn: async () => {
      try {
        return await apiMethods.get<TData>(url, params)
      } catch (error) {
        // Log error to Sentry
        if (error instanceof Error) {
          await trackError(error, { queryKey, url, params })
        }
        throw error
      }
    },
    ...options,
  })
}

/**
 * Custom hook để thực hiện mutation (POST, PUT, DELETE) với React Query
 */
export function useApiMutation<TData = unknown, TVariables = unknown>(
  url: string,
  method: 'post' | 'put' | 'patch' | 'delete' = 'post',
  options?: Omit<
    UseMutationOptions<TData, AxiosError<ApiErrorResponse>, TVariables>,
    'mutationFn'
  >
) {
  const { trackError } = useErrorTracking()

  return useMutation<TData, AxiosError<ApiErrorResponse>, TVariables>({
    mutationFn: async variables => {
      try {
        if (method === 'delete') {
          return await apiMethods.delete<TData>(url)
        }

        return await apiMethods[method]<TData>(url, variables)
      } catch (error) {
        // Log error to Sentry
        if (error instanceof Error) {
          await trackError(error, { method, url, variables })
        }
        throw error
      }
    },
    ...options,
    onError: (error, variables, context) => {
      // Default error handling with toast
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.errors?.[0]?.message ||
        'Có lỗi xảy ra. Vui lòng thử lại.'

      // Only show toast if not disabled in options
      if (options?.onError) {
        // @ts-ignore - Ignore TS error as the meta parameter might be optional in some versions
        options.onError(error, variables, context)
      } else {
        toast.error(errorMessage)
      }
    },
  })
}

/**
 * Custom hook để upload file
 */
export function useFileUpload<TData = unknown>(
  url: string,
  options?: Omit<
    UseMutationOptions<
      TData,
      AxiosError<ApiErrorResponse>,
      { file: File; data?: Record<string, any> }
    >,
    'mutationFn'
  >
) {
  const { trackError } = useErrorTracking()

  return useMutation<
    TData,
    AxiosError<ApiErrorResponse>,
    { file: File; data?: Record<string, any> }
  >({
    mutationFn: async ({ file, data }) => {
      try {
        return await apiMethods.upload<TData>(url, file, undefined, data)
      } catch (error) {
        // Log error to Sentry
        if (error instanceof Error) {
          await trackError(error, {
            url,
            fileName: file.name,
            fileSize: file.size,
          })
        }
        throw error
      }
    },
    ...options,
    onError: (
      error: AxiosError<ApiErrorResponse, any>,
      variables: { file: File; data?: Record<string, any> },
      context: unknown
    ) => {
      // Default error handling with toast
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.errors?.[0]?.message ||
        'Upload thất bại. Vui lòng thử lại.'

      // Only show toast if not disabled in options
      if (options?.onError) {
        // @ts-ignore - Ignore TS error as the meta parameter might be optional in some versions
        options.onError(error, variables, context)
      } else {
        toast.error(errorMessage)
      }
    },
  })
}

/**
 * Custom hook để fetch phân trang với React Query
 */
export function usePaginatedQuery<TData = unknown>(
  queryKey: string[],
  url: string,
  params: { page: number; pageSize: number; [key: string]: any },
  options?: Omit<
    UseQueryOptions<
      {
        items: TData[]
        total: number
        page: number
        pageSize: number
        totalPages: number
      },
      AxiosError<ApiErrorResponse>
    >,
    'queryKey' | 'queryFn'
  >
) {
  const { trackError } = useErrorTracking()

  return useQuery<
    {
      items: TData[]
      total: number
      page: number
      pageSize: number
      totalPages: number
    },
    AxiosError<ApiErrorResponse>
  >({
    queryKey,
    queryFn: async () => {
      try {
        return await apiMethods.get(url, params)
      } catch (error) {
        // Log error to Sentry
        if (error instanceof Error) {
          await trackError(error, { queryKey, url, params })
        }
        throw error
      }
    },
    ...options,
  })
}
