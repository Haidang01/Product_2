import { QueryClient, DefaultOptions } from '@tanstack/react-query'
import { AxiosError } from 'axios'

// Cache configuration based on environment
const isDevelopment = import.meta.env.MODE === 'development'

/**
 * Configure stale times based on data type
 */
export const staleTimes = {
  // Static/reference data rarely changes
  static: 24 * 60 * 60 * 1000, // 24 hours

  // Semi-static data changes occasionally
  reference: 60 * 60 * 1000, // 1 hour

  // Dynamic data changes frequently
  dynamic: 5 * 60 * 1000, // 5 minutes

  // Real-time data needs frequent updates
  realtime: 30 * 1000, // 30 seconds
}

/**
 * Enhanced query client configuration with optimized caching strategy
 */
const queryConfig: DefaultOptions = {
  queries: {
    staleTime: staleTimes.dynamic,
    gcTime: staleTimes.dynamic * 2, // Double the stale time for garbage collection

    // Intelligent retry strategy
    retry: (failureCount, error: unknown) => {
      console.log("error", error);
      
      if (error instanceof AxiosError) {
        // Don't retry client errors (4xx) - including 403
        if (
          error.response &&
          error.response.status >= 400 &&
          error.response.status < 500
        ) {
          return false
        }

        // Don't retry network errors after 2 attempts
        if (!error.response && failureCount >= 2) {
          return false
        }
      }
      // Limit retries based on environment
      return isDevelopment ? failureCount < 1 : failureCount < 3
    },

    // Enable selective refetching
    refetchOnWindowFocus: !isDevelopment, // Disable in development for convenience
    refetchOnReconnect: true,
    refetchOnMount: true,

    // Add retry delay with exponential backoff
    retryDelay: attemptIndex => Math.min(1000 * 2 ** attemptIndex, 30000),
  },
  mutations: {
    // Don't retry mutations by default
    retry: false,

    // Shorter timeout for mutations
    networkMode: 'always',
  },
}

// Create and export the query client
export const queryClient = new QueryClient({
  defaultOptions: queryConfig,
})

/**
 * Type-safe query keys factory with structured naming
 * Helps maintain consistent cache invalidation patterns
 */
export const queryKeys = {
  // Auth
  auth: {
    user: () => ['auth', 'user'] as const,
    permissions: () => ['auth', 'permissions'] as const,
    session: () => ['auth', 'session'] as const,
    profile: (userId: string) => ['auth', 'profile', userId] as const,
  },

  // Master data with improved type safety
  master: {
    products: (filters?: Record<string, unknown>) =>
      ['master', 'products', filters] as const,
    product: (id: string) => ['master', 'product', id] as const,
    categories: () => ['master', 'categories'] as const,
    suppliers: () => ['master', 'suppliers'] as const,
    all: () => ['master'] as const, // For invalidating all master data
  },

  // Inventory with better structured keys
  inventory: {
    stock: (filters?: Record<string, unknown>) =>
      ['inventory', 'stock', filters] as const,
    movements: (filters?: Record<string, unknown>) =>
      ['inventory', 'movements', filters] as const,
    product: (productId: string) =>
      ['inventory', 'product', productId] as const,
    all: () => ['inventory'] as const, // For invalidating all inventory data
  },

  // Sales with enhanced filtering
  sales: {
    orders: (filters?: Record<string, unknown>) =>
      ['sales', 'orders', filters] as const,
    order: (id: string) => ['sales', 'order', id] as const,
    customer: (customerId: string) =>
      ['sales', 'customer', customerId] as const,
    statistics: (period: string) => ['sales', 'statistics', period] as const,
    all: () => ['sales'] as const, // For invalidating all sales data
  },

  // System configuration
  system: {
    configs: (section?: string) => ['system', 'configs', section] as const,
    users: (filters?: Record<string, unknown>) =>
      ['system', 'users', filters] as const,
    logs: (date?: string) => ['system', 'logs', date] as const,
    health: () => ['system', 'health'] as const,
    all: () => ['system'] as const, // For invalidating all system data
  },

  // Global invalidation
  all: () => ['all'] as const,
} as const

/**
 * Helper functions for cache management
 */
export const cacheUtils = {
  // Prefetch common data that will likely be needed soon
  prefetchCommonData: async () => {
    await Promise.all([
      queryClient.prefetchQuery({
        queryKey: queryKeys.master.categories(),
        queryFn: () =>
          import('../axios/apiClient').then(m =>
            m.apiMethods.get('/categories')
          ),
      }),
      queryClient.prefetchQuery({
        queryKey: queryKeys.system.configs(),
        queryFn: () =>
          import('../axios/apiClient').then(m => m.apiMethods.get('/configs')),
      }),
    ])
  },

  // Clear all cache data (useful for logout)
  clearCache: () => {
    queryClient.clear()
  },

  // Invalidate specific sections
  invalidateSection: (section: keyof typeof queryKeys) => {
    const sectionKey = queryKeys[section]
    if (typeof sectionKey === 'function') {
      // For the global 'all' key
      queryClient.invalidateQueries({ queryKey: sectionKey() })
    } else if ('all' in sectionKey && typeof sectionKey.all === 'function') {
      queryClient.invalidateQueries({ queryKey: sectionKey.all() })
    } else {
      throw new Error(
        `Section "${section}" does not support invalidation via 'all' key.`
      )
    }
  },
}
