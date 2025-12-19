import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { useTranslation } from 'react-i18next';
import useFetchControl from '@/api/hooks/useFetchControl';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { MRT_PaginationState } from 'material-react-table';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import PAGE_ROUTES from '@/constants/routes/page';
import { MdHistory, MdOutlineInventory } from 'react-icons/md';
import traceabilityService from '@/api/services/produceTraceabilityService';
import TraceabilityDetailModal from './components/TraceabilityDetailModal';

const TraceabilityPage = () => {
  const theme = useTheme();
  const screenCode = PAGE_ROUTES.TRACEABILITY.screenCode;
  const [dataSourceDetail, setDataSourceDetail] = useState<Record<string, unknown>[]>([]);
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const [modalState, setModalState] = useState<Record<string, boolean>>({});

  // toggle
  const toggleModal = (key: string, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [key]: isOpen }));
  };

  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['traceability-list', pagination.pageIndex, pagination.pageSize],
    placeholderData: keepPreviousData,
    queryFn: () => traceabilityService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    enabled: true,
  });

  const actionButtons: ButtonGroupItem[] = [
    {
      children: t('button.search'),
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

  const [columnsTableDetail, setColumnsTableDetail] = useState<Record<string, unknown>[]>([]);
  const [titleDetailModal, setTitleDetailModal] = useState<string>('');
  const openPurchaseInDetail = async (id: string, rowData?: Record<string, unknown>) => {
    toggleModal('detail', true);
    setTitleDetailModal('Lịch sử mua hàng');
    const { branchCode, soNo, batchNo } = rowData as { branchCode: string; soNo: string; batchNo: string };
    const detail = await traceabilityService.getPurchaseDetail(branchCode, soNo, batchNo);
    setDataSourceDetail(detail);
    setColumnsTableDetail([
      { accessorKey: 'poNo', header: 'Mã đơn hàng', type: 'text', width: '150px' },
      { accessorKey: 'soNo', header: 'Mã SO khách hàng', type: 'text', width: '150px' },
      { accessorKey: 'productCode', header: 'Mã sản phẩm', type: 'text', width: '150px' },
      { accessorKey: 'productName', header: 'Tên sản phẩm', type: 'text', width: '200px' },
      { accessorKey: 'batchNo', header: 'Batch No', type: 'text', width: '150px' },
      { accessorKey: 'lotNo', header: 'Số lot', type: 'text', width: '150px' },
      { accessorKey: 'quantity', header: 'Số lượng', type: 'text', width: '120px' },
      { accessorKey: 'quantityNg', header: 'Số lượng NG', type: 'text', width: '120px' },
      { accessorKey: 'remaining', header: 'Số lượng còn lại', type: 'text', width: '120px' },
      { accessorKey: 'price', header: 'Đơn giá', type: 'text', width: '150px' },
      { accessorKey: 'amount', header: 'Thành tiền', type: 'text', width: '150px' },
      { accessorKey: 'scanDate', header: 'Ngày nhập', type: 'text', width: '200px' },
      { accessorKey: 'warehouseCode', header: 'Mã kho', type: 'text', width: '150px' },
      { accessorKey: 'warehouseName', header: 'Tên kho', type: 'text', width: '200px' },
      { accessorKey: 'destinationCode', header: 'Mã kho đến', type: 'text', width: '150px' },
      { accessorKey: 'destinationName', header: 'Tên kho đến', type: 'text', width: '200px' },
      { accessorKey: 'supplierCode', header: 'Mã nhà cung cấp', type: 'text', width: '150px' },
      { accessorKey: 'supplierName', header: 'Tên nhà cung cấp', type: 'text', width: '200px' },
    ]);
  };
  const openProduceInDetail = async (id: string, rowData?: Record<string, unknown>) => {
    setTitleDetailModal('Lịch sử sản xuất');
    toggleModal('detail', true);
    const { branchCode, soNo, batchNo } = rowData as { branchCode: string; soNo: string; batchNo: string };
    const detail = await traceabilityService.getProduceInDetail(branchCode, soNo, batchNo);
    setDataSourceDetail(detail);
    setColumnsTableDetail([
      { accessorKey: 'woNo', header: 'Mã chỉ thị sản xuất', type: 'text', width: '150px' },
      { accessorKey: 'so', header: 'Mã SO khách hàng', type: 'text', width: '150px' },
      { accessorKey: 'productCode', header: 'Mã sản phẩm', type: 'text', width: '150px' },
      { accessorKey: 'productName', header: 'Tên sản phẩm', type: 'text', width: '200px' },
      { accessorKey: 'batchNo', header: 'Batch No', type: 'text', width: '150px' },
      { accessorKey: 'lotNo', header: 'Số lot', type: 'text', width: '150px' },
      { accessorKey: 'quantity', header: 'Số lượng', type: 'text', width: '120px' },
      { accessorKey: 'quantityNg', header: 'Số lượng NG', type: 'text', width: '120px' },
      { accessorKey: 'woDate', header: 'Ngày sản xuất', type: 'text', width: '200px' },
      { accessorKey: 'warehouseCode', header: 'Mã kho', type: 'text', width: '150px' },
      { accessorKey: 'machineCode', header: 'Máy', type: 'text', width: '150px' },
    ]);
  };

  return (
    <>
      <PageHelmet page={t('menu.traceability', { ns: 'sidebar' })} />
      <Stack spacing={3}>
        <SearchArea
          buttonGroup={actionButtons}
          searchSection={
            <SearchSection
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSViewTablePaginated
            pagination={pagination}
            setPagination={setPagination}
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource as any}
            actionButtons={[
              {
                label: t('button.viewProductionHistory'),
                icon: <MdHistory />,
                onClick: (id: string, rowData?: Record<string, unknown>) => openProduceInDetail(id, rowData),
                color: theme.palette.info.main,
              },
              {
                label: t('button.viewPurchaseHistory'),
                icon: <MdOutlineInventory />,
                onClick: (id: string, rowData?: Record<string, unknown>) => openPurchaseInDetail(id, rowData),
                color: theme.palette.secondary.main,
              },
            ]}
          />
        </Card>
      </Stack>

      <HdsAdvancedSearchModal
        setSearchCriteria={setSearchCriteria}
        listItem={tableColumns}
        isOpen={modalState.isAdvancedSearchOpen}
        onClose={() => toggleModal('isAdvancedSearchOpen', false)}
      />

      <TraceabilityDetailModal
        title={titleDetailModal}
        open={modalState['detail']}
        onClose={() => toggleModal('detail', false)}
        dataSource={dataSourceDetail}
        columns={columnsTableDetail}
      />
    </>
  );
};

export default TraceabilityPage;
