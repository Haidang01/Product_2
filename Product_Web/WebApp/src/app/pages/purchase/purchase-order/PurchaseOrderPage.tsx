import { useEffect, useMemo, useCallback, lazy, Suspense } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useForm, FieldValues } from 'react-hook-form';
import { MdOutlineSearch, MdOutlineEdit, MdDelete } from 'react-icons/md';
import { Card, Stack, useTheme, CircularProgress, Box } from '@mui/material';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { toast } from 'sonner';
import { usePermissionStore } from '@/app/store';
import { globalLoading } from '@/app/store';
import purchaseOrderService from '@/shared/api/services/purchaseOrderService';
import { saleOrderService } from '@/shared/api';
import { PageHelmet, FileUploadModal, HdsManualDialog, HdsAdvancedSearchModal, mapTableConfigToUi, HDSTablePaginated } from '@/shared/components';
import { ButtonGroupItem, SearchArea, SearchSection } from '@/shared/components/business';
import PAGE_ROUTES from '@/shared/constants/page';
import { useModals, usePagination, useSearch, useFormData } from '@/shared/hooks/useSimpleState';
import { useServiceHooks } from '@/shared/hooks/api';
import { ACTIONS, HdsField } from '@/shared/types';
import { downloadFileFromBase64, fileToBase64, generateFormFields, showSweetAlert, generateSelectSectionOptions } from '@/shared/utils';
import { parseNumber } from '@/shared/utils/stringUtils';
import { ClassificationEnum, EMPTY_GUID } from '@/shared/constants';
import { printPdfFromBase64 } from '@/shared/utils/fileUtils';

const PrintLabelModal = lazy(() => import('./components/PrintLabelModal'));



