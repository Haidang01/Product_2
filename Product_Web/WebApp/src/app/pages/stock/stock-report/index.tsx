import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import stockReportService from '@/api/services/stockReportService';
import PAGE_ROUTES from '@/constants/routes/page';
import { FilterCriteria } from '@/@types';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import useFetchControl from '@/api/hooks/useFetchControl';
import HDSViewTablePaginated, { GetCellStyles, getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { MoldModalState } from '@/@types/components/modal';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { Visibility } from '@mui/icons-material';
import StockReportDetail from './components/StockReportDetail';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';

const StockReportPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const screenCode = PAGE_ROUTES.STOCK.STOCK_REPORT_INVENTORY.screenCode;
  //const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isDetailOpen: false,
    isAdvancedSearchOpen: false,
  });
  const [stockReportDetail, setStockReportDetail] = useState<Record<string, unknown>[]>([]);

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['stock-report-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockReportService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  //```````````````````````````SearchArea``````````````````````````````````````//
  const actionButtons: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: t('button.actual_import_list'),
      color: 'primary',
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.STOCK.STOCK_REPORT_DETAIL.path),
    },
  ];

  const handleOpenDetailModal = async (mode: string) => {
    const stockReportInventory = await stockReportService.getDetail(mode || '0');
    setStockReportDetail(stockReportInventory);
    toggleModal('isDetailOpen', true);
  };

  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);
  const getCellStyles: GetCellStyles = (columnId: string, rowData: Record<string, unknown>) => {
    const endQty = Number(rowData.endQty?.toString().replace(/,/g, '') || '0');
    const stockMin = Number(rowData.quantityStockMin?.toString().replace(/,/g, '') || '0');
    const stockMax = Number(rowData.quantityStockMax?.toString().replace(/,/g, '') || '0');
    if (columnId === 'endQty' && ((endQty < stockMin) || (endQty > stockMax))) {
      return { backgroundColor: 'error.main', color: 'white' };
    }
    return { backgroundColor: 'inherit', color: 'inherit' };
  };
  return (
    <>
      <PageHelmet page="Tồn kho" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setPagination={setPagination}
              setSearchCriteria={setSearchCriteria}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={actionButtons}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSViewTablePaginated
            getCellStyles={getCellStyles}
            pagination={pagination}
            setPagination={setPagination}
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Detail',
                icon: <Visibility />,
                onClick: (id: string) => handleOpenDetailModal(id),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>

        <StockReportDetail
          listData={stockReportDetail}
          title="Chi tiết tồn kho"
          open={modalState.isDetailOpen}
          onClose={() => toggleModal('isDetailOpen', false)}
        />
      </Stack>

      <HdsAdvancedSearchModal
        setSearchCriteria={setSearchCriteria}
        listItem={tableColumns}
        isOpen={modalState.isAdvancedSearchOpen}
        onClose={() => toggleModal('isAdvancedSearchOpen', false)}
      />
    </>
  );
};

export default StockReportPage;
