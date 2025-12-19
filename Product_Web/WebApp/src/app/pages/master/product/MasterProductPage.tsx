import { useEffect, useMemo, useState } from 'react';
import { MdDelete, MdOutlineEdit, MdOutlineSearch } from 'react-icons/md';
import { Card, Stack } from '@mui/material';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { useTheme } from '@mui/material';
import { ACTIONS } from '@/shared/types';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import { downloadFileFromBase64, fileToBase64 } from '@/shared/utils';
import { useTranslation } from 'react-i18next';
import { usePermissionStore } from '@/app/store';
import { FileUploadModal, HdsManualDialog, HdsAdvancedSearchModal } from '@/shared/components';
import { ButtonGroupItem, SearchArea, SearchSection } from '@/shared/components/business';
import { PageHelmet, HDSTablePaginated, mapTableConfigToUi } from '@/shared/components/ui';
import PAGE_ROUTES from '@/shared/constants/page';
import { HdsField } from '@/shared/types';
import { generateFormFields, generateSelectSectionOptions } from '@/shared/utils';
// Import React Query hooks
import { 
  useProductSearch, 
  useProductControl, 
  useProductUpsert,
  useProductDelete,
  useProductUpload,
  useProductDownloadTemplate,
  useProductDownloadPrintTemplate,
  useProductUploadPrintLabel,
  useProductDetail
} from '@/shared/hooks/queries';

import { useModals, usePagination, useSearch, useFormData } from '@/shared/hooks/useSimpleState';
import { toast } from 'sonner';
import { EMPTY_GUID } from '@/shared/constants';
import { globalLoading } from '@/app/store';

