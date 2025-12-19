import { MdDelete, MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { toast } from 'react-toastify';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import stockTransferService from '@/api/services/stockTransferService';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import { downloadFileFromBase64, fileToBase64, showSweetAlert } from '@/utils';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import { FileUploadModal, HdsAdvancedSearchModal } from '@/components/modals';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import { MoldModalState } from '@/@types/components/modal';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';

const StockTransferPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const screenCode = PAGE_ROUTES.STOCK.STOCK_TRANSFER_DETAIL.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const externalForm = useForm();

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

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['stock-transfer-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockTransferService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const onChangeLocationFrom = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('warehouseCode');
    const location = await stockTransferService.getLocation(warehouse);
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
    const location = await stockTransferService.getLocation(warehouse);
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
    const detail = await stockTransferService.getDetail(id || '0');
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

  const handleDownloadTemplate = async () => {
    const base64 = await stockTransferService.downloadTemplate();
    downloadFileFromBase64(base64, 'stocktransfer.xlsx');
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      //onClick: handleOpenAddModal,
    },
    {
      children: t('button.add'),
      color: 'primary',
      startIcon: <AddOutlinedIcon fontSize="small" />,
      onClick: () => openUpsertModal(),
    },
    {
      children: t('button.download_template'),
      color: 'primary',
      startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
      onClick: handleDownloadTemplate,
    },
    {
      children: t('button.upload_file'),
      color: 'primary',
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => toggleModal('isUploadOpen', true),
    },
    {
      children: 'Danh sách nhập thực tế',
      color: 'primary',
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.STOCK.STOCK_TRANSFER_DETAIL.path),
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
        const response = await stockTransferService.deleteById(id);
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
    const response = await stockTransferService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      setSelectedEntityId(null);
      refreshDataSource();
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
      toast.success(t('message.save_success'));
    }
  };

  const handleUploadFile = async (uploadFile: File | null) => {
    if (uploadFile) {
      const base64Data = await fileToBase64(uploadFile);
      const response = await stockTransferService.uploadFile(base64Data);
      if (response.success) {
        refreshDataSource();
        toggleModal('isUploadOpen', false);
        toast.success(t('message.upload_file_success'));
      }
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
            // hasSelection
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
              {
                label: 'Delete',
                hidden: !hasPermission(screenCode, ACTIONS.Delete),
                icon: <MdDelete />,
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
          maxWidth="md"
        />

        <FileUploadModal
          open={modalState.isUploadOpen}
          onCancel={() => toggleModal('isUploadOpen', false)}
          onOk={handleUploadFile}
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

export default StockTransferPage;
