// API related types

export interface ApiError {
  message: string
  code?: string
  field?: string
  details?: Record<string, any>
}

export interface ApiResponse<T = any> {
  success: boolean
  data: T
  message?: string
  errors?: ApiError[]
  timestamp?: string
  requestId?: string
}

export interface PaginatedResponse<T = any> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
  hasNext: boolean
  hasPrevious: boolean
}

// export interface PaginationRequest {
//   page: number;
//   pageSize: number;
//   sortBy?: string;
//   sortOrder?: 'asc' | 'desc';
// }

// Control view for screen permissions
export interface ControlPermissions {
  canAdd: boolean
  canEdit: boolean
  canDelete: boolean
  canExport: boolean
  canImport: boolean
  canView: boolean
}

// Migrated from @types - Autocomplete types
export interface AutocompleteOption {
  label: string
  value: string | boolean | number
}

// HTTP method types
export type HttpMethod = 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE'

// Request configuration
export interface RequestConfig {
  method: HttpMethod
  url: string
  data?: any
  params?: Record<string, any>
  headers?: Record<string, string>
  timeout?: number
}

// Upload types
export interface FileUploadResponse {
  fileName: string
  originalName: string
  size: number
  mimeType: string
  url: string
  path: string
}

export interface UploadProgress {
  loaded: number
  total: number
  percentage: number
}
