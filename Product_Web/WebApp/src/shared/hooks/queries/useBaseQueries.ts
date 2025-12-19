import {
  useQuery,
  useMutation,
  useQueryClient,
  UseQueryOptions,
  UseMutationOptions,
} from '@tanstack/react-query'
import { toast } from 'sonner'

/**
 * Base hook for list queries with search and pagination
 */
export const useListQuery = <TData, TSearchCriteria = any>(
  queryKey: any[],
  queryFn: (
    criteria: TSearchCriteria,
    page: number,
    pageSize: number
  ) => Promise<TData>,
  criteria: TSearchCriteria,
  page: number,
  pageSize: number,
  options?: Omit<UseQueryOptions<TData>, 'queryKey' | 'queryFn'>
) => {
  return useQuery({
    queryKey: [...queryKey, { criteria, page, pageSize }],
    queryFn: () => queryFn(criteria, page, pageSize),
    placeholderData: previousData => previousData,
    staleTime: 5 * 60 * 1000, // 5 minutes
    ...options,
  })
}

/**
 * Base hook for detail queries
 */
export const useDetailQuery = <TData>(
  queryKey: any[],
  queryFn: (id: string) => Promise<TData>,
  id: string | undefined,
  options?: Omit<UseQueryOptions<TData>, 'queryKey' | 'queryFn'>
) => {
  return useQuery({
    queryKey: [...queryKey, id],
    queryFn: () => queryFn(id!),
    enabled: !!id,
    staleTime: 5 * 60 * 1000, // 5 minutes
    ...options,
  })
}

export const useCreateMutation = <TData, TVariables>(
  mutationFn: (data: TVariables) => Promise<TData>,
  queryKeysToInvalidate: any[][],
  options?: Omit<UseMutationOptions<TData, Error, TVariables>, 'mutationFn'>
) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn,
    onSuccess: (data, variables, context) => {
      // Invalidate các query liên quan
      queryKeysToInvalidate.forEach(queryKey => {
        queryClient.invalidateQueries({ queryKey })
      })

      toast.success('Tạo mới thành công')

      options?.onSuccess?.(data, variables, context)
    },
    onError: (error, variables, context) => {
      toast.error('Có lỗi xảy ra khi tạo mới')

      options?.onError?.(error, variables, context)
    },
    ...options,
  })
}

/**
 * Base hook for update mutations
 */
export const useUpdateMutation = <TData, TVariables>(
  mutationFn: (data: TVariables) => Promise<TData>,
  queryKeysToInvalidate: any[][],
  options?: Omit<UseMutationOptions<TData, Error, TVariables>, 'mutationFn'>
) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn,
    onSuccess: (data, variables, context) => {
      // Invalidate các query cần refetch
      queryKeysToInvalidate.forEach(queryKey => {
        queryClient.invalidateQueries({ queryKey })
      })
      toast.success('Cập nhật thành công')

      options?.onSuccess?.(data, variables, context)
    },
    onError: (error, variables, context) => {
      toast.error('Có lỗi xảy ra khi cập nhật')

      options?.onError?.(error, variables, context)
    },
    ...options,
  })
}

/**
 * Base hook for delete mutations
 */
export const useDeleteMutation = <TVariables = string[]>(
  mutationFn: (ids: TVariables) => Promise<any>,
  queryKeysToInvalidate: any[][],
  options?: Omit<UseMutationOptions<any, Error, TVariables>, 'mutationFn'>
) => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn,
    onSuccess: (data, variables, context) => {
      // Invalidate các query cần refetch
      queryKeysToInvalidate.forEach(queryKey => {
        queryClient.invalidateQueries({ queryKey })
      })
      toast.success('Xóa thành công')

      options?.onSuccess?.(data, variables, context)
    },
    onError: (error, variables, context) => {
      toast.error('Có lỗi xảy ra khi xóa')

      options?.onError?.(error, variables, context)
    },
    ...options,
  })
}
