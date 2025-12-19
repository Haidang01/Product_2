// System Control Types
export interface ControlView {
  searchConfig: SearchConfig[] // Phần search filter
  tableConfig: TableColumn[] // Cấu hình table view
  formInsertConfig: FormField[] // Modal thêm mới
  formUpdateConfig: FormField[] // Modal chỉnh sửa
  listColumnMiniTable: TableColumn[]
}

export interface SearchConfig {
  id: string // Guid -> string
  screenCode: string
  controlCode: string
  controlName: string
  controlAction: string
  controlColor: string
  controlIcon: string
  controlParent: string
  listControlChild: SearchConfig[]
}

export interface TableColumn {
  id: string // Guid -> string
  screenCode: string
  columnCode: string
  columnName: string
  style: string
  searchVisible?: boolean // bool? -> boolean | undefined
  hidden?: boolean // bool? -> boolean | undefined
  foreignKeyTable: string
  width: string
  columnOrder: number
  inputType: string
}

export interface FormField {
  id: string // Guid -> string
  screenCode: string
  columnCode: string
  columnName: string
  allowNull?: boolean
  readOnly?: boolean
  foreignKeyTable: string
  onInput: string
  onChange: string
  hidden?: boolean
  dataType: string
  inputType: string
  defaultValue: string
  formula: string
  rowSpan?: number
  columnSpan?: number
}

export interface SelectOption {
  label: string
  value: string | number | boolean
}

export interface SystemValidationRule {
  type: 'required' | 'minLength' | 'maxLength' | 'pattern' | 'min' | 'max'
  value?: any
  message: string
}

// API Response Types
export interface SystemControlResponse {
  success: boolean
  data: ControlView
  message?: string
}

export type PaginatedResult = {
  data: Record<string, unknown>[]
  totalPages: number
  currentPage: number
  pageSize: number
  totalRecords: number
}

export interface MuiTableColumn {
  header: string
  accessorKey: string
  width: string
  align: string
  type: string
  searchVisible: boolean
  hidden: boolean
}
