import { useEffect, useMemo, useCallback, useState, lazy, Suspense } from 'react';
import { Stack, CircularProgress, Box } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { FieldValues } from 'react-hook-form';
import EditOutlinedIcon from '@mui/icons-material/EditOutlined';
import DeleteOutlineOutlinedIcon from '@mui/icons-material/DeleteOutlineOutlined';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import { BsFillBoxFill } from 'react-icons/bs';
import { toast } from 'sonner';
import { usePermissionStore } from '@/app/store';
import masterBomService from '@/shared/api/services/masterBomService';
import { PageHelmet, SearchArea, SearchSection, HdsTreeTable, FileUploadModal, HdsManualDialog, mapTableConfigToUi } from '@/shared/components';
import { ButtonGroupItem } from '@/shared/components/business';
import PAGE_ROUTES from '@/shared/constants/page';
import useFetchControl from '@/shared/hooks/useFetchControl';
import { useModals, useSearch } from '@/shared/hooks/useSimpleState';
import { useServiceHooks } from '@/shared/hooks/api';
import { useQuery } from '@tanstack/react-query';
import { ACTIONS, AutocompleteOption, HdsField } from '@/shared/types';
import { downloadFileFromBase64, fileToBase64, generateSelectSectionOptions } from '@/shared/utils';
import { EMPTY_GUID } from '@/shared/constants';

// Lazy load modal components
const BomAddModal = lazy(() => import('./components/BomAddModal'));
const BomEditModal = lazy(() => import('./components/BomEditModal'));
const BomDetailModal = lazy(() => import('./components/BomDetailModal'));

// Loading component for modals
const ModalLoading = () => (
  <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', p: 3 }}>
    <CircularProgress size={24} />
  </Box>
);

export interface ListSelectOptionUpsert {
  productParentOptions: AutocompleteOption[];
  productOptions: AutocompleteOption[];
  warehouseOptions: AutocompleteOption[];
  productParentBomOptions: AutocompleteOption[];
  bomTypeOptions: AutocompleteOption[];
}

