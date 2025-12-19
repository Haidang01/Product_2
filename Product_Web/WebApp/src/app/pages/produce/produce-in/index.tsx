import { MdDelete, MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { useTheme } from '@mui/material';
import { ACTIONS, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import { downloadFileFromBase64, fileToBase64, parseNumber, printPdfFromBase64, showSweetAlert } from '@/utils';
import FileUploadModal from '@/components/modals/FileUploadModal';
import { toast } from 'react-toastify';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import produceInService from '@/api/services/produceInService';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MRT_PaginationState } from 'material-react-table';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { HDSViewTablePaginated } from '@/components/ui';
import { HdsAdvancedSearchModal } from '@/components/modals';
import { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { useTranslation } from 'react-i18next';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { ClassificationEnum } from '@/constants/common';
import saleOrderService from '@/api/services/saleOrderService';
import PrintOutlinedIcon from '@mui/icons-material/PrintOutlined';
import PrintLabelModal from './components/PrintLabelModal';
const ProduceInPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const externalForm = useForm();
  const screenCode = PAGE_ROUTES.PRODUCE.PRODUCE_IN.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['produce-in-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => produceInService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });
  const [modalState, setModalState] = useState<Record<string, boolean>>({});

  const toggleModal = (key: string, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [key]: isOpen }));
  };

  const handleDownloadTemplate = async () => {
    const base64 = await produceInService.downloadTemplate();
    downloadFileFromBase64(base64, 'produceIn.xlsx');
  };

  const handleUploadFile = async (selectedFile: File | null) => {
    if (selectedFile) {
      const base64Data = await fileToBase64(selectedFile);
      const response = await produceInService.uploadFile(base64Data);
      if (response.success) {
        refreshDataSource();
        toggleModal('isUploadOpen', false);
        toast.success(t('message.upload_file_success'));
      }
    }
  };

  const onChangeLocation = async (warehouseCode?: string) => {
    const warehouse = warehouseCode || externalForm.getValues('warehouseCode');
    const location = await produceInService.getLocation(warehouse);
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

  const getOnChangeHandler = (property: string) => {
    switch (property) {
      case 'productCode':
        return onChangeProduct;
      case 'warehouseCode':
        return onChangeLocation;
      default:
        return undefined;
    }
  };

  const openUpsertModal = async (id?: string) => {
    const detail = await produceInService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;

    const mappedFields = generateFormFields(fields || [], detail).map((field) => {
      let hidden = field.hidden;
      const classification = detail.id ? detail.classification : ClassificationEnum.External;
      if (field.property === 'so' || field.property === 'branchCode') {
        hidden = classification === ClassificationEnum.External;
      }
      if (field.property === 'classification' && !detail.id) {
        field.value = ClassificationEnum.External;
        field.options = field.options?.filter((option) => option.value !== ClassificationEnum.Internal);
      }
      // if (field.property === 'quantityPerCarton') {
      //   field.value = String(detail.quantityPerCarton);
      // }
      // if (field.property === 'quantityCarton') {
      //   field.value = String((detail.quantity as number) / (detail.quantityPerCarton as number) || 0);
      // }
      return {
        ...field,
        hidden,
        onChange: getOnChangeHandler(field.property),
        onInput: field.property === 'quantity' || field.property === 'cartonPerPallet' ? calculateQuantityCarton : field.onInput,
      };
    });
    setFormFields(mappedFields as unknown as HdsField[]);
    await onChangeLocation(detail.warehouseCode as string);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  const actionButtons: ButtonGroupItem[] = [
    {
      children: 'Tìm kiếm',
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
      children: t('button.print'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Print),
      startIcon: <PrintOutlinedIcon fontSize="small" />,
      onClick: () => toggleModal('PrintLabel', true),
    },
    {
      children: 'Danh sách nhập thực tế',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.ViewDetail),
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_IN_DETAIL.path),
    },
    {
      children: 'Danh sách nhập trước QA',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.ViewDetailQA),
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.PRODUCE.PRODUCE_IN_DETAIL_QA.path),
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
        const response = await produceInService.deleteById(id);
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
    const response = await produceInService.upsert({ ...data, id: selectedEntityId || '0' });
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

  const handlePrintLabel = async (data: any) => {
    const response = await produceInService.printLabel(data);
    printPdfFromBase64(response);
    toggleModal('PrintLabel', false);
  };

  return (
    <>
      <PageHelmet page="Nhập thực tế sản xuất" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={actionButtons}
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
      <HdsAdvancedSearchModal
        setSearchCriteria={setSearchCriteria}
        listItem={tableColumns}
        isOpen={modalState.isAdvancedSearchOpen}
        onClose={() => toggleModal('isAdvancedSearchOpen', false)}
      />

      {modalState.PrintLabel && (
        <PrintLabelModal
          handleSubmit={handlePrintLabel}
          title="In tem pallet"
          open={modalState.PrintLabel}
          onClose={() => toggleModal('PrintLabel', false)}
        />
      )}
    </>
  );
};

export default ProduceInPage;
