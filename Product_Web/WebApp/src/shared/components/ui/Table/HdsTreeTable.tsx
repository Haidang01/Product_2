import React, { useState, useMemo } from 'react';
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  IconButton,
  Card,
  Paper,
  MenuItem,
  Select,
  Stack,
  Typography,
  Box,
  Pagination,
  Skeleton,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import KeyboardArrowRightIcon from '@mui/icons-material/KeyboardArrowRight';
import { useTranslation } from 'react-i18next';
/**
 * Props for the TreeTable component.
 * The component displays a tree table with expandable rows.
 * @template T The type of the data source items.
 * @param {T[]} dataSource The data source for the tree table.
 * @param {{ header: string; accessorKey: string; width?: string }[]} columns The columns to be displayed in the tree table.
 * @param {(row: T, level: number) => React.ReactNode} [rowRenderer] A custom renderer for the rows in the tree table.
 * @param {(row: T) => React.ReactNode} [getIcon] A function to get the icon for a row in the tree table.
 * @returns {JSX.Element} A Material UI styled tree table with expandable rows.
 */
interface TreeTableProps<T> {
  /**
   * The data source for the tree table.
   * Each item in the data source should have an `id` field and an optional `children` field.
   */
  dataSource: T[];
  /**
   * The columns to be displayed in the tree table.
   * Each column should have a `header` field and an `accessorKey` field.
   */
  columns: { header: string; accessorKey: string; width?: string; hidden?: boolean; [key: string]: unknown }[];

  /**
   * A custom renderer for the rows in the tree table.
   * This function is called for each row in the data source and should return a React node.
   * The function receives the row data and the level of the row in the tree.
   * @param row The data for the row.
   */
  rowRenderer?: (row: T, level: number) => React.ReactNode;
  /**
   * A function to get the icon for a row in the tree table.
   * This function is called for each row in the data source and should return a React node.
   * @param row The data for the row.
   */
  getIcon?: (row: T) => React.ReactNode;

  /**
   * A boolean value indicating whether the tree table is in loading state.
   */
  isLoading?: boolean;
}

