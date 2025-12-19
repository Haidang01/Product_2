import { QUERY_STALE_TIME } from '@/shared/constants'

/**
 * Create standardized query keys for React Query
 * @param entityName - The entity name (e.g., 'product', 'user')
 * @returns Object with standardized query key factories
 */
export const createQueryKeys = (entityName: string) => ({
  all: [entityName] as const,
  control: () => [...createQueryKeys(entityName).all, 'control'] as const,
  searches: () => [...createQueryKeys(entityName).all, 'search'] as const,
  search: (
    criteria: Record<string, any>,
    pageIndex: number,
    pageSize: number
  ) =>
    [
      ...createQueryKeys(entityName).searches(),
      { criteria, pageIndex, pageSize },
    ] as const,
  details: () => [...createQueryKeys(entityName).all, 'detail'] as const,
  detail: (id: string) =>
    [...createQueryKeys(entityName).details(), id] as const,
  lists: () => [...createQueryKeys(entityName).all, 'list'] as const,
  list: (type?: string) =>
    [...createQueryKeys(entityName).lists(), type] as const,
})

/**
 * Get default React Query options
 * @param staleTime - Custom stale time (optional)
 * @returns Default query options
 */
export const getDefaultQueryOptions = (staleTime?: number) => ({
  staleTime: staleTime || QUERY_STALE_TIME.MEDIUM,
  retry: 3,
  retryDelay: (attemptIndex: number) =>
    Math.min(1000 * 2 ** attemptIndex, 30000),
})

/**
 * Get default mutation options
 * @returns Default mutation options
 */
export const getDefaultMutationOptions = () => ({
  retry: 1,
  retryDelay: 1000,
})

/**
 * Helper to create optimistic update function
 * @param queryKey - The query key to update
 * @param updateFn - Function to update the cache
 */
// export const createOptimisticUpdate = <T>(
//   queryKey: readonly unknown[],
//   updateFn: (oldData: T) => T
// ) => {
//   return {
//     onMutate: async (variables: any) => {
//       // Implementation will be provided by the mutation hook
//       return { previousData: null, variables }
//     },
//     onError: (err: any, variables: any, context: any) => {
//       // Rollback logic will be handled by individual hooks
//       console.error('Mutation failed, rolling back...', err)
//     },
//     onSettled: () => {
//       // Refetch queries to ensure data consistency
//     }
//   }
// }

/**
 * Generate cache invalidation patterns
 * @param entityName - The entity name
 * @returns Object with invalidation helpers
 */
export const createCacheInvalidation = (entityName: string) => {
  const queryKeys = createQueryKeys(entityName)

  return {
    invalidateAll: (queryClient: any) =>
      queryClient.invalidateQueries({ queryKey: queryKeys.all }),

    invalidateSearches: (queryClient: any) =>
      queryClient.invalidateQueries({ queryKey: queryKeys.searches() }),

    invalidateDetails: (queryClient: any) =>
      queryClient.invalidateQueries({ queryKey: queryKeys.details() }),

    invalidateDetail: (queryClient: any, id: string) =>
      queryClient.invalidateQueries({ queryKey: queryKeys.detail(id) }),

    removeDetail: (queryClient: any, id: string) =>
      queryClient.removeQueries({ queryKey: queryKeys.detail(id) }),
  }
}
