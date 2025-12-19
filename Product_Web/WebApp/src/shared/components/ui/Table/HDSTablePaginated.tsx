/* eslint-disable react/prop-types */
import { Dispatch, SetStateAction, useMemo, useCallback } from 'react'
import {
  MaterialReactTable,
  MRT_PaginationState,
  useMaterialReactTable,
  type MRT_ColumnDef,
} from 'material-react-table'
import {
  MenuItem,
  Stack,
  Select,
  IconButton,
  Box,
  Typography,
} from '@mui/material'
import BootstrapTooltip from '../BootstrapTooltip'
import { useTranslation } from 'react-i18next'
import InfoOutlinedIcon from '@mui/icons-material/InfoOutlined'
import Swal from 'sweetalert2'
import { PaginatedResult } from '@/shared/types'
import { MuiTableColumn, TableColumn } from '@/shared/types/core-ui'

export type GetCellStyles = (
  columnId: string,
  rowData: Record<string, unknown>
) => React.CSSProperties

export const mapTableConfigToUi = (
  tableConfig: TableColumn[] | undefined
): MuiTableColumn[] => {
  return (
    tableConfig?.map(x => ({
      header: x.columnName,
      accessorKey: x.columnCode,
      width: x.width,
      align: x.style,
      type: x.inputType,
      searchVisible: x.searchVisible ?? false,
      hidden: x.hidden ?? false,
    })) || []
  )
}

/**
 * Defines the structure of an action button to be used in the table.
 * Each action button includes a label, an icon, a click handler, and an optional color.
 */
type ActionButton = {
  /**
   * The label displayed on the action button.
   */
  label: string

  /**
   * The icon displayed on the action button.
   */
  icon: JSX.Element

  /**
   * The function invoked when the action button is clicked.
   */
  onClick:
  | ((rowId: string, rowData?: Record<string, unknown>) => Promise<void>)
  | ((rowIds: string[]) => Promise<void>)

  /**
   * Optional color for customizing the button's appearance.
   */
  color?: string

  /**
   * Determines if the action button is hidden.
   */
  hidden?: boolean
}

/**
 * Defines the props for the HdsViewTable component.
 * This table component displays data in rows and columns, with optional action buttons.
 */
type ViewTableProps = {
  /**
   * A list of column definitions.
   * Each column is represented by an object defining its name, type, and other properties.
   */
  columns: MuiTableColumn[]

  /**
   * The data displayed in the table.
   * This is an array of objects, each representing a row in the table.
   */
  dataSource?: PaginatedResult

  /**
   * The pagination state of the table.
   * This object includes the current page index, page size, and total number of pages.
   * It is used to control the pagination of the table.
   */
  pagination: MRT_PaginationState

  /**
   * Indicates whether the table is in a loading state.
   * This is an optional boolean value, defaulting to `false` if not provided.
   */
  loading?: boolean

  /**
   * A list of action buttons to be displayed on each row in the table.
   * Each button has a label, an icon, and a click handler.
   */
  actionButtons?: ActionButton[]

  /**
   * The size of the action buttons.
   * This is an optional number value that sets the size of the action buttons.
   */
  actionSize?: number

  /**
   * Indicates whether the table has a selection.
   * This is an optional boolean value, defaulting to `false` if not provided.
   * If set to `false`, the table will display a checkbox column for row selection.
   */
  hasSelection?: boolean

  /**
   * A function that sets the pagination state of the table.
   * This function takes a new pagination state as a parameter and updates the table's pagination.
   */
  setPagination: Dispatch<SetStateAction<MRT_PaginationState>>

  /**
   * A function that retrieves the styles for a specific cell in the table.
   * This function takes the column ID and row data as parameters and returns a CSS properties object.
   */
  getCellStyles?: GetCellStyles
}

