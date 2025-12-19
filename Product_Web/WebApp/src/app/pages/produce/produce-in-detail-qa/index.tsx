import { MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { toast } from 'react-toastify';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import produceInDetailQAService from '@/api/services/produceInDetailQAService';
import PAGE_ROUTES from '@/constants/routes/page';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import useFetchControl from '@/api/hooks/useFetchControl';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import { MoldModalState } from '@/@types/components/modal';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { parseNumber } from '@/utils';

const ProduceInDetailQAPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();

  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_IN_DETAIL_QA.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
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

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});
  const externalForm = useForm();

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['mole-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceInDetailQAService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const onChangeLocation = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('warehouseCode');
    const location = await produceInDetailQAService.getLocation(warehouse);
    //externalForm.setValue('branchCode', branch || undefined);
    setFormFields((prev) =>
      prev.map((x) => {
        if (x.property === 'locationCode') {
          return {
            ...x,
            options: location,
          };
        }
        return x;
      }),
    );
  };
  const calculateQuantityCarton = () => {
    const quantity = parseNumber(externalForm.getValues('quantity'));
    const cartonPerPallet = parseNumber(externalForm.getValues('cartonPerPallet'));
    if (cartonPerPallet && quantity) {
      externalForm.setValue('quantityPallet', Math.ceil(quantity / cartonPerPallet));
    }
  };

  const getOnChangeHandler = (property: string) => {
    switch (property) {
      case 'warehouseCode':
        return onChangeLocation;
      default:
        return undefined;
    }
  };

  const openUpsertModal = async (id?: string) => {
    const detail = await produceInDetailQAService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;
    const mappedFields = generateFormFields(fields || [], detail).map((field) => {
      return {
        ...field,
        onChange: getOnChangeHandler(field.property),
        onInput: field.property === 'quantity' || field.property === 'cartonPerPallet' ? calculateQuantityCarton : field.onInput,
      };
    });
    setFormFields(mappedFields as unknown as HdsField[]);
    await onChangeLocation(detail.warehouseCode as string);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: 'Quay về',
      color: 'primary',
      startIcon: <ArrowBackIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_IN.path),
    },
    {
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
  ];
  const handleUpsert = async (data: FieldValues) => {
    const response = await produceInDetailQAService.upsert({ ...data, id: selectedEntityId || '0' });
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
      <PageHelmet page="Nhập TTSX trước QA" />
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
            actionButtons={[
              {
                label: 'Edit',
                hidden: !hasPermission(screenCode, ACTIONS.Edit),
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
          externalForm={externalForm}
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

export default ProduceInDetailQAPage;
