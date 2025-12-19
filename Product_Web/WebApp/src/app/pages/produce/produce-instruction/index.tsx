import { MdDelete, MdOutlineEdit, MdOutlineSearch } from 'react-icons/md';
import { Card, Stack } from '@mui/material';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { useTheme } from '@mui/material';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { FieldValues, useForm } from 'react-hook-form';
import PrintOutlinedIcon from '@mui/icons-material/PrintOutlined';
import { MRT_PaginationState } from 'material-react-table';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { ButtonGroupItem, FileUploadModal, HdsManualDialog, HDSTablePaginated, mapTableConfigToUi, PageHelmet, SearchArea, SearchSection } from '@/shared/components';
import { ACTIONS, AutocompleteOption, HdsField } from '@/shared/types';
import { ClassificationEnum, SCREEN_CODES } from '@/shared/constants';
import useFetchControl from '@/shared/hooks/useFetchControl';
import produceInstructionService from '@/shared/api/services/produceInstructionService';
import { parseNumber } from '@/shared/utils/stringUtils';
import { saleOrderService } from '@/shared/api';
import { toast } from 'sonner';
import PAGE_ROUTES from '@/shared/constants/page';
import { generateFormFields, downloadFileFromBase64, fileToBase64, showSweetAlert, generateSelectSectionOptions } from '@/shared/utils';

export interface ListSelectOptionUpsert {
  typeOptions: AutocompleteOption[];
  productOptions: AutocompleteOption[];
  warehouseOptions: AutocompleteOption[];
  branchOptions: AutocompleteOption[];
  soOptions: AutocompleteOption[];
  quantityPerCartonOptions: AutocompleteOption[];
}

const ProduceInstructionPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const screenCode = SCREEN_CODES.PRODUCE.INSTRUCTION;
  const hasPermission = usePermissionStore((state: any) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const externalForm = useForm();
  const [produceTransferFormFields] = useState<HdsField[]>([
    {
      label: 'Chọn ngày',
      property: 'dateTransfer',
      value: '',
      type: 'date',
      placeholder: 'Chọn ngày',
      required: true,
    },
  ]);
  const [printFormFields, setPrintFormFields] = useState<HdsField[]>([
    {
      label: 'Wo',
      property: 'wo',
      value: '',
      type: 'autocomplete',
      placeholder: 'Wo',
      required: true,
    },
  ]);

  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const [modalState, setModalState] = useState<Record<string, boolean>>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isPrintOpen: false,
  });

  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = mapTableConfigToUi(tableConfig?.tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<Record<string, any>>({});

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['produce-command-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceInstructionService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });

  const toggleModal = (modalKey: string, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };
  //```````````````````````````Modal``````````````````````````````````````//
  const onChangeClassification = async (value: string) => {
    if (value == 'I') {
      setFormFields((x) =>
        x.map((x) => (x.property === 'so' || x.property === 'branchCode' ? { ...x, hidden: false } : x)),
      );
    } else {
      setFormFields((x) =>
        x.map((x) => (x.property === 'so' || x.property === 'branchCode' ? { ...x, hidden: true } : x)),
      );
    }
  };

  const calculateQuantityCarton = () => {
    debugger
    const quantity = parseNumber(externalForm.getValues('quantityPlan'));
    const quantityPerCarton = parseNumber(externalForm.getValues('cartonPerPallet'));
    if (quantityPerCarton && quantity) {
      externalForm.setValue('quantityPallet', Math.ceil(quantity / quantityPerCarton));
    }
  };
  const onChangeProduct = async (value: string) => {
    const detail = await saleOrderService.getProductCode(value || '0');
    if (detail != null) {
      externalForm.setValue('customerProductCode', detail.customerProductCode);
      externalForm.setValue('cartonPerPallet', detail.cartonPerPallet);
      calculateQuantityCarton();
      // setFormFields((x) =>
      //   x.map((x) =>
      //     x.property === 'quantityPerCarton'
      //       ? { ...x, options: detail.quantityPerCartonLs as AutocompleteOption[] }
      //       : x,
      //   ),
      // );
    }
  };
  const onChangeSo = async (value: string) => {
    //const so = externalForm.getValues('so');
    const branch = await produceInstructionService.getBranchCode(value);
    const products = await produceInstructionService.getProductListBySo(value);

    externalForm.setValue('branchCode', branch || undefined);
    externalForm.setValue('productCode', products || undefined);
    setFormFields((prev) =>
      prev.map((x) => {
        if (x.property === 'branchCode') {
          return {
            ...x,
            value: '',
            options: branch,
          };
        }
        if (x.property === 'productCode') {
          return {
            ...x,
            value: '',
            options: products,
          };
        }
        return x;
      }),
    );
  };

  const getOnChangeHandler = (property: string) => {
    switch (property) {
      case 'type':
        return onChangeClassification;
      case 'so':
        return onChangeSo;
      case 'productCode':
        return onChangeProduct;
      default:
        return undefined;
    }
  };

  const openUpsertModal = async (id?: string, rowData?: Record<string, unknown>) => {
    if (rowData?.statusCode == 'Issued') {
      toast.error('Đơn hàng đã phát hành');
      return;
    }
    const detail = await produceInstructionService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.formUpdateConfig : tableConfig?.formInsertConfig;
    const mappedFields = generateFormFields(fields || [], detail).map((field) => ({
      ...field,
      //value: field.property === 'cartonPerPallet' ? String(detail.cartonPerPallet) : field.value,
      hidden:
        field.property === 'so' || field.property === 'branchCode'
          ? detail.type === ClassificationEnum.External
          : field.property === 'status' && !detail.id
            ? true
            : field.hidden,
      disabled: field.property === 'type' && detail.id ? true : field.disabled,
      onChange: getOnChangeHandler(field.property),
      onInput: field.property === 'quantityPlan' || field.property === 'cartonPerPallet' ? calculateQuantityCarton : field.onInput,
    }));
    setFormFields(mappedFields as unknown as HdsField[]);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  //```````````````````````````Download/Upload``````````````````````````````````````//
  const handleDownloadTemplate = async () => {
    const base64 = await produceInstructionService.downloadTemplate();
    downloadFileFromBase64(base64, 'ProduceInstruction.xlsx');
  };
  const handleUploadFile = async (selectedFile: File | null) => {
    if (selectedFile) {
      const base64Data = await fileToBase64(selectedFile);
      const response = await produceInstructionService.uploadFile(base64Data);
      if (response.success) {
        refreshDataSource();
        toggleModal('isUploadOpen', false);
        toast.success('Upload file thành công');
      }
    }
  };

  const openPrintModal = async () => {
    const wo = await produceInstructionService.getWo();
    setPrintFormFields(printFormFields.map((x) => ({ ...x, options: wo })));
    toggleModal('isPrintOpen', true);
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
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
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
      children: 'Tạo dữ liệu chuyển kho',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.TransferByCommand),
      startIcon: <AddOutlinedIcon fontSize="small" />,
      onClick: () => toggleModal('isTransferOpen', true),
    },
    {
      children: 'Xuất dữ liệu',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.ExportData),
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => handleExportData(),
    },
    {
      children: 'In',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Print),
      startIcon: <PrintOutlinedIcon fontSize="small" />,
      //onClick: () => toggleModal('isPrintOpen', true),
      onClick: openPrintModal,
    },
    {
      children: 'Lịch sử chỉ thị sản xuất',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.HistoryProduce),
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION_HISTORY.path),
    },
  ];

  const handleDelete = async (id: string[]) => {
    showSweetAlert({
      title: t('alert.are_you_sure'),
      text: t('alert.cannot_undo'),
      icon: 'warning',
      confirmButtonText: t('alert.confirm_delete'),
      cancelButtonText: t('alert.cancel_delete'),
      onConfirm: async () => {
        const response = await produceInstructionService.deleteById(id);
        if (response) {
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
    const response = await produceInstructionService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      refreshDataSource();
      setSelectedEntityId(null);
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
      toast.success(t('message.save_success'));
    }
  };

  const handleExportData = async () => {
    if (dataSource?.totalRecords === 0) {
      toast.warning('Không có dữ liệu để Export');
      return;
    }
    const base64 = await produceInstructionService.exportData(dataSource!.data);
    downloadFileFromBase64(base64, 'ProduceInstructionExport.xlsx');
  };
  const handleDownloadPrint = async (data: FieldValues) => {
    const base64 = await produceInstructionService.printData(data.wo);
    downloadFileFromBase64(base64, 'ProduceInstructionPrint.xlsx');
    refreshDataSource();
    toggleModal('isPrintOpen', false);
  };
  const handleProduceTransfer = async (data: FieldValues) => {
    const response = await produceInstructionService.createTransfer(data.dateTransfer);
    if (response) {
      refreshDataSource();
      toast.success(t('message.save_success'));
      toggleModal('isTransferOpen', false);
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
      <PageHelmet title="Chỉ thị sản xuất" />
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
          <HDSTablePaginated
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
                onClick: (id: string, rowData?: Record<string, unknown>) => openUpsertModal(id, rowData),
                color: theme.palette.primary.main,
              },
              {
                label: 'Delete',
                icon: <MdDelete />,
                hidden: !hasPermission(screenCode, ACTIONS.Delete),
                onClick: (id: string[]) => handleDelete(id),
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
          title={modalState.isEditOpen ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          onCancel={() => {
            setSelectedEntityId(null);
            setFormFields([]);
            toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
          }}
          fields={formFields}
          externalForm={externalForm}
          maxWidth="md"
        />
        <HdsManualDialog
          open={modalState.isTransferOpen}
          onOk={handleProduceTransfer}
          title={'Upload dữ liệu'}
          onCancel={() => toggleModal('isTransferOpen', false)}
          fields={produceTransferFormFields}
          size={1}
          maxWidth="xs"
        />
        <HdsManualDialog
          open={modalState.isPrintOpen}
          onOk={handleDownloadPrint}
          title={'Upload dữ liệu'}
          onCancel={() => toggleModal('isPrintOpen', false)}
          fields={printFormFields}
          size={1}
          maxWidth="xs"
        />
      </Stack>
    </>
  );
};

export default ProduceInstructionPage;
