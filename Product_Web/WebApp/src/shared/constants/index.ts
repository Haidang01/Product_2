// Export all constants
export * from './app'
export * from './page'
export * from './screenCodes'
export * from './queryKeys'

// Application constants

export const APP_CONFIG = {
  name: 'HD Product Management',
  version: '1.0.0',
  description: 'Hệ thống quản lý sản phẩm HD',
} as const

// React Query configuration constants
export const QUERY_STALE_TIME = {
  SHORT: 2 * 60 * 1000, // 2 minutes
  MEDIUM: 5 * 60 * 1000, // 5 minutes
  LONG: 10 * 60 * 1000, // 10 minutes
  VERY_LONG: 30 * 60 * 1000, // 30 minutes
} as const

export const QUERY_CACHE_TIME = {
  SHORT: 5 * 60 * 1000, // 5 minutes
  MEDIUM: 10 * 60 * 1000, // 10 minutes
  LONG: 30 * 60 * 1000, // 30 minutes
} as const

// Pagination constants - consolidated
export const PAGINATION = {
  PAGE_SIZE_OPTIONS: [10, 20, 50, 100] as const,
  DEFAULT_PAGE_SIZE: 10,
  DEFAULT_PAGE_INDEX: 1,
} as const

// For backward compatibility
export const PAGE_SIZE_OPTIONS = PAGINATION.PAGE_SIZE_OPTIONS
export const DEFAULT_PAGE_SIZE = PAGINATION.DEFAULT_PAGE_SIZE
export const DEFAULT_PAGE_INDEX = PAGINATION.DEFAULT_PAGE_INDEX

// Base Service screen codes
export const BASE_SERVICE_CODES = {
  PRODUCT: 'masterItem',
  PALLET_PRINT_HISTORY: 'palletPrintHistory',
  USER: 'user',
  DEPARTMENT: 'masterDepartment',
  FACTORY: 'masterFactory',
} as const

export const API_ENDPOINTS = {
  // Auth
  AUTH: {
    LOGIN: '/auth/login',
    LOGOUT: '/auth/logout',
    REFRESH: '/auth/refresh',
    PROFILE: '/auth/profile',
    PERMISSIONS: '/auth/permissions',
  },

  // Master data
  MASTER: {
    PRODUCTS: '/master/products',
    CATEGORIES: '/master/categories',
    SUPPLIERS: '/master/suppliers',
    CUSTOMERS: '/master/customers',
    BOM: '/master/bom',
    PROCESSES: '/master/processes',
    MACHINES: '/master/machines',
    WORK_CENTERS: '/master/work-centers',
    MOLD: '/masterMold/search',
    ITEM: '/master/item',
    CUSTOMER: '/master/customer',
    VENDOR: '/master/vendor',
    DEPARTMENT: '/master/department',
    FACTORY: '/master/factory',
    MACHINE: '/master/machine',
    WORK_CENTER: '/master/work-center',
    PROCESS: '/master/process',
    PRODUCT_PROCESS: '/master/product-process',
    PRODUCE_TIME: '/master/produce-time',
  },

  // Inventory
  INVENTORY: {
    STOCK: '/inventory/stock',
    STOCK_IN: '/inventory/stock-in',
    STOCK_OUT: '/inventory/stock-out',
    STOCK_TRANSFER: '/inventory/stock-transfer',
    STOCK_INVENTORY: '/inventory/stock-inventory',
  },

  // Sales
  SALES: {
    ORDERS: '/sales/orders',
    INVOICES: '/sales/invoices',
    CUSTOMERS: '/sales/customers',
    REPORTS: '/sales/reports',
  },

  // Purchase
  PURCHASE: {
    ORDERS: '/purchase/orders',
    RECEIPTS: '/purchase/receipts',
    SUPPLIERS: '/purchase/suppliers',
    REPORTS: '/purchase/reports',
  },

  // Production
  PRODUCTION: {
    PLANS: '/production/plans',
    ORDERS: '/production/orders',
    PROGRESS: '/production/progress',
    QUALITY: '/production/quality',
  },

  // System
  SYSTEM: {
    USERS: '/system/users',
    ROLES: '/system/roles',
    PERMISSIONS: '/system/permissions',
    CONFIGS: '/system/configs',
    LOGS: '/system/logs',
    CONTROL: {
      GET_CONTROL: '/systemControl/getControl',
    },
  },
} as const

export const PERMISSIONS = {
  // Master data permissions
  MASTER_PRODUCT_VIEW: 'master.product.view',
  MASTER_PRODUCT_CREATE: 'master.product.create',
  MASTER_PRODUCT_UPDATE: 'master.product.update',
  MASTER_PRODUCT_DELETE: 'master.product.delete',

  // Inventory permissions
  INVENTORY_STOCK_VIEW: 'inventory.stock.view',
  INVENTORY_STOCK_IN: 'inventory.stock.in',
  INVENTORY_STOCK_OUT: 'inventory.stock.out',

  // Sales permissions
  SALES_ORDER_VIEW: 'sales.order.view',
  SALES_ORDER_CREATE: 'sales.order.create',
  SALES_ORDER_UPDATE: 'sales.order.update',
  SALES_ORDER_DELETE: 'sales.order.delete',

  // System permissions
  SYSTEM_USER_MANAGE: 'system.user.manage',
  SYSTEM_ROLE_MANAGE: 'system.role.manage',
  SYSTEM_CONFIG_MANAGE: 'system.config.manage',
} as const

// Legacy screen codes - DEPRECATED
// Use SCREEN_CODES from screenCodes.ts instead
export const LEGACY_SCREEN_CODES = {
  DASHBOARD: 'Dashboard',
  LANGUAGE: 'Language',
  LICENSE: 'License',
} as const

// System actions for permission checks
export const PERMISSION_ACTIONS = {
  VIEW: 'VIEW',
  CREATE: 'CREATE',
  EDIT: 'EDIT',
  DELETE: 'DELETE',
  EXPORT: 'EXPORT',
  IMPORT: 'IMPORT',
  PRINT: 'PRINT',
  APPROVE: 'APPROVE',
  REJECT: 'REJECT',
} as const

export const STATUS_OPTIONS = [
  { value: 'active', label: 'Hoạt động' },
  { value: 'inactive', label: 'Không hoạt động' },
] as const

export const LANGUAGE_OPTIONS = [
  { value: 'vi', label: 'Tiếng Việt' },
  { value: 'en', label: 'English' },
  { value: 'ja', label: '日本語' },
] as const

// Removed duplicate PAGE_SIZES - use PAGINATION.PAGE_SIZE_OPTIONS instead

export const DATE_FORMATS = {
  DATE: 'DD/MM/YYYY',
  DATETIME: 'DD/MM/YYYY HH:mm',
  TIME: 'HH:mm',
} as const

export enum ClassificationEnum {
  Internal = 'Internal',
  External = 'External',
}
