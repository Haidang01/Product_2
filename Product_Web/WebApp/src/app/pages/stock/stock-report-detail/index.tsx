import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import PAGE_ROUTES from '@/constants/routes/page';
import { FilterCriteria } from '@/@types';
import useFetchControl from '@/api/hooks/useFetchControl';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { useTranslation } from 'react-i18next';
import { MoldModalState } from '@/@types/components/modal';
import { MRT_PaginationState } from 'material-react-table';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import stockReportDetailService from '@/api/services/stockReportDetailService';
import { HdsAdvancedSearchModal } from '@/components/modals';

const StockReportDetailPage = () => {
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const [modalState, setModalState] = useState<MoldModalState>({
    isAdvancedSearchOpen: false,
  });

  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });


  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl('StockReportDetail');
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['stock-report-detail-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockReportDetailService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t('button.back'),
      color: 'primary',
      startIcon: <ArrowBackIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.STOCK.STOCK_REPORT_INVENTORY.path),
    },
    {
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
  ];

  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);

  return (
    <>
      <PageHelmet page="Giá bán" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={buttonGroup}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSViewTablePaginated
            pagination={pagination}
            setPagination={setPagination}
            // hasSelection
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
          />
        </Card>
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

export default StockReportDetailPage;
