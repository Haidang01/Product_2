import React from 'react'
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  IconButton,
  Autocomplete,
  Button,
  Checkbox,
} from '@mui/material'
import DeleteIcon from '@mui/icons-material/Delete'
import { AddOutlined } from '@mui/icons-material'
import { AutocompleteOption } from '@/shared/types'
import { useTranslation } from 'react-i18next'
import { generateUuidV4 } from '@/shared/utils'
import HdsInputField from '../Form/HdsInputField'

/**
 * Represents the configuration for a column in a table.
 * Used to define how each column behaves and how it should be displayed in the table.
 *
 * @interface ColumnConfig
 */
export interface ColumnConfig {
  align?: 'left' | 'right' | 'center'
  field: string
  label: string
  type:
    | 'input'
    | 'select'
    | 'date'
    | 'autocomplete'
    | 'action'
    | 'text'
    | 'checkBox'
  options?: AutocompleteOption[]
  inputType?: string
  width?: string
  required?: boolean
  readonly?: boolean
  disabled?: boolean
  onchange?: (value: AutocompleteOption | string, id: number) => void
  disabledCondition?: (row: Record<string, unknown>) => boolean
}

/**
 * Props for the HdsEditTable component, which renders a table with configurable columns.
 * Provides options for adding, deleting, and managing the data source.
 *
 * @interface HdsEditTableProps
 */
interface HdsEditTableProps {
  /**
   * An array of columns that define the table structure and behavior.
   * Each column is configured using the `ColumnConfig` interface.
   *
   * @type {ColumnConfig[]}
   */
  columns: ColumnConfig[]

  /**
   * A flag indicating whether the table should show the "Add" button.
   *
   * @type {boolean}
   * @optional
   * @default false
   */
  hasAddButton?: boolean

  /**
   * A flag indicating whether the table should show the "Delete" button.
   *
   * @type {boolean}
   * @optional
   * @default false
   */
  hasDeleteButton?: boolean

  /**
   * The data source for the table, which is an array of records to be displayed in the table.
   * Each record is represented as a `Record<string, unknown>`, where the string is the field name and the value is the data.
   *
   * @type {Record<string, unknown>[]}
   */
  dataSource: Record<string, unknown>[]

  /**
   * A function to update the data source state.
   * The data source will be updated with the new records.
   *
   * @type {React.Dispatch<React.SetStateAction<Record<string, unknown>[]>>}
   */
  setDataSource?: React.Dispatch<
    React.SetStateAction<Record<string, unknown>[]>
  >

  /**
   * A function to update the list of IDs to be deleted.
   * This can be used for tracking records marked for deletion.
   *
   * @type {React.Dispatch<React.SetStateAction<string[]>>}
   * @optional
   */
  setListDeleteId?: React.Dispatch<React.SetStateAction<string[]>>
}

