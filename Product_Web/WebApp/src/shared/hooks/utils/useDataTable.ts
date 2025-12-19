import { useState, useCallback } from 'react';
import { GridPaginationModel, GridRowSelectionModel } from '@mui/x-data-grid';

/**
 * Hook for managing data table state (pagination, selection, etc.)
 */
export const useDataTable = (initialPageSize: number = 10) => {
  const [paginationModel, setPaginationModel] = useState<GridPaginationModel>({
    page: 0,
    pageSize: initialPageSize,
  });

  const [rowSelectionModel, setRowSelectionModel] = useState<GridRowSelectionModel>([]);

  const handlePaginationModelChange = useCallback((model: GridPaginationModel) => {
    setPaginationModel(model);
  }, []);

  const handleRowSelectionModelChange = useCallback((selectionModel: GridRowSelectionModel) => {
    setRowSelectionModel(selectionModel);
  }, []);

  const resetSelection = useCallback(() => {
    setRowSelectionModel([]);
  }, []);

  const resetPagination = useCallback(() => {
    setPaginationModel(prev => ({ ...prev, page: 0 }));
  }, []);

  return {
    paginationModel,
    rowSelectionModel,
    handlePaginationModelChange,
    handleRowSelectionModelChange,
    resetSelection,
    resetPagination,
    selectedIds: rowSelectionModel as string[],
    hasSelection: rowSelectionModel.length > 0,
  };
};
