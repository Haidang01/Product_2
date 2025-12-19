import { MdDelete, MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import { downloadFileFromBase64, fileToBase64, parseNumber, showSweetAlert } from '@/utils';
import FileUploadModal from '@/components/modals/FileUploadModal';
import { toast } from 'react-toastify';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import purchaseInService from '@/api/services/purchaseInService';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MoldModalState } from '@/@types/components/modal';
import { MRT_PaginationState } from 'material-react-table';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import PAGE_ROUTES from '@/constants/routes/page';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { ClassificationEnum } from '@/constants/common';

const PurchaseInPage = () => {
  const theme = useTheme();
  const screenCode = PAGE_ROUTES.PURCHASE.PURCHASE_IN.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const [formFields, setFormFields] = useState<HdsField[]>([]);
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

  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['purchase-in-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => purchaseInService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });
  //```````````````````````````Modal``````````````````````````````````````//
  // const changeProduct = async (value: string) => {
  //   const branch = await purchaseInService.getBranchCode(value || '0');
  //   form.setValue('branchCode', branch.result);
  // };

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };
  const calculatePrice = () => {
    const quantity = parseNumber(externalForm.getValues('quantity'));
    const price = parseNumber(externalForm.getValues('unitPrice'));
    calculateQuantityCarton();
    if (quantity && price) {
      externalForm.setValue('price', quantity * price);
    }
  };
  const onChangeLocation = async () => {
    const warehouse = externalForm.getValues('warehouseCode');
    const location = await purchaseInService.getLocation(warehouse);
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

  const openUpsertModal = async (id?: string) => {
    const detail = await purchaseInService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;
    const mappedFields = generateFormFields(fields || [], detail).map((field) => {
      let hidden = field.hidden;
      let onChange;

      // Nếu là cập nhật thì lấy classification từ dữ liệu, nếu là thêm mới thì mặc định là External
      const classification = detail.id ? detail.classification : ClassificationEnum.External;

      // Ẩn PoNo nếu classification là "Internal" (trong kế hoạch)
      if (field.property === 'sO' || field.property === 'branchCode') {
        hidden = classification === ClassificationEnum.External;
      }

      // Nếu là thêm mới và field là classification, thì mặc định chọn "External"
      // và ẩn lựa chọn "Internal" để không cho chọn trong kế hoạch khi thêm
      if (field.property === 'classification' && !detail.id) {
        field.value = ClassificationEnum.External;
        field.options = field.options?.filter((option) => option.value !== ClassificationEnum.Internal);
      }

      if (field.property === 'warehouseCode') {
        onChange = onChangeLocation;
      }

      return {
        ...field,
        hidden,
        onInput: field.property === 'unitPrice' || field.property === 'quantity' || field.property === 'cartonPerPallet' ? calculatePrice : undefined,
        onChange,
      };
    });

    setFormFields(mappedFields as unknown as HdsField[]);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  //```````````````````````````Download/Upload``````````````````````````````````````//
  const handleDownloadTemplate = async () => {
    const base64 = await purchaseInService.downloadTemplate();
    downloadFileFromBase64(base64, 'PurchaseIn.xlsx');
  };

  const handleUploadFile = async (selectedFile: File | null) => {
    if (selectedFile) {
      const base64Data = await fileToBase64(selectedFile);
      const response = await purchaseInService.uploadFile(base64Data);
      if (response.success) {
        refreshDataSource();
        toggleModal('isUploadOpen', false);
        toast.success(t('message.upload_file_success'));
      }
    }
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: t('button.add'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Add),
      startIcon: <AddOutlinedIcon fontSize="small" />,
      onClick: () => openUpsertModal(),
    },
    {
      children: t('button.download_template'),
      hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
      color: 'primary',
      startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
      onClick: handleDownloadTemplate,
    },
    {
      children: t('button.upload_file'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.UploadData),
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => toggleModal('isUploadOpen', true),
    },
    {
      children: t('button.actual_import_list'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.ViewDetail),
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PURCHASE.PURCHASE_IN_DETAIL.path),
    },
    {
      children: t('button.qa_actual_import_list'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.ViewDetailQA),
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PURCHASE.PURCHASE_IN_DETAIL_QA.path),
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
        const response = await purchaseInService.deleteById(id);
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
    const response = await purchaseInService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      refreshDataSource();
      setSelectedEntityId(null);
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
      toast.success(t('message.save_success'));
    }
  };
  // const handleExportData = async () => {
  //   const response = await purchaseInService.exportData(listSearchData);
  //   if (response.success) {
  //     setProduceCommandId(null);
  //     handleSearch();
  //     setOpenModal((prev) => ({ ...prev, add: false, edit: false }));
  //     toast.success('Lưu thành công');
  //   }
  // };
  // const handleDownloadPrint = async (data: FieldValues) => {
  //   await purchaseInService.createTransfer(data.dateTransfer);
  //   setOpenModal((prev) => ({ ...prev, print: false }));
  // };
  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);

  return (
    <>
      <PageHelmet page="Nhập kho nguyên vật liệu" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={buttonGroup || []}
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

        <FileUploadModal
          open={modalState.isUploadOpen}
          onCancel={() => toggleModal('isUploadOpen', false)}
          onOk={handleUploadFile}
        />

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
    </>
  );
};

export default PurchaseInPage;