const HdsEditTable: React.FC<HdsEditTableProps> = ({
  columns: columnConfigs,
  dataSource: tableData,
  hasAddButton = true,
  hasDeleteButton = true,
  setDataSource: setTableData,
  setListDeleteId: setDeleteIds,
}) => {
  const { t } = useTranslation()

  React.useEffect(() => {
    const checkboxColumn = columnConfigs.find(col => col.type === 'checkBox')
    const disableCondition = checkboxColumn?.disabledCondition
    setTableData?.(prev =>
      prev.map(item => {
        const shouldBeDisabled = disableCondition
          ? disableCondition(item)
          : false
        return {
          ...item,
          id: item.id || generateUuidV4(),
          checked: !shouldBeDisabled,
          disabled: shouldBeDisabled,
        }
      })
    )
  }, [])

  const handleChange = React.useCallback(
    (id: string | number, field: string, rowIndex?: number) =>
      (event: React.ChangeEvent<HTMLInputElement | { value: unknown }>) => {
        const newValue = event.target.value
        setTableData?.(prev =>
          prev.map((item, idx) => {
            const idMatch =
              item.id !== undefined && id !== undefined && item.id === id
            const indexMatch = rowIndex !== undefined && idx === rowIndex
            return idMatch || indexMatch ? { ...item, [field]: newValue } : item
          })
        )
      },
    [setTableData]
  )

  // Delete row
  const handleDelete = React.useCallback(
    (id: string) => {
      setTableData?.(prev => prev.filter(item => item.id !== id))
      setDeleteIds?.(prev => {
        if (
          tableData.some(
            item => item.id === id && item.id !== undefined && !item.isNew
          )
        ) {
          return [...prev, id]
        }
        return prev
      })
    },
    [setTableData, setDeleteIds, tableData]
  )

  // Add new row
  const handleAdd = React.useCallback(() => {
    const newRow = columnConfigs.reduce(
      (acc: Record<string, unknown>, column) => {
        switch (column.type) {
          case 'input':
            acc[column.field] = column.inputType === 'number' ? 0 : ''
            break
          case 'autocomplete':
            acc[column.field] = column.options ? column.options[0] : ''
            break
          case 'date':
            acc[column.field] = ''
            break
          case 'action':
            break
          default:
            acc[column.field] = ''
            break
        }
        return acc
      },
      {}
    )
    setTableData?.([
      ...tableData,
      { id: generateUuidV4(), ...newRow, isNew: true },
    ])
  }, [columnConfigs, setTableData, tableData])

  const handleCheckAll = React.useCallback(
    (event: React.ChangeEvent<HTMLInputElement>) => {
      const isChecked = !!event.target.checked
      const checkboxColumn = columnConfigs.find(col => col.type === 'checkBox')
      const disableCondition = checkboxColumn?.disabledCondition

      setTableData?.(prev =>
        prev.map(item => {
          const shouldBeDisabled = disableCondition
            ? disableCondition(item)
            : false
          return {
            ...item,
            checked: shouldBeDisabled ? !!item.checked : isChecked,
          }
        })
      )
    },
    [setTableData, columnConfigs]
  )

  // Render cell by type
  const renderCell = React.useCallback(
    (row: Record<string, unknown>, column: ColumnConfig, index: number) => {
      const value = row[column.field as keyof Record<string, unknown>]
      switch (column.type) {
        case 'input':
          return (
            <HdsInputField
              key={index}
              label={column.label}
              type={column.inputType || 'text'}
              value={value}
              required={column.required}
              disabled={column.disabled}
              onChange={handleChange(row.id as string, column.field, index)}
              fullWidth
            />
          )
        case 'date':
          return (
            <HdsInputField
              fullWidth
              type='date'
              key={index}
              label={column.label}
              value={value}
              disabled={column.disabled}
              required={column.required}
              onChange={handleChange(row.id as string, column.field, index)}
            />
          )
        case 'action':
          return hasDeleteButton ? (
            <IconButton
              color='error'
              onClick={() => handleDelete(row.id as string)}
              aria-label='delete'
            >
              <DeleteIcon fontSize='small' />
            </IconButton>
          ) : (
            index + 1
          )
        case 'autocomplete':
          return (
            <Autocomplete
              key={index}
              size='small'
              fullWidth
              disabled={column.disabled}
              readOnly={column.readonly}
              value={value || ''}
              onChange={(_, newValue) => {
                setTableData?.(prev =>
                  prev.map((item, idx) => {
                    // Compare by ID if available, otherwise by index (as a fallback)
                    if (
                      (item.id && row.id && item.id === row.id) ||
                      idx === index
                    ) {
                      if (column.onchange) {
                        column.onchange(newValue as AutocompleteOption, idx)
                      }
                      return {
                        ...item,
                        [column.field]: newValue
                          ? (newValue as AutocompleteOption).value
                          : '',
                      }
                    }
                    return item
                  })
                )
              }}
              options={column.options || []}
              renderInput={params => (
                <HdsInputField
                  required={column.required}
                  {...params}
                  label={column.label}
                />
              )}
            />
          )
        case 'text':
          return (
            <div
              style={{ textAlign: column.align || 'left', fontSize: '14px' }}
            >
              {value as string}
            </div>
          )
        case 'checkBox':
          return (
            <Checkbox
              checked={!!row.checked}
              disabled={
                column.disabledCondition ? column.disabledCondition(row) : false
              }
              onChange={event => {
                setTableData?.(prev =>
                  prev.map((item, idx) => {
                    if (
                      (item.id && row.id && item.id === row.id) ||
                      idx === index
                    ) {
                      return { ...item, checked: !!event.target.checked }
                    }
                    return item
                  })
                )
              }}
            />
          )
        default:
          return null
      }
    },
    [handleChange, handleDelete, setTableData, hasDeleteButton]
  )

  return (
    <>
      {hasAddButton && (
        <Button
          variant='contained'
          size='small'
          sx={{ width: '130px' }}
          startIcon={<AddOutlined />}
          onClick={handleAdd}
        >
          {t('button.add')}
        </Button>
      )}
      <TableContainer sx={{ maxHeight: 440, overflowX: 'auto' }}>
        <Table
          stickyHeader
          aria-label='sticky table'
          sx={{
            minWidth: 1200,
            borderCollapse: 'collapse',
            border: '1px solid rgba(0, 0, 0, 0.12)',
            top: 0,
          }}
        >
          <TableHead sx={{ backgroundColor: '#f5f5f5' }}>
            <TableRow>
              {(() => {
                // Tìm cột checkbox một lần duy nhất
                const checkboxColumn = columnConfigs.find(
                  col => col.type === 'checkBox'
                )
                const disableCondition =
                  checkboxColumn?.disabledCondition || (() => false)

                // Danh sách các hàng không bị disable
                const activeRows = tableData.filter(
                  item => !disableCondition(item)
                )

                // Trạng thái checkbox tổng
                const isDisabled =
                  tableData.length === 0 || activeRows.length === 0
                const isChecked =
                  activeRows.length > 0 &&
                  activeRows.every(item => !!item.checked)
                const isIndeterminate =
                  activeRows.length > 0 &&
                  activeRows.some(item => !!item.checked) &&
                  !isChecked

                return columnConfigs.map(column => (
                  <TableCell
                    key={column.field}
                    sx={{
                      fontWeight: 'bold',
                      width: column.width,
                      border: '1px solid rgba(0, 0, 0, 0.12)',
                      textAlign: 'center',
                      verticalAlign: 'middle',
                    }}
                  >
                    {column.type === 'checkBox' ? (
                      <Checkbox
                        disabled={isDisabled}
                        checked={isChecked}
                        indeterminate={isIndeterminate}
                        onChange={handleCheckAll}
                      />
                    ) : (
                      column.label
                    )}
                  </TableCell>
                ))
              })()}
            </TableRow>
          </TableHead>
          <TableBody>
            {tableData.length > 0 ? (
              tableData.map((row, rowIndex) => (
                <TableRow
                  key={row.id ? String(row.id) : rowIndex}
                  sx={{ '&:hover': { backgroundColor: 'rgba(0, 0, 0, 0.04)' } }}
                >
                  {columnConfigs.map(column => (
                    <TableCell
                      key={column.field}
                      sx={{
                        padding: '10px',
                        textAlign: 'center',
                        verticalAlign: 'middle',
                        border: '1px solid rgba(0, 0, 0, 0.12)',
                        minWidth: column.width || '250px',
                      }}
                    >
                      {renderCell(row, column, rowIndex) as React.ReactNode}
                    </TableCell>
                  ))}
                </TableRow>
              ))
            ) : (
              <TableRow>
                <TableCell
                  colSpan={columnConfigs.length}
                  sx={{
                    textAlign: 'center',
                    padding: '20px',
                    color: 'rgba(0, 0, 0, 0.6)',
                    fontStyle: 'italic',
                  }}
                >
                  {t('noData')}
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>
    </>
  )
}

export default HdsEditTable
