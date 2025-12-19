import { useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { MdOutlineSearch } from 'react-icons/md';
import { Card, Stack } from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';

import purchaseOrderHistoryService from '@/shared/api/services/purchaseOrderHistoryService';
import { PageHelmet, HdsAdvancedSearchModal, mapTableConfigToUi, HDSTablePaginated } from '@/shared/components';
import { ButtonGroupItem, SearchArea, SearchSection } from '@/shared/components/business';
import PAGE_ROUTES from '@/shared/constants/page';
import { useModals, usePagination, useSearch } from '@/shared/hooks/useSimpleState';
import { useServiceHooks } from '@/shared/hooks/api';
import { generateSelectSectionOptions } from '@/shared/utils';

const PurchaseOrderHistoryPage = () => {
  const { t, i18n } = useTranslation();
  const navigate = useNavigate();

  // Simple Hooks
  const modals = useModals();
  const pagination = usePagination();
  const search = useSearch();

  const {
    search: createSearchHook,
    control,
  } = useServiceHooks({
    service: purchaseOrderHistoryService,
    options: {
      showLoading: true,
      showToast: true,
    }
  });

  const { data: dataSource, isLoading } = createSearchHook(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  );

  const buttonGroup: ButtonGroupItem[] = useMemo(
    () => [
      {
        children: t('button.back'),
        color: 'primary',
        startIcon: <ArrowBackIcon fontSize="small" />,
        onClick: () => navigate(PAGE_ROUTES.PURCHASE.PURCHASE_ORDER.path),
      },
      {
        children: t('button.search'),
        color: 'primary',
        startIcon: <MdOutlineSearch fontSize="small" />,
        onClick: () => modals.open('advancedSearch'),
      },
    ],
    [t, navigate, modals]
  );

  useEffect(() => {
    control.refetch();
  }, [i18n.language]);

  const tableColumns = useMemo(
    () => mapTableConfigToUi(control.data?.tableConfig),
    [control]
  );

  return (
    <>
      <PageHelmet title={t('purchaseOrderHistory.title')} />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={search.setCriteria}
              setPagination={pagination.setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={buttonGroup}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSTablePaginated
            pagination={pagination.pagination}
            setPagination={pagination.setPagination}
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
          />
        </Card>
      </Stack>
      <HdsAdvancedSearchModal
        setSearchCriteria={search.setCriteria}
        listItem={tableColumns}
        isOpen={modals.isOpen('advancedSearch')}
        onClose={() => modals.close('advancedSearch')}
      />
    </>
  );
};

export default PurchaseOrderHistoryPage;
