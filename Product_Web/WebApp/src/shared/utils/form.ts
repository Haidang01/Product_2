import { HdsField } from '@/shared/types'
import { FormField } from '../types/core-ui'
/**
 * Generate form fields from table columns and data
 */
export const generateFormFields = (
  columns: FormField[],
  detail: Record<string, unknown> = {},
  actions?: Record<string, (value: string) => void>
): HdsField[] => {
  if (!columns) return []
  return columns.map(column => {
    const field: HdsField = {
      label: column.columnName,
      property: column.columnCode,
      value: String(detail[column.columnCode] || ''),
      type: column.inputType,
      placeholder: column.columnName,
      required: !column.allowNull,
      hidden: column.hidden,
      readOnly: column.readOnly,
      disabled: column.readOnly,
      onChange:
        typeof column.onChange === 'string' &&
        actions &&
        actions[column.onChange]
          ? (value: string) => actions[column.onChange!]?.(value)
          : undefined,
      onInput:
        typeof column.onInput === 'string' && actions && actions[column.onInput]
          ? (value: string) => actions[column.onInput!]?.(value)
          : undefined,
    }

    // Lấy thông tin options cho các trường autocomplete
    const optionsKey = `${field.property}Ls`
    const options = detail[optionsKey]

    return options &&
      (field.type === 'autocomplete' || field.type === 'selectMultiple')
      ? { ...field, options, value: detail[field.property] }
      : { ...field, value: detail[field.property] }
  }) as HdsField[]
}

/**
 * Generate select section options from table columns
 */
export const generateSelectSectionOptions = (
  columns: Record<string, any>[]
) => {
  return columns
    .filter(column => column.searchVisible !== false)
    .map(column => ({
      value: column.accessorKey as string,
      label: column.header as string,
      type: column.type || 'text',
    }))
}

/**
 * Convert form data to API format
 */
export const formatFormDataForAPI = (
  data: Record<string, any>
): Record<string, any> => {
  const formatted: Record<string, any> = {}

  Object.keys(data).forEach(key => {
    const value = data[key]

    // Handle different data types
    if (value === null || value === undefined || value === '') {
      formatted[key] = null
    } else if (typeof value === 'string' && value.trim() === '') {
      formatted[key] = null
    } else if (Array.isArray(value) && value.length === 0) {
      formatted[key] = null
    } else {
      formatted[key] = value
    }
  })

  return formatted
}
