import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import PAGE_ROUTES from '@/constants/routes/page';
import { FilterCriteria } from '@/@types';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MRT_PaginationState } from 'material-react-table';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { produceInstructionHistoryService } from '@/api/services';
import { MoldModalState } from '@/@types/components/modal';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { useTranslation } from 'react-i18next';

const ProduceInstructionHistoryPage = () => {
  const navigate = useNavigate();
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION.screenCode;
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const [modalState, setModalState] = useState<MoldModalState>({
    isAdvancedSearchOpen: false,
  });

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['mole-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceInstructionHistoryService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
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
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION.path),
    },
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


  return (
    <>
      <PageHelmet page="Lịch sử chỉ thị" />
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

export default ProduceInstructionHistoryPage;
