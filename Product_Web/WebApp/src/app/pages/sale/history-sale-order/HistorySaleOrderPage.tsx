import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { ButtonGroupItem, HdsAdvancedSearchModal, HDSTablePaginated, mapTableConfigToUi, PageHelmet, SearchArea, SearchSection } from '@/shared/components';
import PAGE_ROUTES from '@/shared/constants/page';
import { Card, Stack } from '@mui/material';
import { useModals, usePagination, useSearch } from '@/shared/hooks/useSimpleState';
import { useServiceHooks } from '@/shared/hooks/api';
import { generateSelectSectionOptions } from '@/shared/utils';
import saleOrderHistoryService from '@/shared/api/services/saleOrderHistoryService';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useMemo } from 'react';
import useFetchControl from '@/shared/hooks/useFetchControl';
import { SCREEN_CODES } from '@/shared/constants';

const HistorySaleOrderPage = () => {
  const navigate = useNavigate();
  const { t } = useTranslation();
  const modals = useModals();
  const pagination = usePagination();
  const search = useSearch();
  const { data: tableConfig } = useFetchControl(SCREEN_CODES.SALE.ORDER);

  const {
    search: createSearchHook,
    control,
  } = useServiceHooks({
    service: saleOrderHistoryService,
    options: {
      showLoading: true,
      showToast: true,
      enableControl: false
    }
  });

  const tableColumns = useMemo(
    () => mapTableConfigToUi(tableConfig?.tableConfig),
    [tableConfig]
  )

  const actionButtons = useMemo(() => [
    {
      children: t('button.back'),
      color: 'primary' as const,
      startIcon: <ArrowBackIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.SALE.SALE_ORDER.path),
    },
  ], [t, navigate]);

  const { data: dataSource, isLoading } = createSearchHook(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  );

  return (
    <>
      <PageHelmet title="History Sale Order" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={search.setCriteria}
              setPagination={pagination.setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={actionButtons}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSTablePaginated
            pagination={pagination.pagination}
            setPagination={pagination.setPagination}
            loading={isLoading || control.isLoading}
            columns={tableColumns}
            dataSource={dataSource}
          />
        </Card>

        <HdsAdvancedSearchModal
          setSearchCriteria={search.setCriteria}
          listItem={tableColumns}
          isOpen={modals.isOpen('advancedSearch')}
          onClose={() => modals.close('advancedSearch')}
        />
      </Stack>
    </>
  );
};

export default HistorySaleOrderPage;
