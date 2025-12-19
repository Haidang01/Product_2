import { MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { toast } from 'react-toastify';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import produceTransferDetailService from '@/api/services/produceTransferDetailService';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MoldModalState } from '@/@types/components/modal';
import { MRT_PaginationState } from 'material-react-table';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { HdsAdvancedSearchModal } from '@/components/modals';

const ProduceTransferDetailPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER_DETAIL.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
  });

  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);


  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});
  const externalForm = useForm();

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['produce-transfer-detail-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceTransferDetailService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const onChangeLocationFrom = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('warehouseCode');
    const location = await produceTransferDetailService.getLocation(warehouse);
    setFormFields((prev) =>
      prev.map((x) => {
        if (x.property === 'fromLocationCode') {
          return {
            ...x,
            options: location,
          };
        }
        return x;
      }),
    );
  };
  const onChangeLocationTo = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('destinationCode');
    const location = await produceTransferDetailService.getLocation(warehouse);
    setFormFields((prev) =>
      prev.map((x) => {
        if (x.property === 'toLocationCode') {
          return {
            ...x,
            options: location,
          };
        }
        return x;
      }),
    );
  };

  const getOnChangeHandler = (property: string) => {
    switch (property) {
      case 'warehouseCode':
        return onChangeLocationFrom;
      case 'destinationCode':
        return onChangeLocationTo;
      default:
        return undefined;
    }
  };

  const openUpsertModal = async (id?: string) => {
    const detail = await produceTransferDetailService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;
    const mappedFields = generateFormFields(fields || [], detail).map((field) => {
      return {
        ...field,
        onChange: getOnChangeHandler(field.property),
      };
    });
    setFormFields(mappedFields as unknown as HdsField[]);
    await onChangeLocationFrom(detail.warehouseCode as string);
    await onChangeLocationTo(detail.destinationCode as string);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };


  const buttonGroup: ButtonGroupItem[] = [
    {
      children: 'Quay về',
      color: 'primary',
      startIcon: <ArrowBackIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER.path),
    },
    {
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
  ];

  const handleUpsert = async (data: FieldValues) => {
    const response = await produceTransferDetailService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      refreshTableConfig();
      setSelectedEntityId(null);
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
            hasSelection
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Edit',
                icon: <MdOutlineEdit />,
                hidden: !hasPermission(screenCode, ACTIONS.Edit),
                onClick: (id: string) => openUpsertModal(id),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>

        <HdsManualDialog
          open={modalState.isEditOpen || modalState.isAddOpen}
          onOk={handleUpsert}
          externalForm={externalForm}
          title={modalState.isEditOpen ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          onCancel={() => {
            setSelectedEntityId(null);
            setFormFields([]);
            toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
          }}
          fields={formFields}
          maxWidth="lg"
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

export default ProduceTransferDetailPage;
