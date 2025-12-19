import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import produceCommandProgressService from '@/api/services/produceInstructionProgressService';
import PAGE_ROUTES from '@/constants/routes/page';
import { FilterCriteria } from '@/@types';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import useFetchControl from '@/api/hooks/useFetchControl';
import HDSViewTablePaginated, { GetCellStyles, getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { format, subDays } from 'date-fns';
import ProduceInstructionProgressDetail from './components/ProduceInstructionProgressDetail';
import ProduceInstructionProgressDetailProduceIn from './components/ProduceInstructionProgressDetailProduceIn';
import { useTheme } from '@mui/material';
import { FiPackage, FiBarChart2 } from 'react-icons/fi';
const ProduceInstructionProgressPage = () => {
  const theme = useTheme();
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION_PROGRESS.screenCode;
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

  const [produceCommandProgressDetail, setProduceInstructionProgressDetail] = useState<Record<string, unknown>[]>([]);
  const [produceCommandProgressDetailProduceIn, setProduceInstructionProgressDetailProduceIn] = useState<
    Record<string, unknown>[]
  >([]);
  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const defaultStartDate = format(subDays(new Date(), 30), 'yyyy-MM-dd');
  const defaultEndDate = format(new Date(), 'yyyy-MM-dd');
  const defaultSearch = {
    ItemCode1: 'startDate',
    Negation1: 'false',
    Comparison1: 'Equal',
    ItemValue1: defaultStartDate,

    ItemCode2: 'endDate',
    Negation2: 'false',
    Comparison2: 'Equal',
    ItemValue2: defaultEndDate,
  };
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>(defaultSearch);

  const { data: dataSource, isLoading } = useQuery({
    queryKey: ['produce-command-progress-list', pagination.pageIndex, pagination.pageSize, searchCriteria],
    queryFn: () => produceCommandProgressService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: Object.keys(searchCriteria).length > 0,
  });

  //```````````````````````````SearchArea``````````````````````````````````````//
  const actionButtons: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    // {
    //   children: t('button.actual_import_list'),
    //   color: 'primary',
    //   startIcon: <ArrowForwardIcon fontSize="small" />,
    //   onClick: () => navigate(PAGE_ROUTES.STOCK.STOCK_REPORT_DETAIL.path),
    // },
  ];

  const handleOpenDetailModal = async (mode: string) => {
    const produceCommandProgressDetail = await produceCommandProgressService.getDetail(mode || '');
    setProduceInstructionProgressDetail(produceCommandProgressDetail);
    toggleModal('isDetailOpen', true);
  };

  const handleOpenDetailProduceInModal = async (mode: string) => {
    const produceCommandProgressDetailProduceIn = await produceCommandProgressService.getDetailProduceIn(mode || '');
    setProduceInstructionProgressDetailProduceIn(produceCommandProgressDetailProduceIn);
    toggleModal('isDetailOpenProduceIn', true);
  };

  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  const getCellStyles: GetCellStyles = (columnId: string, rowData: Record<string, unknown>) => {
    const endQty = Number(rowData.endQty?.toString().replace(/,/g, '') || '0');
    const stockMin = Number(rowData.quantityStockMin?.toString().replace(/,/g, '') || '0');
    const stockMax = Number(rowData.quantityStockMax?.toString().replace(/,/g, '') || '0');
    if (columnId === 'endQty' && (endQty < stockMin || endQty > stockMax)) {
      return { backgroundColor: 'error.main', color: 'white' };
    }
    return { backgroundColor: 'inherit', color: 'inherit' };
  };
  return (
    <>
      <PageHelmet page="Tồn kho" />
      <Stack spacing={3}>
        <SearchArea
          buttonGroup={actionButtons}
          searchSection={
            <SearchSection
              fields={[
                {
                  label: 'Ngày bắt đầu',
                  property: 'startDate',
                  value: defaultStartDate,
                  type: 'date',
                  width: '250',
                  required: true,
                },
                {
                  label: 'Ngày kết thúc',
                  property: 'endDate',
                  value: defaultEndDate,
                  type: 'date',
                  width: '250',
                  required: true,
                },
                // {
                //   label: 'Sản phẩm',
                //   property: 'productCode',
                //   value: '',
                //   type: 'autocomplete',
                //   width: '250',
                // },
              ]}
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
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
                label: 'Chi tiết tiến độ theo từng sản phẩm',
                icon: <FiBarChart2 />,
                onClick: (soNo: string) => handleOpenDetailModal(soNo),
                color: theme.palette.primary.main,
              },
              {
                label: 'Chi tiết nhập thực tế sản xuất',
                icon: <FiPackage />,
                onClick: (soNo: string) => handleOpenDetailProduceInModal(soNo),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>

        <ProduceInstructionProgressDetail
          listData={produceCommandProgressDetail}
          title="Chi tiết tiến độ theo từng sản phẩm"
          open={modalState['isDetailOpen']}
          onClose={() => toggleModal('isDetailOpen', false)}
        />
        <ProduceInstructionProgressDetailProduceIn
          listData={produceCommandProgressDetailProduceIn}
          title="Chi tiết nhập thực tế sản xuất"
          open={modalState['isDetailOpenProduceIn']}
          onClose={() => toggleModal('isDetailOpenProduceIn', false)}
        />
      </Stack>

      <HdsAdvancedSearchModal
        setSearchCriteria={setSearchCriteria}
        listItem={tableColumns}
        isOpen={modalState['isAdvancedSearchOpen']}
        onClose={() => toggleModal('isAdvancedSearchOpen', false)}
      />
    </>
  );
};

export default ProduceInstructionProgressPage;
