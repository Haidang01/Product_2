/**
 * @file useGlobalLoading.ts
 * @description Hook để theo dõi global loading state của React Query
 * Tự động hiển thị GlobalLoader khi có mutation hoặc query đang chạy
 *
 * @author HD Product Team
 * @version 1.0.0
 */

import { useIsMutating, useIsFetching } from '@tanstack/react-query'

/**
 * Hook để theo dõi global loading state
 * @returns Object chứa loading states và helper functions
 */
export function useGlobalLoading() {
  // Số lượng mutations đang chạy
  const isMutating = useIsMutating()

  // Số lượng queries đang fetch
  const isFetching = useIsFetching()

  // Tổng trạng thái loading
  const isGlobalLoading = isMutating > 0 || isFetching > 0

  return {
    isGlobalLoading,
    isMutating: isMutating > 0,
    isFetching: isFetching > 0,
    mutatingCount: isMutating,
    fetchingCount: isFetching,
  }
}

/**
 * Hook chỉ theo dõi mutations (cho các thao tác CUD)
 * @returns Boolean indicating if any mutations are running
 */
export function useGlobalMutationLoading() {
  const isMutating = useIsMutating()
  return isMutating > 0
}

/**
 * Hook chỉ theo dõi specific query keys
 * @param queryKey - Query key cần theo dõi
 * @returns Boolean indicating if queries with specified key are loading
 */
export function useSpecificQueryLoading(queryKey?: string[]) {
  const isFetching = useIsFetching({ queryKey })
  return isFetching > 0
}

/**
 * Hook theo dõi loading cho specific mutation key
 * @param mutationKey - Mutation key cần theo dõi
 * @returns Boolean indicating if mutations with specified key are running
 */
export function useSpecificMutationLoading(mutationKey?: string[]) {
  const isMutating = useIsMutating({ mutationKey })
  return isMutating > 0
}
