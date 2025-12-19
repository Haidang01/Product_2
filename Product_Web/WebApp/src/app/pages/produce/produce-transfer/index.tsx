import { MdDelete, MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { showSweetAlert } from '@/utils';
import { toast } from 'react-toastify';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import produceTransferService from '@/api/services/produceTransferService';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { MoldModalState } from '@/@types/components/modal';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';

const ProduceTransferPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
  });
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const externalForm = useForm();

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['produce-transfer-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceTransferService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const onChangeLocationFrom = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('warehouseCode');
    const location = await produceTransferService.getLocation(warehouse);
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
    const location = await produceTransferService.getLocation(warehouse);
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
    const detail = await produceTransferService.getDetail(id || '0');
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
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
    },
    {
      children: 'Danh sách nhập thực tế',
      color: 'primary',
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER_DETAIL.path),
    },
  ];

  const handleDelete = async (id: string) => {
    showSweetAlert({
      title: t('alert.are_you_sure'),
      text: t('alert.cannot_undo'),
      icon: 'warning',
      confirmButtonText: t('alert.confirm_delete'),
      cancelButtonText: t('alert.cancel_delete'),
      onConfirm: async () => {
        const response = await produceTransferService.deleteById(id);
        if (response.success) {
          refreshDataSource();
          toast.success(t('message.delete_success'));
        }
      },
      onCancel: () => {
        return;
      },
    });
  };

  const handleUpsert = async (data: FieldValues) => {
    const response = await produceTransferService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      refreshDataSource();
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
      <PageHelmet page="Chuyển kho theo chỉ thị" />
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
              {
                label: 'Delete',
                icon: <MdDelete />,
                hidden: !hasPermission(screenCode, ACTIONS.Delete),
                onClick: (id: string) => handleDelete(id),
                color: theme.palette.error.main,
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
      </Stack>
    </>
  );
};

export default ProduceTransferPage;
