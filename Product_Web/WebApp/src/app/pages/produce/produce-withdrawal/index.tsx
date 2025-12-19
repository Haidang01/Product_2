import { MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import useFetchControl from '@/api/hooks/useFetchControl';
import { useTranslation } from 'react-i18next';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import produceWithdrawalService from '@/api/services/produceWithdrawalService';
import { HDSViewTablePaginated } from '@/components/ui';
import { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { MRT_PaginationState } from 'material-react-table';
import PAGE_ROUTES from '@/constants/routes/page';

const ProduceWithdrawalPage = () => {
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_WITHDRAWAL.screenCode;

  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  //```````````````````````````View``````````````````````````````````````//
  const { t, i18n } = useTranslation();
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t("button.search"),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
    },
  ];
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['produce-with-drawl', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceWithdrawalService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);

  return (
    <>
      <PageHelmet page="Trích rút" />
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
            dataSource={dataSource} />
        </Card>
      </Stack>
    </>
  );
};

export default ProduceWithdrawalPage;