const MasterBomPage = () => {
  const screenCode = PAGE_ROUTES.MASTER.BOM.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t } = useTranslation();

  // Simple Hooks
  const modals = useModals();
  const search = useSearch<Record<string, any>>({
    Comparison: 'Equal',
    ItemCode: 'ProductParent',
    ItemValue: '',
  });

  // Service hooks
  const {
    downloadTemplate,
    uploadFile,
  } = useServiceHooks({
    service: masterBomService,
    options: {
      showLoading: true,
      showToast: true,
    }
  });

  // State for options and form fields
  const [listOption, setListOption] = useState<ListSelectOptionUpsert>({
    productOptions: [],
    warehouseOptions: [],
    productParentOptions: [],
    productParentBomOptions: [],
    bomTypeOptions: [],
  });

  const [printFormFields, setPrintFormFields] = useState<HdsField[]>([
    {
      label: 'Item cha',
      property: 'productParentCode',
      value: '',
      type: 'autocomplete',
      placeholder: 'Item cha',
      required: true,
    },
    {
      label: 'Ngày bắt đầu',
      property: 'startDate',
      value: '',
      type: 'date',
      placeholder: 'Ngày bắt đầu',
      required: true,
    },
  ]);
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = useMemo(
    () => mapTableConfigToUi(tableConfig?.tableConfig as any) || [],
    [tableConfig]
  );

  // Use search hook instead of direct useQuery
  const { data: dataSources, isLoading, refetch } = useQuery({
    queryKey: ['bomList', search.criteria],
    queryFn: () => masterBomService.fetchBomList(search.criteria),
    enabled: false,
  });

  // Handler functions
  const handleDownloadTemplate = useCallback(() => {
    downloadTemplate.mutate(undefined, {
      onSuccess: (base64: string) => {
        downloadFileFromBase64(base64, 'MasterBom.xlsx');
      }
    });
  }, [downloadTemplate]);

  const openDeleteBomModal = useCallback(async () => {
    const { productParents } = await masterBomService.getDetail(EMPTY_GUID);
    setPrintFormFields(printFormFields.map((x) => ({ ...x, options: productParents as AutocompleteOption[] })));
    modals.open('deleteBom');
  }, [printFormFields, modals]);

  const handleOpenAddModal = useCallback(async () => {
    try {
      const bom = await masterBomService.getDetail(EMPTY_GUID);
      setListOption((prev) => ({
        ...prev,
        productOptions: bom.productChilds as AutocompleteOption[],
        productParentOptions: bom.productParents as AutocompleteOption[],
        warehouseOptions: bom.workCenter as AutocompleteOption[],
        bomTypeOptions: bom.bomTypes as AutocompleteOption[],
      }));
      modals.open('add');
    } catch (error) {
      toast.error('Có lỗi xảy ra khi mở modal thêm mới');
    }
  }, [modals]);

  const handleOpenEditModal = useCallback(async () => {
    try {
      const bom = await masterBomService.getDetail(EMPTY_GUID);
      setListOption((prev) => ({
        ...prev,
        productOptions: bom.productChilds as AutocompleteOption[],
        warehouseOptions: bom.workCenter as AutocompleteOption[],
        productParentBomOptions: bom.productParentBoms as AutocompleteOption[],
        productParentOptions: bom.productParents as AutocompleteOption[],
        bomTypeOptions: bom.bomTypes as AutocompleteOption[],
      }));
      modals.open('edit');
    } catch (error) {
      toast.error('Có lỗi xảy ra khi mở modal chỉnh sửa');
    }
  }, [modals]);

  const buttonGroup: ButtonGroupItem[] = useMemo(
    () => [
      {
        children: t('button.add'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.Add),
        startIcon: <AddOutlinedIcon fontSize="small" />,
        onClick: () => handleOpenAddModal(),
      },
      {
        children: t('button.edit'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.Edit),
        startIcon: <EditOutlinedIcon fontSize="small" />,
        onClick: () => handleOpenEditModal(),
      },
      {
        children: 'Xoá version',
        color: 'error',
        hidden: !hasPermission(screenCode, ACTIONS.Delete),
        startIcon: <DeleteOutlineOutlinedIcon />,
        onClick: () => openDeleteBomModal(),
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
    ],
    [t, hasPermission, screenCode, handleDownloadTemplate, handleOpenAddModal, handleOpenEditModal, openDeleteBomModal, modals]
  );

  useEffect(() => {
    refreshTableConfig();
  }, [refreshTableConfig]);

  const getIcon = useCallback((bom: Record<string, unknown>) => {
    const groupColors = {
      P: '#4CAF50',
      S: '#FFC107',
      M: '#2196F3',
    };

    const color = groupColors[bom.classification as keyof typeof groupColors];
    const size = '15px';

    return <BsFillBoxFill style={{ color, fontSize: size }} />;
  }, []);

  const handleDeleteBom = useCallback(async (data: FieldValues) => {
    try {
      await masterBomService.removeVersionBom(data.productParentCode, data.startDate);
      refetch();
      toast.success('Xóa thành công');
      modals.close('deleteBom');
    } catch (error) {
      toast.error('Có lỗi xảy ra khi xóa BOM');
    }
  }, [refetch, modals]);

  const handleUpsert = useCallback(async (data: FieldValues) => {
    const startDate = data.startDate;
    const endDate = data.endDate;
    const start = new Date(startDate);
    const end = new Date(endDate);

    if (start > end) {
      toast.warning('Ngày bắt đầu không được lớn hơn ngày kết thúc');
      return;
    }

    // Process data table
    data.dataTable.forEach((item: Record<string, unknown>) => {
      if (typeof item.id !== 'number') {
        item.id = 0;
      }
      item.startDate = startDate;
      item.endDate = endDate;
    });

    try {
      const response = await masterBomService.upsert(data);
      if (response.success) {
        refetch();
        modals.close('add');
        modals.close('edit');
        toast.success('Lưu thành công');
      }
    } catch (error) {
      toast.error('Có lỗi xảy ra khi lưu dữ liệu');
    }
  }, [refetch, modals]);

  const handleUploadFile = useCallback(async (selectedFile: File | null) => {
    if (selectedFile) {
      try {
        const base64Data = await fileToBase64(selectedFile);
        uploadFile.mutate(base64Data, {
          onSuccess: () => {
            refetch();
            modals.close('upload');
          }
        });
      } catch (error) {
        toast.error(t('message.uploadError'));
      }
    }
  }, [uploadFile, refetch, modals, t]);

  return (
    <>
      <PageHelmet title="Master bom" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={search.setCriteria}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={buttonGroup}
        />
        <HdsTreeTable
          isLoading={isLoading}
          getIcon={getIcon}
          dataSource={dataSources || ([] as any)}
          columns={tableColumns as any}
        />
      </Stack>
      {modals.isOpen('add') && (
        <Suspense fallback={<ModalLoading />}>
          <BomAddModal
            listOption={listOption}
            handleUpsert={handleUpsert}
            title="Thêm mới"
            open={modals.isOpen('add')}
            onClose={() => modals.close('add')}
          />
        </Suspense>
      )}
      {modals.isOpen('edit') && (
        <Suspense fallback={<ModalLoading />}>
          <BomEditModal
            listOption={listOption}
            handleUpsert={handleUpsert}
            title="Chỉnh sửa"
            open={modals.isOpen('edit')}
            onClose={() => modals.close('edit')}
          />
        </Suspense>
      )}
      {modals.isOpen('detail') && (
        <Suspense fallback={<ModalLoading />}>
          <BomDetailModal
            listOption={listOption}
            handleUpsert={handleUpsert}
            title="Thành phẩm sử dụng"
            open={modals.isOpen('detail')}
            onClose={() => modals.close('detail')}
          />
        </Suspense>
      )}

      <FileUploadModal
        open={modals.isOpen('upload')}
        okLoading={uploadFile.isPending}
        onCancel={() => modals.close('upload')}
        onOk={handleUploadFile}
      />
      <HdsManualDialog
        open={modals.isOpen('deleteBom')}
        onOk={handleDeleteBom}
        title={'Xoá bom'}
        onCancel={() => modals.close('deleteBom')}
        fields={printFormFields}
        size={1}
        maxWidth="xs"
      />
    </>
  );
};

export default MasterBomPage;