const HdsTreeTable = <T extends { id: string; children?: T[] }>({
  columns,
  isLoading,
  dataSource,
  getIcon,
  rowRenderer,
}: TreeTableProps<T>) => {
  const { t } = useTranslation();
  const [openRows, setOpenRows] = useState<Record<string, boolean>>({});
  const [pagination, setPagination] = useState({
    pageIndex: 0,
    pageSize: 10,
  });

  const toggleRow = (id: string) => {
    setOpenRows((prev) => ({ ...prev, [id]: !prev[id] }));
  };

  const toggleAllRows = (id: string) => {
    const toggleChildren = (row: T, open: boolean) => {
      setOpenRows(() => {
        const newOpenRows = openRows;

        newOpenRows[row.id] = open;

        if (row.children) {
          row.children.forEach((child) => {
            toggleChildren(child, open);
          });
        }

        return newOpenRows;
      });
    };
    const findRowById = (rows: T[], targetId: string): T | undefined => {
      for (const row of rows) {
        if (row.id === targetId) {
          return row;
        }
        if (row.children) {
          const childRow = findRowById(row.children, targetId);
          if (childRow) {
            return childRow;
          }
        }
      }
      return undefined;
    };

    const row = findRowById(dataSource, id);
    if (row) {
      const newOpenState = !openRows[id];
      toggleChildren(row, newOpenState);
    }

    setOpenRows((prev) => ({
      ...prev,
      [id]: !prev[id],
    }));
  };

  const renderRows = (rows: T[], level: number = 0): React.ReactNode => {
    if (rows.length === 0) {
      return (
        <TableRow>
          <TableCell colSpan={columns.length} align="center" sx={{ py: 3, fontSize: 13 }}>
            {t('table.noRecordsToDisplay')}
          </TableCell>
        </TableRow>
      );
    }

    return rows.map((row) => (
      <React.Fragment key={row.id}>
        <TableRow
          sx={{
            cursor: 'pointer',
            '&:hover': {
              backgroundColor: 'primary.light',
            },
          }}
        >
          {columns
            .filter((col) => !col.hidden)
            .map((col, index) => (
              <TableCell
                key={index}
                onClick={() => toggleRow(row.id)}
                sx={{
                  paddingLeft: index === 0 ? `${level * 2 + 2}rem` : 2,
                  paddingRight: 2,
                  py: '10px',
                  height: '50px',
                }}
              >
                {index === 0 ? (
                  <Stack direction="row" alignItems="center" spacing={1}>
                    {row.children && (
                      <IconButton sx={{ padding: '2px' }} onClick={() => toggleAllRows(row.id)}>
                        {openRows[row.id] ? <ExpandMoreIcon /> : <KeyboardArrowRightIcon />}
                      </IconButton>
                    )}
                    {getIcon && getIcon(row)}
                    <Box>{rowRenderer ? rowRenderer(row, level) : String(row[col.accessorKey as keyof T])}</Box>
                  </Stack>
                ) : (
                  <Box>{String(row[col.accessorKey as keyof T] || '')}</Box>
                )}
              </TableCell>
            ))}
        </TableRow>
        {openRows[row.id] && row.children && renderRows(row.children, level + 1)}
      </React.Fragment>
    ));
  };

  const cleanChildren = (data: T[]): T[] => {
    return data?.map((item) => {
      const newItem = { ...item };
      if (newItem.children && newItem.children.length === 0) {
        delete newItem.children;
      } else if (newItem.children) {
        newItem.children = cleanChildren(newItem.children);
      }
      return newItem;
    });
  };

  const currentData = useMemo(() => {
    const startIndex = pagination.pageIndex * pagination.pageSize;
    const endIndex = startIndex + pagination.pageSize;
    const cleanedData = cleanChildren(dataSource);
    return cleanedData.slice(startIndex, endIndex);
  }, [pagination, dataSource]);

  return (
    <Card variant="outlined" sx={{ px: 3, py: 2, pb: 1 }}>
      <Box sx={{ display: 'flex', justifyContent: 'start' }}>
        <Stack direction="row" spacing={1} alignItems="center">
          <Typography variant="subtitle2">{t('table.display')}</Typography>
          <Select
            size="small"
            value={pagination.pageSize}
            onChange={(event) => {
              setPagination((prev) => ({ ...prev, pageSize: Number(event.target.value) }));
            }}
          >
            {[10, 25, 50, 100].map((size) => (
              <MenuItem key={size} value={size}>
                {size}
              </MenuItem>
            ))}
          </Select>
          <Typography variant="subtitle2">{t('table.records_per_page')} </Typography>
        </Stack>
      </Box>

      {/* Table */}
      <TableContainer
        component={Paper}
        sx={{
          maxHeight: '450px',
          overflow: 'auto',
          overflowX: 'auto',
          boxShadow: 'none',
          width: '100%',
        }} // Xóa shadow của Paper và cho phép scroll ngang
      >
        <Table stickyHeader sx={{ minWidth: 'max-content' }}>
          <TableHead>
            <TableRow>
              {columns.map((col, index) => {
                if (col.hidden) return '';
                return (
                  <TableCell
                    key={index}
                    sx={{
                      px: 2,
                      height: '55px',
                      fontWeight: 500,
                      fontSize: '14px',
                    }}
                    style={{ minWidth: col.width || '150px' }}
                  >
                    {col.header}
                  </TableCell>
                );
              })}
            </TableRow>
          </TableHead>
          <TableBody>
            {isLoading
              ? [...Array(5)].map((_, index) => (
                  <TableRow key={index}>
                    <TableCell>
                      <Skeleton variant="text" width="100%" />
                    </TableCell>
                    <TableCell>
                      <Skeleton variant="text" width="100%" />
                    </TableCell>
                    <TableCell>
                      <Skeleton variant="text" width="100%" />
                    </TableCell>
                  </TableRow>
                ))
              : renderRows(currentData)}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Pagination */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', p: 2 }}>
        <Typography variant="subtitle2">
          {t('table.showing_page', {
            currentPage: dataSource.length > 0 ? pagination.pageIndex + 1 : 0,
            totalPages: Math.ceil(dataSource.length / pagination.pageSize),
          })}
        </Typography>
        <Pagination
          variant="outlined"
          shape="rounded"
          sx={{
            '& .MuiPaginationItem-root.Mui-selected': {
              color: 'primary.main',
              fontWeight: 'bold',
              borderColor: 'primary.main',
              backgroundColor: 'transparent',
            },
            '& .MuiPaginationItem-root.Mui-selected:hover': {
              backgroundColor: (theme) => theme.palette.primary.main, // Hover cho selected
              color: '#fff',
            },
          }}
          count={Math.ceil(dataSource.length / pagination.pageSize)}
          page={pagination.pageIndex + 1}
          onChange={(_, value) => {
            setPagination((prev) => ({ ...prev, pageIndex: value - 1 }));
          }}
        />
      </Box>
    </Card>
  );
};

export default HdsTreeTable;
