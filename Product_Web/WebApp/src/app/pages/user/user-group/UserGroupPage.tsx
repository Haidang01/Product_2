import { useEffect, useState, useCallback, useMemo } from 'react';
import { Card, Stack, useTheme } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { FieldValues } from 'react-hook-form';

import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import SettingsOutlinedIcon from '@mui/icons-material/SettingsOutlined';
import { MdOutlineSearch, MdOutlineEdit, MdDelete } from 'react-icons/md';
import { toast } from 'sonner';
import { usePermissionStore } from '@/app/store';
import userGroupService from '@/shared/api/services/userGroupService';
import { apiMethods } from '@/shared/lib/axios/apiClient';
import { ButtonGroupItem, PageHelmet, SearchArea, SearchSection, FileUploadModal, HdsManualDialog, HdsAdvancedSearchModal, mapTableConfigToUi, HDSTablePaginated } from '@/shared/components';
import { EMPTY_GUID, SCREEN_CODES } from '@/shared/constants';
import { useModals, usePagination, useSearch, useFormData } from '@/shared/hooks/useSimpleState';
import { useServiceHooks } from '@/shared/hooks/api';
import { HdsField, ACTIONS } from '@/shared/types';
import { generateFormFields, downloadFileFromBase64, fileToBase64, generateSelectSectionOptions, showSweetAlert } from '@/shared/utils';
import PermissionDialog, { PermissionModalType, PermissionType } from './components/PermissionDialog';
const UserGroupPage = () => {
  const theme = useTheme();
  const { t, i18n } = useTranslation();
  const screenCode = SCREEN_CODES.USER.GROUP;
  const hasPermission = usePermissionStore((state) => state.hasPermission);

  // Simple Hooks
  const modals = useModals();
  const pagination = usePagination();
  const search = useSearch<Record<string, string>>({});
  const form = useFormData();

  // Service hooks
  const {
    control,
    search: createSearchHook,
    upsert,
    delete: deleteData,
    downloadTemplate,
    uploadFile,
  } = useServiceHooks({
    service: userGroupService,
    options: {
      showLoading: true,
      showToast: true,
    }
  });

  // Additional state for permission modal
  const [dataModal, setDataModal] = useState<PermissionModalType | null>(null);

  const tableColumns = useMemo(
    () => mapTableConfigToUi(control.data?.tableConfig || []),
    [control]
  );

  // Use service hooks for data fetching
  const { data: dataSource, isLoading } = createSearchHook(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  );


  const handleDownloadTemplate = useCallback(() => {
    downloadTemplate.mutate(undefined, {
      onSuccess: (base64: string) => {
        downloadFileFromBase64(base64, 'SystemGroup.xlsx');
      }
    });
  }, [downloadTemplate]);

  const handleUploadFile = useCallback(async (selectedFile: File | null) => {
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
  }, [uploadFile, modals, t]);

  const openUpsertModal = useCallback(async (id?: string) => {
    try {
      const detail = await userGroupService.getDetail(id || EMPTY_GUID);
      const fields = detail.id ? control.data?.formUpdateConfig : control.data?.formInsertConfig;
      const mappedFields = generateFormFields(fields || [], detail);

      form.setForm(
        detail.id as string,
        detail,
        mappedFields as unknown as HdsField[]
      );

      modals.open(detail.id ? 'edit' : 'add');
    } catch (error) {
      toast.error(t('message.genericError'));
    }
  }, [control, form, modals, t]);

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
    ],
    [t, hasPermission, screenCode, modals, openUpsertModal, handleDownloadTemplate]
  );

  const handleDelete = useCallback(async (id: string) => {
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
  }, [t, deleteData]);
  const handleUpsert = useCallback(async (data: FieldValues) => {
    upsert.mutate({ ...data, id: form.selectedId || '0' }, {
      onSuccess: () => {
        form.resetForm();
        modals.close('add');
        modals.close('edit');
      }
    });
  }, [upsert, form, modals]);

  useEffect(() => {
    control.refetch();
  }, [i18n.language]);

  const getDataById = useCallback(async (id: string) => {
      const response = await apiMethods.get(`/userGroup/modal-permission?id=${id}`);
      setDataModal(response.data);
  }, [t]);

  const openPermissionModal = useCallback(async (id: string) => {
    await getDataById(id);
    modals.open('permission');
  }, [getDataById, modals]);

  const handleUpdatePermission = useCallback(async (data: PermissionType[]) => {
    try {
      const response = await userGroupService.updatePermission(data);
      if (response) {
        toast.success(t('message.save_success'));
        modals.close('permission');
      }
    } catch (error) {
      toast.error(t('message.genericError'));
    }
  }, [modals, t]);

  const handleCloseForm = useCallback(() => {
    form.resetForm();
    modals.close('add');
    modals.close('edit');
  }, [form, modals]);

  return (
    <>
      <PageHelmet title="Quản lý phân quy" />
        <PermissionDialog
          onOk={handleUpdatePermission}
          open={modals.isOpen('permission')}
          onClose={() => modals.close('permission')}
          permissionModal={dataModal}
        />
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
              {
                label: 'Phân quyền',
                hidden: !hasPermission(screenCode, ACTIONS.Permission),
                icon: <SettingsOutlinedIcon color="action" fontSize="small" />,
                onClick: (id: string) => openPermissionModal(id),
              },
            ]}
          />
        </Card>

        <FileUploadModal
          open={modals.isOpen('upload')}
          okLoading={uploadFile.isPending}
          onCancel={() => modals.close('upload')}
          onOk={handleUploadFile}
        />

        <HdsManualDialog
          open={modals.isOpen('edit') || modals.isOpen('add')}
          onOk={handleUpsert}
          title={modals.isOpen('edit') ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          okLoading={upsert.isPending}
          onCancel={handleCloseForm}
          fields={form.fields}
          maxWidth="lg"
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

export default UserGroupPage;
