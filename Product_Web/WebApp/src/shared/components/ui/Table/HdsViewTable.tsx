import { FC, useState } from 'react'
import {
  MaterialReactTable,
  useMaterialReactTable,
  type MRT_ColumnDef,
} from 'material-react-table'
import { MenuItem, Stack, Select, IconButton, Box } from '@mui/material'
import { Typography } from '@mui/material'
import BootstrapTooltip from '../BootstrapTooltip'
import { useTranslation } from 'react-i18next'
import InfoOutlinedIcon from '@mui/icons-material/InfoOutlined'
import Swal from 'sweetalert2'
/**
 * Defines the structure of an action button to be used in the table.
 * Each action button includes a label, an icon, a click handler, and an optional color.
 */
type ActionButton = {
  /**
   * The label displayed on the action button.
   * This is a string that represents the text shown on the button.
   */
  label: string

  /**
   * The icon displayed on the action button.
   * This is a JSX element, typically an icon component from a library like Material UI or FontAwesome.
   */
  icon: JSX.Element

  /**
   * The function that is called when the action button is clicked.
   * It takes the rowId (identifier of the row) as a parameter.
   */
  onClick: ((rowId: string) => void) | ((rowIds: string[]) => void)

  /**
   * The color of the action button.
   * This is an optional property and can be used to customize the button's appearance.
   */
  color?: string
}

/**
 * Defines the props for the HdsViewTable component.
 * This table component displays data in rows and columns, with optional action buttons.
 */
type HdsViewTableProps = {
  /**
   * A list of column definitions.
   * Each column is represented by an object defining its name, type, and other properties.
   */
  columns: Record<string, unknown>[]

  /**
   * The data displayed in the table.
   * This is an array of objects, each representing a row in the table.
   */
  dataSource: Record<string, unknown>[]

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

  getRowStyle?: (rowData: Record<string, unknown>) => React.CSSProperties
}

const HdsViewTable: FC<HdsViewTableProps> = ({
  columns,
  dataSource,
  actionButtons,
  actionSize,
  getRowStyle,
  loading = false,
  hasSelection = false,
}) => {
  const { t } = useTranslation()
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 10 })
  const [columnsDef, setColumnsDef] = useState<
    MRT_ColumnDef<Record<string, unknown>>[]
  >([])
  useEffect(() => {
    const newColumnsDef: MRT_ColumnDef<Record<string, unknown>>[] = [
      ...(actionButtons && actionButtons?.length > 0
        ? [
          {
            accessorKey: 'actions',
            header: t('table.actions'),
            enableColumnDragging: false,
            enableColumnFilter: false,
            size: actionSize || 150,
            enableColumnActions: false,
            Cell: ({
              row,
            }: {
              row: { original: Record<string, unknown> }
            }) => (
              <Box sx={{ display: 'flex', gap: '0.5rem' }}>
                {actionButtons?.map((button, index) => (
                  <IconButton
                    key={index}
                    size='small'
                    sx={theme => ({
                      borderRadius: '12px',
                      color: button.color || theme.palette.primary.main,
                    })}
                    aria-label={button.label}
                    title={button.label}
                    onClick={() => {
                      const labelDelete = t('button.delete')
                      const { label, onClick } = button
                      const { id } = row.original
                      if (label === labelDelete && hasSelection) {
                        handleDelete(
                          id as string,
                          onClick as (rowIds: string[]) => void
                        )
                      } else {
                        ; (onClick as (id: string) => void)(id as string)
                      }
                    }}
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
          col: Record<string, unknown>
        ) => {
          if (!col.hidden) {
            const columnAccessor = col.accessorKey as string
            acc.push({
              header: col.header as string,
              accessorKey: columnAccessor,
              size:
                columnAccessor === 'updateDescription'
                  ? 250
                  : (col.size as number),
              Cell: ({
                row,
              }: {
                row: { original: Record<string, unknown> }
              }) => {
                console.log(row.original)

                const value = row.original[columnAccessor]?.toString() ?? ''
                return columnAccessor === 'updateDescription' && value ? (
                  <Box sx={{ textAlign: col.align || 'left' }}>
                    <IconButton
                      onClick={() => {
                        Swal.fire({
                          html: value.split('<br/>').join('<br />'),
                          width: 600,
                          padding: '3em',
                          // icon: 'info',
                          customClass: {
                            popup: 'swal-popup',
                          },
                          confirmButtonText: t('button.close'),
                          color: '#716add',
                          imageWidth: 400,
                          imageHeight: 200,
                          imageAlt: 'Custom image',
                        })
                      }}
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
                      {col.prefix ? <span>{col.prefix as string}</span> : null}
                      {value}
                      {col.suffix ? <span>{col.suffix as string}</span> : null}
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
    setColumnsDef(newColumnsDef)
  }, [columns, actionButtons])

  const currentData = useMemo(() => {
    const startIndex = pagination.pageIndex * pagination.pageSize
    const endIndex = startIndex + pagination.pageSize
    return dataSource.slice(startIndex, endIndex)
  }, [pagination, dataSource])

  const table = useMaterialReactTable({
    columns: columnsDef || [],
    data: currentData || [],
    rowCount: dataSource?.length || 0,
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
    },
    // enableClickToCopy: true,
    muiTableBodyCellProps: ({ column }) => {
      return {
        sx: {
          fontSize: '14px',
          justifyContent:
            column.id === 'mrt-row-numbers' || column.id == 'actions'
              ? 'center'
              : 'left',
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
    muiTableBodyRowProps: ({ row }) => {
      const customStyle = getRowStyle ? getRowStyle(row.original) : {}
      return {
        sx: {
          minHeight: '45px',
          backgroundColor: 'background.default',
          ...customStyle,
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
          {[10, 25, 50, 100].map(size => (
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
      const totalPages = Math.ceil(dataSource.length / pagination.pageSize)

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
      density: 'compact',
    },
    state: {
      pagination,
      showSkeletons: loading,
    },
    onPaginationChange: setPagination,
  })

  const handleDelete = async (
    id: string,
    onClick: (rowIds: string[]) => void
  ) => {
    table.getRowModel().rows.forEach(row => {
      if (row.original.id === id) {
        row.getToggleSelectedHandler()(true)
      }
    })
    const selectedRows = table.getSelectedRowModel().rows
    const selectedIds = [...selectedRows.map(row => row.original.id as string)]
    if (!selectedIds.includes(id)) {
      selectedIds.push(id)
    }
    onClick(selectedIds)
  }

  return <MaterialReactTable table={table} />
}

export default HdsViewTable
