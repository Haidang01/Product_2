/**
 * React Query Keys Constants
 * Centralized query keys để đồng bộ hóa và tránh typo
 */

export const QUERY_KEYS = {
  // Base Service Query Keys
  BASE_SERVICE: {
    SEARCH: 'base-service-search',
    DETAIL: 'base-service-detail',
    CONTROL: 'base-service-control',
    UPSERT: 'base-service-upsert',
    DELETE: 'base-service-delete',
    DOWNLOAD_TEMPLATE: 'base-service-download-template',
    UPLOAD_FILE: 'base-service-upload-file',
  },

  // Specific Service Query Keys (nếu cần)
  SALE_ORDER: {
    SEARCH: 'sale-order-search',
    DETAIL: 'sale-order-detail',
  },

  // Common Query Keys
  TABLE_CONFIG: 'table-config',
  PERMISSIONS: 'permissions',
} as const

/**
 * Helper functions để tạo query keys với parameters
 */
export const createQueryKey = {
  baseServiceSearch: (screenCode: string) => [
    QUERY_KEYS.BASE_SERVICE.SEARCH,
    screenCode,
  ],
  baseServiceDetail: (screenCode: string, id: string) => [
    QUERY_KEYS.BASE_SERVICE.DETAIL,
    screenCode,
    id,
  ],
  baseServiceControl: (screenCode: string) => [
    QUERY_KEYS.BASE_SERVICE.CONTROL,
    screenCode,
  ],
  tableConfig: (screenCode: string) => [QUERY_KEYS.TABLE_CONFIG, screenCode],
} as const
