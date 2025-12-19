// UI related types

import { ReactNode } from 'react'
import { SxProps, Theme } from '@mui/material'

export interface SelectOption<T = string | number> {
  value: T
  label: string
  disabled?: boolean
  icon?: ReactNode
  description?: string
}

export interface MenuItem {
  id: string
  hasPermission?: boolean
  label: string
  route: string
  icon?: React.ReactNode
  children?: MenuItem[]
  isDisabled?: boolean
}

export interface TableColumn<T = any> {
  id: keyof T | string
  label: string
  minWidth?: number
  maxWidth?: number
  width?: number
  align?: 'left' | 'center' | 'right'
  sortable?: boolean
  filterable?: boolean
  format?: (value: any, row: T) => ReactNode
  render?: (value: any, row: T) => ReactNode
  headerRender?: () => ReactNode
  sx?: SxProps<Theme>
}

export interface FormField {
  name: string
  label: string
  type: FormFieldType
  required?: boolean
  disabled?: boolean
  placeholder?: string
  helperText?: string
  options?: SelectOption[]
  validation?: ValidationRule[]
  dependencies?: string[]
  conditional?: (values: any) => boolean
}

export interface HdsField {
  property: string
  label?: string
  type: string
  value: any
  required?: boolean
  options?: Array<{ value: any; label: string }>
  width?: string | number
  placeholder?: string
  disabled?: boolean
  readOnly?: boolean
  hidden?: boolean
  onChange?: (value: string) => void
  onInput?: (value: string) => void
}

export type FormFieldType =
  | 'text'
  | 'number'
  | 'email'
  | 'password'
  | 'tel'
  | 'url'
  | 'search'
  | 'textarea'
  | 'select'
  | 'multiselect'
  | 'autocomplete'
  | 'checkbox'
  | 'radio'
  | 'switch'
  | 'date'
  | 'datetime'
  | 'time'
  | 'file'
  | 'image'
  | 'color'
  | 'slider'
  | 'rating'
  | 'hidden'

export interface ValidationRule {
  type:
    | 'required'
    | 'min'
    | 'max'
    | 'minLength'
    | 'maxLength'
    | 'pattern'
    | 'email'
    | 'url'
    | 'custom'
  value?: any
  message: string
  validator?: (value: any, allValues: any) => boolean | string
}

export interface DialogProps {
  open: boolean
  onClose: () => void
  title?: string
  maxWidth?: 'xs' | 'sm' | 'md' | 'lg' | 'xl'
  fullWidth?: boolean
  fullScreen?: boolean
}

export interface ConfirmDialogProps extends DialogProps {
  message: string
  confirmText?: string
  cancelText?: string
  onConfirm: () => void | Promise<void>
  severity?: 'info' | 'warning' | 'error' | 'success'
}

export interface NotificationOptions {
  type: 'success' | 'error' | 'warning' | 'info'
  title?: string
  message: string
  duration?: number
  position?:
    | 'top-left'
    | 'top-center'
    | 'top-right'
    | 'bottom-left'
    | 'bottom-center'
    | 'bottom-right'
  action?: {
    label: string
    onClick: () => void
  }
}

export interface LoadingState {
  isLoading: boolean
  message?: string
}

export interface ErrorState {
  hasError: boolean
  message?: string
  details?: any
}

export interface PaginationState {
  page: number
  pageSize: number
  total: number
  totalPages: number
}

export interface SortState {
  field: string
  direction: 'asc' | 'desc'
}

export interface FilterState {
  [key: string]: any
}

export interface TableState<T = any> {
  data: T[]
  loading: LoadingState
  error: ErrorState
  pagination: PaginationState
  sort: SortState
  filters: FilterState
  selection: string[]
}

// Theme types
export type ThemeMode = 'light' | 'dark' | 'auto'

export interface ThemeConfig {
  mode: ThemeMode
  primaryColor: string
  secondaryColor: string
  borderRadius: number
  fontFamily: string
  compactMode: boolean
}

// Layout types
export interface LayoutConfig {
  drawerWidth: number
  miniDrawerWidth: number
  headerHeight: number
  footerHeight: number
  sidebarCollapsed: boolean
  showBreadcrumbs: boolean
  showFooter: boolean
}

// Route types
export interface RouteConfig {
  path: string
  element: ReactNode
  title?: string
  permissions?: string[]
  layout?: 'dashboard' | 'auth' | 'blank'
  meta?: {
    requireAuth?: boolean
    roles?: string[]
    [key: string]: any
  }
}