const PurchaseOrderPage = () => {
  const theme = useTheme();
  const { t, i18n } = useTranslation();
  const navigate = useNavigate();
  const externalForm = useForm();
  const screenCode = PAGE_ROUTES.PURCHASE.PURCHASE_ORDER.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  const [printFormFields, setPrintFormFields] = useState<HdsField[]>([
    {
      label: 'Mã đơn mua nguyên vật liệu',
      property: 'poNo',
      value: '',
      type: 'autocomplete',
      placeholder: 'Mã đơn mua nguyên vật liệu',
      required: true,
    },
  ]);

  // Simple Hooks
  const modals = useModals();
  const pagination = usePagination();
  const search = useSearch();
  const form = useFormData();

  const {
    search: createSearchHook,
    upsert,
    control,
    delete: deleteData,
    downloadTemplate,
    uploadFile,
  } = useServiceHooks({
    service: purchaseOrderService,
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

  const handleDownloadTemplate = useCallback(() => {
    downloadTemplate.mutate(undefined, {
      onSuccess: (base64: string) => {
        downloadFileFromBase64(base64, t('purchaseOrder.fileName'));
      }
    });
  }, [downloadTemplate, t]);

  const handleExportData = useCallback(async () => {
    const base64 = await purchaseOrderService.exportData(dataSource?.data || []);
    downloadFileFromBase64(base64, t('purchaseOrder.fileName'));
  }, [dataSource, t]);

  const handleUploadFile = useCallback(
    async (selectedFile: File | null) => {
      if (selectedFile) {
        try {
          const base64Data = await fileToBase64(selectedFile);
          uploadFile.mutate(base64Data, {
            onSuccess: () => {
              modals.close('upload');
            }
          });
        } catch (error) {
          toast.error(t('message.uploadError'));
        }
      }
    },
    [uploadFile, modals, t]
  );

  const calculateAmount = useCallback(() => {
    const price = parseNumber(externalForm.getValues('price'));
    const quantityPlan = parseNumber(externalForm.getValues('quantityPlan'));
    calculateQuantityCarton();
    if (price && quantityPlan) {
      const amount = price * quantityPlan;
      externalForm.setValue('amount', amount);
      externalForm.setValue('quantityRemain', quantityPlan);
      externalForm.setValue('quantityReal', 0);
    }
  }, [externalForm]);

  const calculateQuantityCarton = useCallback(() => {
    const quantityPlan = parseNumber(externalForm.getValues('quantityPlan'));
    const quantityPerCarton = parseNumber(externalForm.getValues('cartonPerPallet'));
    if (quantityPerCarton && quantityPlan) {
      externalForm.setValue('quantityPallet', Math.ceil(quantityPlan / quantityPerCarton));
    }
  }, [externalForm]);

  const purchasePrice = useCallback(async () => {
    const price = await purchaseOrderService.getPrice(externalForm.getValues());
    externalForm.setValue('price', price || '');
  }, [externalForm]);

  const onChangeClassification = useCallback(async (value: string) => {
    const isInternal = value === ClassificationEnum.Internal;
    form.setFields(form.fields.map((field) => {
      if (field.property === 'soNo' || field.property === 'branchCode') {
        return { ...field, hidden: !isInternal };
      }
      return field;
    }));
  }, [form]);

  const onChangeProduct = useCallback(async (value: string) => {
    const detail = await saleOrderService.getProductCode(value || '0');
    if (detail != null) {
      externalForm.setValue('cartonPerPallet', detail.cartonPerPallet);
      calculateQuantityCarton();
      purchasePrice();
    }
  }, [externalForm, calculateQuantityCarton, purchasePrice]);

  const onChangeSo = useCallback(async () => {
    const so = externalForm.getValues('soNo');
    const branch = await purchaseOrderService.getBranchCode(so);
    form.setFields(form.fields.map((x) => {
      if (x.property === 'branchCode') {
        return {
          ...x,
          options: branch,
        };
      }
      return x;
    }));
  }, [externalForm, form]);

  const onChangeBranchCode = useCallback(async (brandCode: string) => {
    const so = externalForm.getValues('soNo');
    if (!so || !brandCode) {
      return;
    }
    const productMaterialCombobox = await purchaseOrderService.listProductMaterial(so, brandCode);
    form.setFields(form.fields.map((x) => {
      if (x.property === 'productCode') {
        return {
          ...x,
          options: productMaterialCombobox,
        };
      }
      return x;
    }));
  }, [externalForm, form]);

  const getOnChangeHandler = useCallback((property: string) => {
    switch (property) {
      case 'type':
        return onChangeClassification;
      case 'soNo':
        return onChangeSo;
      case 'branchCode':
        return onChangeBranchCode;
      case 'productCode':
        return onChangeProduct;
      case 'supplierCode':
      case 'orderDate':
        return purchasePrice;
      default:
        return undefined;
    }
  }, [onChangeClassification, onChangeSo, onChangeBranchCode, onChangeProduct, purchasePrice]);

  const openUpsertModal = useCallback(
    async (id?: string, rowData?: Record<string, unknown>) => {
      if (rowData?.statusCode == 'Issued') {
        toast.error('Đơn hàng đã phát hành');
        return;
      }

      try {
        globalLoading.show(t('loading'));
        const detail = await purchaseOrderService.getDetail(id || EMPTY_GUID);

        const fields = detail.id
          ? control.data?.formUpdateConfig
          : control.data?.formInsertConfig;

        const mappedFields = generateFormFields(fields || [], detail).map(
          (field) => {
            let hidden = field.hidden;
            const classification = detail.id ? detail.type : ClassificationEnum.External;

            if (field.property === 'status' && !detail.id) {
              hidden = true;
            }

            if (field.property === 'soNo' || field.property === 'branchCode') {
              hidden = classification === ClassificationEnum.External;
            }

            return {
              ...field,
              disabled: field.property === 'type' && detail.id ? true : field.disabled,
              hidden,
              onInput:
                field.property === 'price' ||
                  field.property === 'quantityPlan' ||
                  field.property === 'cartonPerPallet'
                  ? calculateAmount
                  : undefined,
              onChange: getOnChangeHandler(field.property),
            };
          }
        );

        form.setForm(
          detail.id as string,
          detail,
          mappedFields as unknown as HdsField[]
        );
        modals.open(detail.id ? 'edit' : 'add');
        globalLoading.hide();
      } catch (error) {
        globalLoading.hide();
        toast.error(t('message.genericError'));
      }
    },
    [control, form, modals, calculateAmount, getOnChangeHandler, t]
  );

  const openPrintModal = useCallback(async () => {
    const poNos = await purchaseOrderService.getPO();
    setPrintFormFields(printFormFields.map((x) => ({ ...x, options: poNos })));
    modals.open('print');
  }, [modals, printFormFields]);

  const handleCloseForm = useCallback(() => {
    form.resetForm();
    modals.close('add');
    modals.close('edit');
  }, [form, modals]);

  const buttonGroup: ButtonGroupItem[] = useMemo(
    () => [
      {
        children: t('button.search'),
        color: 'primary',
        startIcon: <MdOutlineSearch fontSize="small" />,
        onClick: () => modals.open('advancedSearch'),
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
        onClick: () => modals.open('upload'),
      },
      {
        children: t('button.export'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.ExportData),
        startIcon: <FileUploadOutlinedIcon fontSize="small" />,
        onClick: handleExportData,
      },
      {
        children: t('button.print'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.Print),
        startIcon: <FileUploadOutlinedIcon fontSize="small" />,
        onClick: openPrintModal,
      },
      {
        children: t('button.print_label'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.Print),
        startIcon: <FileUploadOutlinedIcon fontSize="small" />,
        onClick: () => modals.open('printLabel'),
      },
      {
        children: t('button.order_history'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.View),
        startIcon: <ArrowForwardIcon fontSize="small" />,
        onClick: () => navigate(PAGE_ROUTES.PURCHASE.ORDER_HISTORY.path),
      },
    ],
    [
      t,
      hasPermission,
      screenCode,
      modals,
      openUpsertModal,
      handleDownloadTemplate,
      handleExportData,
      openPrintModal,
      navigate,
    ]
  );

  const handleDelete = useCallback(
    async (id: string) => {
      showSweetAlert({
        title: t('alert.are_you_sure'),
        text: t('alert.cannot_undo'),
        icon: 'warning',
        confirmButtonText: t('alert.confirm_delete'),
        cancelButtonText: t('alert.cancel_delete'),
        onConfirm: () => {
          deleteData.mutate([id]);
        },
      });
    },
    [t, deleteData]
  );

  const handleUpsert = useCallback(
    async (data: FieldValues) => {
      upsert.mutate({ ...data, id: form.selectedId || EMPTY_GUID }, {
        onSuccess: () => {
          handleCloseForm();
        }
      });
    },
    [upsert, form.selectedId, handleCloseForm]
  );

  const handleDownloadPrint = useCallback(async (data: FieldValues) => {
    const base64 = await purchaseOrderService.downloadPrint(data.poNo);
    downloadFileFromBase64(base64, 'PurchaseOrderPrint.xlsx');
    modals.close('print');
  }, [modals]);

  const handlePrintLabel = useCallback(async (data: any) => {
    const response = await purchaseOrderService.printLabel(data);
    printPdfFromBase64(response);
    modals.close('printLabel');
  }, [modals]);

  useEffect(() => {
    control.refetch();
  }, [i18n.language]);

  const tableColumns = useMemo(
    () => mapTableConfigToUi(control.data?.tableConfig),
    [control]
  );

  return (
    <>
      <PageHelmet title={t('purchaseOrder.title')} />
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
                onClick: (id: string) => handleDelete(id),
                color: theme.palette.error.main,
              },
            ]}
          />
        </Card>

        <FileUploadModal
          okLoading={uploadFile.isPending}
          open={modals.isOpen('upload')}
          onCancel={() => modals.close('upload')}
          onOk={handleUploadFile}
        />

        <HdsManualDialog
          externalForm={externalForm}
          open={modals.isOpen('edit') || modals.isOpen('add')}
          onOk={handleUpsert}
          title={modals.isOpen('edit') ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          okLoading={upsert.isPending}
          onCancel={handleCloseForm}
          fields={form.fields}
          maxWidth="lg"
        />

        <HdsManualDialog
          open={modals.isOpen('print')}
          onOk={handleDownloadPrint}
          title={t('button.print')}
          onCancel={() => modals.close('print')}
          fields={printFormFields}
          size={1}
          maxWidth="xs"
        />
      </Stack>
      <HdsAdvancedSearchModal
        setSearchCriteria={search.setCriteria}
        listItem={tableColumns}
        isOpen={modals.isOpen('advancedSearch')}
        onClose={() => modals.close('advancedSearch')}
      />
      {modals.isOpen('printLabel') && (
        <Suspense
          fallback={
            <Box display="flex" justifyContent="center" alignItems="center" minHeight={200}>
              <CircularProgress size={24} />
            </Box>
          }
        >
          <PrintLabelModal
            handleSubmit={handlePrintLabel}
            title="In tem NVL"
            open={modals.isOpen('printLabel')}
            onClose={() => modals.close('printLabel')}
          />
        </Suspense>
      )}
    </>
  );
};

export default PurchaseOrderPage;
