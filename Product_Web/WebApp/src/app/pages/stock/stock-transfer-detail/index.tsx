import { MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { toast } from 'react-toastify';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { FieldValues } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import stockTransferDetailService from '@/api/services/stockTransferDetailService';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MRT_PaginationState } from 'material-react-table';
import { useTranslation } from 'react-i18next';
import { MoldModalState } from '@/@types/components/modal';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { HdsAdvancedSearchModal } from '@/components/modals';

const StockTransferDetailPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const screenCode = PAGE_ROUTES.STOCK.STOCK_TRANSFER_DETAIL.screenCode;
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
  });

  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});


  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['mole-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockTransferDetailService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const openUpsertModal = async (id?: string) => {
    const detail = await stockTransferDetailService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;
    const mappedFields = generateFormFields(fields || [], detail);
    setFormFields(mappedFields as unknown as HdsField[]);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t("button.back"),
      color: 'primary',
      startIcon: <ArrowBackIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.STOCK.STOCK_TRANSFER.path),
    },
    {
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
  ];

  const handleUpsert = async (data: FieldValues) => {
    const response = await stockTransferDetailService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      setSelectedEntityId(null);
      refreshDataSource();
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
      toast.success(t('message.save_success'));
    }
  };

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
            actionButtons={[
              {
                label: 'Edit',
                icon: <MdOutlineEdit />,
                onClick: (id: string) => openUpsertModal(id),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>
        <HdsManualDialog
          open={modalState.isEditOpen || modalState.isAddOpen}
          onOk={handleUpsert}
          title={modalState.isEditOpen ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          onCancel={() => {
            setSelectedEntityId(null);
            setFormFields([]);
            toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
          }}
          fields={formFields}
          maxWidth="md"
        />

        <HdsAdvancedSearchModal
          setSearchCriteria={setSearchCriteria}
          listItem={tableColumns}
          isOpen={modalState.isAdvancedSearchOpen}
          onClose={() => toggleModal('isAdvancedSearchOpen', false)}
        />
      </Stack>
    </>
  );
};

export default StockTransferDetailPage;