const HdsTablePaginated = ({
  columns,
  dataSource,
  loading = false,
  actionButtons,
  actionSize,
  pagination,
  setPagination,
  hasSelection = false,
  getCellStyles,
}: ViewTableProps) => {
  const { t } = useTranslation()
  const totalPages = useMemo(() => {
    if (!dataSource?.totalRecords || !pagination.pageSize) return 0
    return Math.ceil(dataSource.totalRecords / pagination.pageSize)
  }, [dataSource?.totalRecords, pagination.pageSize])

  const visibleActionButtons = useMemo(
    () => actionButtons?.filter(button => !button.hidden) || [],
    [actionButtons]
  )

  const createActionClickHandler = useCallback(
    (
      button: ActionButton,
      rowId: string,
      rowData?: Record<string, unknown>
    ) => {
      return (e: React.MouseEvent) => {
        e.preventDefault()

        if (hasSelection) {
          const selectedRows = table.getSelectedRowModel().rows;
          const selectedIds = [...selectedRows.map((row) => row.original.id as string)];

          if (!selectedIds.includes(rowId)) {
            selectedIds.push(rowId);
          }
          ; (
            button.onClick as (
              rowIds: string[],
              rowData?: Record<string, unknown>
            ) => Promise<void>
          )(selectedIds, rowData)
        } else {
          ; (
            button.onClick as (
              id: string,
              rowData?: Record<string, unknown>
            ) => Promise<void>
          )(rowId, rowData)
        }
      }
    },
    [hasSelection]
  )

  const showUpdateDescriptionDialog = useCallback(
    (value: string) => {
      Swal.fire({
        html: value.split('<br/>').join('<br />'),
        width: 600,
        padding: '3em',
        customClass: {
          popup: 'swal-popup',
        },
        confirmButtonText: t('button.close'),
        color: '#716add',
        imageWidth: 400,
        imageHeight: 200,
        imageAlt: 'Custom image',
      })
    },
    [t]
  )

  const columnsDef = useMemo(() => {
    const newColumnsDef: MRT_ColumnDef<Record<string, unknown>>[] = [
      ...(visibleActionButtons.length > 0
        ? [
          {
            accessorKey: 'actions',
            header: t('table.actions'),
            enableColumnDragging: false,
            enableColumnFilter: false,
            size: actionSize || 200,
            enableColumnActions: false,
            Cell: ({
              row,
            }: {
              row: { original: Record<string, unknown> }
            }) => (
              <Box sx={{ display: 'flex', gap: '0.5rem' }}>
                {visibleActionButtons.map((button, index) => (
                  <IconButton
                    key={index}
                    size='small'
                    sx={theme => ({
                      borderRadius: '12px',
                      color: button.color || theme.palette.primary.main,
                    })}
                    aria-label={button.label}
                    title={button.label}
                    onClick={createActionClickHandler(
                      button,
                      row.original.id as string,
                      row.original
                    )}
                  >
                    {button.icon}
                  </IconButton>
                ))}
              </Box>
            ),
          },
        ]
        : []),
      ...columns.reduce(
        (
          acc: MRT_ColumnDef<Record<string, unknown>>[],
          col: MuiTableColumn
        ) => {
          if (!col.hidden) {
            const columnAccessor = col.accessorKey as string
            acc.push({
              header: col.header as string,
              accessorKey: columnAccessor,
              size: columnAccessor === 'updateDescription' ? 250 : +col.width,
              Cell: ({
                row,
              }: {
                row: { original: Record<string, unknown> }
              }) => {
                const value = row.original[columnAccessor] as string
                return columnAccessor === 'updateDescription' && value ? (
                  <Box sx={{ textAlign: col.align || 'left' }}>
                    <IconButton
                      onClick={() => showUpdateDescriptionDialog(value)}
                    >
                      <InfoOutlinedIcon color='info' />
                    </IconButton>
                    {value && value.split(':')[0]
                      ? value.split(':')[0]
                      : value || null}
                  </Box>
                ) : (
                  <BootstrapTooltip title={value || ''} arrow>
                    <Box sx={{ textAlign: col.align || 'left', width: '100%' }}>
                      {value || null}
                    </Box>
                  </BootstrapTooltip>
                )
              },
            })
          }

          return acc
        },
        []
      ),
    ]
    return newColumnsDef
  }, [
    columns,
    visibleActionButtons,
    actionSize,
    t,
    showUpdateDescriptionDialog,
    createActionClickHandler,
  ])
  const table = useMaterialReactTable({
    columns: columnsDef,
    data: dataSource?.data || [],
    rowCount: totalPages || 0,
    pageCount: dataSource?.totalPages || 0,
    rowNumberDisplayMode: 'original',
    enableRowNumbers: true,
    enableRowSelection: hasSelection,
    enableColumnResizing: true,
    enableGlobalFilter: false,
    positionToolbarAlertBanner: 'bottom',
    enableStickyHeader: true,
    enableColumnOrdering: false,
    manualPagination: true,
    localization: {
      clearSelection: t('table.clearSelection'),
      toggleSelectRow: t('table.toggleSelectRow'),
      toggleSelectAll: t('table.toggleSelectAll'),
      selectedCountOfRowCountRowsSelected: t(
        'table.selectedCountOfRowCountRowsSelected'
      ),
      hideAll: t('table.hideAll'),
      showAll: t('table.showAll'),
      select: t('table.select'),
      rowNumber: t('table.rowNumber'),
      rowNumbers: t('table.rowNumbers'),
      showHideColumns: t('table.showHideColumns'),
      toggleDensity: t('table.toggleDensity'),
      toggleFullScreen: t('table.toggleFullScreen'),
      noRecordsToDisplay: t('table.noRecordsToDisplay'),
      noResultsFound: t('table.noResultsFound'),
    },
    // enableClickToCopy: true,
    muiTableBodyCellProps: ({ column, row }) => {
      const styles = getCellStyles?.(column.id, row.original) || {}
      return {
        sx: {
          fontSize: '14px',
          justifyContent:
            column.id === 'mrt-row-numbers' || column.id == 'actions'
              ? 'center'
              : 'left',
          ...styles,
        },
      }
    },
    muiTableHeadCellProps: ({ column }) => {
      return {
        size: 'small',
        sx: {
          height: '55px',
          fontWeight: 500,
          fontSize: '14px',
          textAlign: 'center',
          '& .MuiBox-root': {
            justifyContent:
              column.id === 'mrt-row-numbers' || column.id === 'actions'
                ? 'center'
                : undefined,
          },
        },
      }
    },
    paginationDisplayMode: 'pages',
    columnFilterDisplayMode: 'custom',
    enableSorting: false,
    // layoutMode: 'grid',
    layoutMode: 'grid-no-grow',
    muiPaginationProps: {
      showRowsPerPage: false,
      shape: 'rounded',
      variant: 'outlined',
      sx: {
        '.MuiPaginationItem-root': {
          '&.Mui-selected': {
            color: 'primary.main',
            border: '1px solid',
            fontWeight: 'bold',
            borderColor: 'primary.main',
            backgroundColor: 'transparent',
            '&:hover': {
              color: 'background.default',
              borderColor: 'background.default',
              backgroundColor: 'primary.main',
            },
          },
          '&:hover': {
            color: 'background.default',
            fontWeight: 'bold',
            borderColor: 'background.default',
            backgroundColor: 'primary.main',
          },
        },
      },
    },
    muiTableContainerProps: {
      sx: {
        maxHeight: '450px',
        backgroundColor: 'background.default',
      },
    },
    muiTableBodyRowProps: () => {
      return {
        sx: {
          minHeight: '45px',
          backgroundColor: 'background.default',
        },
      }
    },
    muiTablePaperProps: {
      elevation: 0,
    },
    muiBottomToolbarProps: {
      sx: {
        backgroundColor: 'background.default',
      },
    },
    muiTopToolbarProps: {
      sx: {
        backgroundColor: 'background.default',
      },
    },
    muiTableHeadRowProps: {
      sx: {
        backgroundColor: 'background.default',
      },
    },
    renderTopToolbarCustomActions: () => (
      <Stack
        direction='row'
        spacing={1}
        sx={{ alignItems: 'center', pt: '3px', justifyContent: 'center' }}
      >
        <Typography variant='subtitle2'>{t('table.display')}</Typography>
        <Select
          sx={{
            fontSize: '12px',
          }}
          size='small'
          displayEmpty
          value={pagination.pageSize}
          onChange={event => {
            setPagination(prev => ({
              ...prev,
              pageSize: Number(event.target.value),
            }))
          }}
        >
          {[2, 10, 25, 50, 100].map(size => (
            <MenuItem key={size} value={size}>
              {size}
            </MenuItem>
          ))}
        </Select>
        <Typography variant='subtitle2'>
          {' '}
          {t('table.records_per_page')}{' '}
        </Typography>
      </Stack>
    ),
    renderBottomToolbarCustomActions: () => {
      const totalPages = dataSource?.totalPages || 0
      return (
        <Typography variant='subtitle2'>
          {t('table.showing_page', {
            currentPage: totalPages !== 0 ? pagination.pageIndex + 1 : 0,
            totalPages,
          })}
        </Typography>
      )
    },
    initialState: {
      pagination,
      density: 'compact',
    },
    state: {
      pagination,
      showSkeletons: loading,
    },
    onPaginationChange: setPagination,
  })

  return <MaterialReactTable table={table} />
}

export default HdsTablePaginated
