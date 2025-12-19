import { ReactNode } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';

/**
 * Default React Query client options
 */
const defaultOptions = {
  queries: {
    // Cấu hình mặc định cho các queries
    staleTime: 1000 * 60 * 5, // 5 phút cache mặc định
    gcTime: 1000 * 60 * 10, // 10 phút garbage collection
    // NOTE: This QueryProvider is not being used - the app uses queryClient from index.ts
    retry: false, // Disabled since this config is not active
    refetchOnWindowFocus: import.meta.env.PROD, // Tự động refetch khi tab active lại trong production
    refetchOnReconnect: true, // Tự động refetch khi kết nối lại internet
    onError: (error: unknown) => {
      console.error('React Query Error:', error);
    },
  },
  mutations: {
    // Cấu hình mặc định cho mutations
    retry: false, // Không tự động retry mutations
    // Global error handler cho mutations
    onError: (error: unknown) => {
      console.error('React Query Mutation Error:', error);
    },
  },
};

/**
 * React Query client với default options
 */
export const queryClient = new QueryClient({
  defaultOptions,
});

/**
 * Cung cấp React Query context cho ứng dụng
 */
export function QueryProvider({ children }: { children: ReactNode }) {
  return (
    <QueryClientProvider client={queryClient}>
      {children}
      {/* Hiển thị DevTools trong development */}
      {import.meta.env.DEV && <ReactQueryDevtools initialIsOpen={false} />}
    </QueryClientProvider>
  );
}

/**
 * Query keys cho ứng dụng - giúp quản lý cache và invalidation
 */
export const queryKeys = {
  auth: {
    user: ['auth', 'user'],
    permissions: ['auth', 'permissions'],
  },
  masters: {
    departments: ['masters', 'departments'],
    department: (id: string) => ['masters', 'departments', id],
    items: (params?: Record<string, any>) => ['masters', 'items', params],
    item: (id: string) => ['masters', 'items', id],
  },
  dashboard: {
    stats: ['dashboard', 'stats'],
    charts: (period: string) => ['dashboard', 'charts', period],
  },
  // Thêm các nhóm query keys khác ở đây
};

/**
 * Utility để invalidate cache theo mẫu thông minh
 */
export const invalidateQueries = {
  /**
   * Invalidate tất cả queries liên quan đến masters
   */
  allMasters: () => {
    queryClient.invalidateQueries({ queryKey: ['masters'] });
  },

  /**
   * Invalidate một department cụ thể và danh sách departments
   */
  department: (id: string) => {
    queryClient.invalidateQueries({ queryKey: queryKeys.masters.department(id) });
    queryClient.invalidateQueries({ queryKey: queryKeys.masters.departments });
  },

  /**
   * Invalidate một item cụ thể và danh sách items
   */
  item: (id: string) => {
    queryClient.invalidateQueries({ queryKey: queryKeys.masters.item(id) });
    queryClient.invalidateQueries({ queryKey: queryKeys.masters.items() });
  },

  // Thêm các helper functions khác ở đây
};