const ProductPage = () => {
  const theme = useTheme();
  const screenCode = PAGE_ROUTES.MASTER.PRODUCT.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const modals = useModals();
  const pagination = usePagination();
  const search = useSearch();
  const form = useFormData();
  
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const { refetch: refetchDetail } = useProductDetail(
    selectedId || EMPTY_GUID, 
    !!selectedId
  );

  // React Query hooks
  const { data: tableConfig, refetch: refreshTableConfig } = useProductControl();
  const upsertMutation = useProductUpsert();
  const deleteMutation = useProductDelete();
  const uploadMutation = useProductUpload();
  const downloadTemplateMutation = useProductDownloadTemplate();
  const downloadPrintTemplateMutation = useProductDownloadPrintTemplate();
  const uploadPrintLabelMutation = useProductUploadPrintLabel();

  const handleUpsert = async () => {
    if (form.formData) {
      globalLoading.show('Đang lưu...');
      upsertMutation.mutate(form.formData, {
        onSuccess: () => {
          globalLoading.hide();
          refreshTableConfig();
          refreshDataSource();
          handleCloseForm();
          toast.success('Thành công!');
        },
        onError: () => {
          globalLoading.hide();
          toast.error('Có lỗi xảy ra!');
        }
      });
    }
  };

  const handleDelete = async (id: string) => {
    globalLoading.show('Đang xóa...');
    deleteMutation.mutate([id], {
      onSuccess: () => {
        globalLoading.hide();
        refreshDataSource();
        toast.success('Xóa thành công!');
      },
      onError: () => {
        globalLoading.hide();
        toast.error('Có lỗi xảy ra khi xóa!');
      }
    });
  };

  const handleCloseForm = () => {
    form.resetForm();
    modals.close('add');
    modals.close('edit');
  };
  
    const tableColumns = useMemo(
        () => mapTableConfigToUi(tableConfig?.tableConfig),
        [tableConfig]
    )

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useProductSearch(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  );

  const onChangeClassification = async (value: string) => {
    if (value == 'M') {
      form.setFields((x: any) => x.map((x: any) => (x.property === 'mold' ? { ...x, readOnly: true } : x)));
    } else {
      form.setFields((x: any) => x.map((x: any) => (x.property === 'mold' ? { ...x, readOnly: false } : x)));
    }
  };
  const openUpsertModal = async (id?: string) => {
    const targetId = id || EMPTY_GUID;
    
    globalLoading.show('Đang tải dữ liệu...');
    setSelectedId(targetId);
    
    try {
      const result = await refetchDetail();
      
      if (result.data) {
        const formFields = id 
          ? tableConfig?.formUpdateConfig || [] 
          : tableConfig?.formInsertConfig || [];
          
        const mappedFields = generateFormFields(formFields, result.data).map((field) => ({
          ...field,
          onChange: field.property === 'classification' ? onChangeClassification : undefined,
        }));

        form.setForm(result.data.id as string, result.data, mappedFields as HdsField[]);
        modals.open(result.data.id ? 'edit' : 'add');
        globalLoading.hide();
      } else {
        globalLoading.hide();
        toast.error('Có lỗi xảy ra khi tải dữ liệu');
      }
    } catch (error) {
      globalLoading.hide();
      toast.error('Có lỗi xảy ra khi tải dữ liệu');
    }
  };

  //```````````````````````````Download/Upload``````````````````````````````````````//
  const handleDownloadTemplate = () => {
    globalLoading.show('Đang tải file mẫu...');
    downloadTemplateMutation.mutate(undefined, {
      onSuccess: (base64) => {
        globalLoading.hide();
        downloadFileFromBase64(base64, 'MasterItem.xlsx');
        toast.success('Tải file mẫu thành công!');
      },
      onError: () => {
        globalLoading.hide();
        toast.error('Có lỗi xảy ra khi tải file mẫu');
      }
    });
  };
  const handleDownloadTemplatePrintLable = () => {
    globalLoading.show('Đang tải file mẫu in nhãn...');
    downloadPrintTemplateMutation.mutate(undefined, {
      onSuccess: (base64) => {
        globalLoading.hide();
        downloadFileFromBase64(base64, 'MasterProductPrintLabel.xlsx');
        toast.success('Tải file mẫu in nhãn thành công!');
      },
      onError: () => {
        globalLoading.hide();
        toast.error('Có lỗi xảy ra khi tải file mẫu in nhãn');
      }
    });
  };

  const handleUploadFile = async (uploadFile: File | null) => {
    if (uploadFile) {
      try {
        globalLoading.show('Đang upload file...');
        const base64Data = await fileToBase64(uploadFile);
        uploadMutation.mutate(base64Data, {
          onSuccess: () => {
            globalLoading.hide();
            refreshDataSource();
            modals.close('upload');
            toast.success(t('message.upload_file_success'));
          },
          onError: () => {
            globalLoading.hide();
            toast.error('Có lỗi xảy ra khi tải file lên');
          }
        });
      } catch (error) {
        globalLoading.hide();
        toast.error('Lỗi khi chuyển đổi file!');
      }
    }
  };

  const handleUploadFilePrintLabel = async (uploadFile: File | null) => {
    if (uploadFile) {
      try {
        globalLoading.show('Đang upload file in nhãn...');
        const base64Data = await fileToBase64(uploadFile);
        uploadPrintLabelMutation.mutate(base64Data, {
          onSuccess: () => {
            globalLoading.hide();
            // TODO: Add print PDF functionality back when available
            // printPdfFromBase64(response.data);
            modals.close('uploadPrintLabel');
            toast.success(t('message.upload_file_success'));
          },
          onError: () => {
            globalLoading.hide();
            toast.error('Có lỗi xảy ra khi tải file in nhãn');
          }
        });
      } catch (error) {
        globalLoading.hide();
        toast.error('Lỗi khi chuyển đổi file!');
      }
    }
  };

  //```````````````````````````SearchArea``````````````````````````````````````//
  const actionButtons: ButtonGroupItem[] = [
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
      buttonLabel: t('button.download_template'),
      hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
      startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
      options: [
        { label: 'Tải file mẫu', onClick: () => handleDownloadTemplate() },
        { label: 'Tải file mẫu in nhãn', onClick: () => handleDownloadTemplatePrintLable() },
      ],
    },
    {
      children: t('button.upload_file'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.UploadData),
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => modals.open('upload'),
    },
    {
      children: 'In',
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Print),
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => modals.open('uploadPrintLabel'),
    },
  ];


  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [search.criteria]);
  
  return (
    <>
      <PageHelmet title="Master sản phẩm" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={search.setCriteria}
              setPagination={pagination.setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={actionButtons}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSTablePaginated
            pagination={pagination.pagination}
            setPagination={pagination.setPagination}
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
                onClick: async (id: string) => handleDelete(id),
                color: theme.palette.error.main,
              },
            ]}
          />
        </Card>

        <FileUploadModal
          open={modals.isOpen('upload')}
          onCancel={() => modals.close('upload')}
          onOk={handleUploadFile}
        />

        <FileUploadModal
          open={modals.isOpen('uploadPrintLabel')}
          onCancel={() => modals.close('uploadPrintLabel')}
          onOk={handleUploadFilePrintLabel}
        />

        <HdsManualDialog
          open={modals.isOpen('edit') || modals.isOpen('add')}
          onOk={handleUpsert}
          title={modals.isOpen('edit') ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          okLoading={upsertMutation.isPending}
          onCancel={() => handleCloseForm()}
          fields={form.fields}
          maxWidth="xl"
        />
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

export default ProductPage;
