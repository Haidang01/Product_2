import { useState, useMemo, useCallback } from 'react';

interface PaginationConfig {
  initialPage?: number;
  initialPageSize?: number;
  totalItems?: number;
}

interface PaginationState {
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  offset: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

interface PaginationActions {
  setPage: (page: number) => void;
  setPageSize: (pageSize: number) => void;
  setTotalItems: (total: number) => void;
  nextPage: () => void;
  previousPage: () => void;
  firstPage: () => void;
  lastPage: () => void;
  reset: () => void;
}

/**
 * Custom hook for pagination logic
 */
export function usePagination(config: PaginationConfig = {}): PaginationState & PaginationActions {
  const {
    initialPage = 0,
    initialPageSize = 10,
    totalItems: initialTotalItems = 0,
  } = config;

  const [page, setPageState] = useState(initialPage);
  const [pageSize, setPageSizeState] = useState(initialPageSize);
  const [totalItems, setTotalItemsState] = useState(initialTotalItems);

  // Computed values
  const paginationState = useMemo((): PaginationState => {
    const totalPages = Math.ceil(totalItems / pageSize);
    const offset = page * pageSize;
    const hasNextPage = page < totalPages - 1;
    const hasPreviousPage = page > 0;

    return {
      page,
      pageSize,
      totalItems,
      totalPages,
      offset,
      hasNextPage,
      hasPreviousPage,
    };
  }, [page, pageSize, totalItems]);

  // Actions
  const setPage = useCallback((newPage: number) => {
    const totalPages = Math.ceil(totalItems / pageSize);
    const validPage = Math.max(0, Math.min(newPage, totalPages - 1));
    setPageState(validPage);
  }, [totalItems, pageSize]);

  const setPageSize = useCallback((newPageSize: number) => {
    setPageSizeState(newPageSize);
    // Reset to first page when page size changes
    setPageState(0);
  }, []);

  const setTotalItems = useCallback((total: number) => {
    setTotalItemsState(total);
    // Adjust current page if it's out of bounds
    const totalPages = Math.ceil(total / pageSize);
    if (page >= totalPages && totalPages > 0) {
      setPageState(totalPages - 1);
    }
  }, [page, pageSize]);

  const nextPage = useCallback(() => {
    setPage(page + 1);
  }, [page, setPage]);

  const previousPage = useCallback(() => {
    setPage(page - 1);
  }, [page, setPage]);

  const firstPage = useCallback(() => {
    setPage(0);
  }, [setPage]);

  const lastPage = useCallback(() => {
    const totalPages = Math.ceil(totalItems / pageSize);
    setPage(Math.max(0, totalPages - 1));
  }, [totalItems, pageSize, setPage]);

  const reset = useCallback(() => {
    setPageState(initialPage);
    setPageSizeState(initialPageSize);
    setTotalItemsState(initialTotalItems);
  }, [initialPage, initialPageSize, initialTotalItems]);

  return {
    ...paginationState,
    setPage,
    setPageSize,
    setTotalItems,
    nextPage,
    previousPage,
    firstPage,
    lastPage,
    reset,
  };
}

/**
 * Hook for client-side pagination of an array
 */
export function useClientPagination<T>(
  items: T[],
  config: Omit<PaginationConfig, 'totalItems'> = {}
) {
  const pagination = usePagination({
    ...config,
    totalItems: items.length,
  });

  const paginatedItems = useMemo(() => {
    const start = pagination.offset;
    const end = start + pagination.pageSize;
    return items.slice(start, end);
  }, [items, pagination.offset, pagination.pageSize]);

  // Update total items when items array changes
  useMemo(() => {
    pagination.setTotalItems(items.length);
  }, [items.length, pagination]);

  return {
    ...pagination,
    items: paginatedItems,
    allItems: items,
  };
}
