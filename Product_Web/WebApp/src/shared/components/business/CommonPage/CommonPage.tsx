import { useMemo, useCallback } from 'react'
import { Card, Stack, useTheme } from '@mui/material'
import { MdDelete, MdOutlineEdit, MdOutlineSearch } from 'react-icons/md'
import { useTranslation } from 'react-i18next'
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined'
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined'
import AddOutlinedIcon from '@mui/icons-material/AddOutlined'
import { ACTIONS } from '@/shared/types'
import { HdsField } from '@/shared/types'
import {
  downloadFileFromBase64,
  fileToBase64,
  showSweetAlert,
  generateSelectSectionOptions,
  generateFormFields,
} from '@/shared/utils'
import {
  useQuery,
  useMutation,
  useQueryClient,
  keepPreviousData,
} from '@tanstack/react-query'
import commonService from '@/shared/api/services/commonService'
import { toast } from 'sonner'
import { EMPTY_GUID } from '@/shared/constants/app'
import { useModals, usePagination, useSearch, useFormData } from '@/shared/hooks/useSimpleState'
import { globalLoading } from '@/app/store'
import useFetchControl from '@/shared/hooks/useFetchControl'
import usePermissionStore from '@/app/store/usePermissionStore'
import {
  mapTableConfigToUi,
  HDSTablePaginated,
} from '@/shared/components/ui/Table'
import { ButtonGroupItem } from '@/shared/components/business/SearchArea'
import { SearchArea, SearchSection } from '@/shared/components/business/SearchArea'
import {
  FileUploadModal,
  HdsAdvancedSearchModal,
  HdsManualDialog,
} from '@/shared/components/ui/Modal'
import { PageHelmet } from '../../ui'

interface CommonPageFeatures {
  search?: boolean // Tìm kiếm nâng cao
  add?: boolean // Thêm mới
  downloadTemplate?: boolean // Tải file mẫu
  uploadFile?: boolean // Upload file
  edit?: boolean // Chỉnh sửa (action trong table)
  delete?: boolean // Xóa (action trong table)
}

interface CommonPageProps {
  screenCode: string
  pageTitle?: string
  features?: CommonPageFeatures // Cấu hình chức năng (không truyền = hiển thị tất cả)
  externalActionButtons?: ButtonGroupItem[] //  từ bên ngoài
}

const CommonPage = ({
  screenCode,
  pageTitle,
  features,
  externalActionButtons,
}: CommonPageProps) => {
  const theme = useTheme()
  const queryClient = useQueryClient()
  const { t } = useTranslation()

  const modals = useModals()
  const pagination = usePagination()
  const search = useSearch()
  const form = useFormData()

  // Tự động tạo hasPermission function từ permission store
  const permissionStore = usePermissionStore(state => state.hasPermission)
  const hasPermission = useCallback(
    (screen: string, action?: ACTIONS) => permissionStore(screen, action),
    [permissionStore]
  )

  const { data: tableConfig } = useFetchControl(screenCode)


  const tableColumns = useMemo(
    () => mapTableConfigToUi(tableConfig?.tableConfig),
    [tableConfig]
  )
  const queryKeys = useMemo(
    () => ({
      list: [
        'crud-list',
        screenCode,
        pagination.pagination.pageIndex,
        pagination.pagination.pageSize,
        search.criteria,
      ],
      detail: (id: string) => ['crud-detail', screenCode, id],
    }),
    [screenCode, pagination.pagination.pageIndex, pagination.pagination.pageSize, search.criteria]
  )

  const mutationKeys = useMemo(
    () => ({
      getDetail: ['crud-get-detail', screenCode],
      upsert: ['crud-upsert', screenCode],
      delete: ['crud-delete', screenCode],
      downloadTemplate: ['crud-download-template', screenCode],
      uploadFile: ['crud-upload-file', screenCode],
    }),
    [screenCode]
  )

  const { data: dataSource, isLoading } = useQuery({
    queryKey: queryKeys.list,
    queryFn: () =>
      commonService.search(
        screenCode,
        search.criteria,
        pagination.pagination.pageIndex,
        pagination.pagination.pageSize
      ),
    placeholderData: keepPreviousData,
    enabled: true,
    gcTime: 0,
  })

  const getDetailMutation = useMutation({
    mutationKey: mutationKeys.getDetail,
    mutationFn: (id: string) => commonService.getDetail(screenCode, id),
    onSuccess: (data, id) => {
      queryClient.setQueryData(queryKeys.detail(id), data)
    },
  })

  const upsertMutation = useMutation({
    mutationKey: mutationKeys.upsert,
    mutationFn: (data: any) =>
      commonService.upsert(screenCode, {
        ...data,
        id: form.selectedId || EMPTY_GUID,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['crud-list', screenCode] })
      toast.success(t('message.save_success'))
      handleCloseForm()
    },
    onError: () => {
      globalLoading.hide()
    },
  })

  const deleteMutation = useMutation({
    mutationKey: mutationKeys.delete,
    mutationFn: (ids: string[]) => commonService.deleteById(screenCode, ids),
    onSuccess: (data: any) => {
      globalLoading.hide()
      if (data.success) {
        queryClient.invalidateQueries({ queryKey: ['crud-list', screenCode] })
        toast.success(t('message.delete_success'))
      }
    },
    onError: () => {
      globalLoading.hide()
    },
  })

  const downloadTemplateMutation = useMutation({
    mutationKey: mutationKeys.downloadTemplate,
    mutationFn: async () => {
      return commonService.downloadTemplate(screenCode)
    },
    onSuccess: response => {
      globalLoading.hide()
      downloadFileFromBase64(response, `${screenCode}.xlsx`)
      toast.success(t('message.upload_file_success'))
    },
    onError: () => {
      globalLoading.hide()
      toast.error(t('message.upload_file_error'))
    },
  })

  const uploadFileMutation = useMutation({
    mutationKey: mutationKeys.uploadFile,
    mutationFn: (base64: string) =>
      commonService.uploadFile(screenCode, base64),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['crud-list', screenCode] })
      modals.close('upload')
      toast.success(t('message.upload_file_success'))
    },
  })

  const handleCloseForm = useCallback(() => {
    form.resetForm()
    modals.close('add')
    modals.close('edit')
  }, [form, modals])

  const handleDownloadTemplate = useCallback(() => {
    globalLoading.show(t('loading'))
    downloadTemplateMutation.mutate()
  }, [downloadTemplateMutation, t])

  const handleUploadFile = useCallback(
    async (file: File | null) => {
      if (!file) return
      try {
        const base64Data = await fileToBase64(file)
        uploadFileMutation.mutate(base64Data)
      } catch (error) {
        console.error('File conversion error:', error)
        toast.error(t('message.uploadError'))
      }
    },
    [uploadFileMutation, t]
  )

  const handleOpenUpsertModal = useCallback(
    async (id?: string) => {
      try {
        globalLoading.show(t('loading'))

        const detail = await getDetailMutation.mutateAsync(id || EMPTY_GUID)

        const fields =
          id == EMPTY_GUID
            ? tableConfig?.formInsertConfig
            : tableConfig?.formUpdateConfig
        const mappedFields = generateFormFields(fields || [], detail)

        form.setForm(detail.id as string, detail, mappedFields as HdsField[])
        modals.open(detail.id && detail.id !== EMPTY_GUID ? 'edit' : 'add')

        globalLoading.hide()
      } catch (error) {
        globalLoading.hide()
        console.error('Get detail error:', error)
      }
    },
    [getDetailMutation, tableConfig, form, modals, t]
  )

  const handleDelete = useCallback(
    (ids: string[]) => {
      showSweetAlert({
        title: t('alert.are_you_sure'),
        text: t('alert.cannot_undo'),
        icon: 'warning',
        confirmButtonText: t('alert.confirm_delete'),
        cancelButtonText: t('alert.cancel_delete'),
        onConfirm: () => {
          globalLoading.show(t('loading'))
          deleteMutation.mutate(ids)
        },
      })
    },
    [deleteMutation, t]
  )

  const handleUpsert = useCallback(
    async (data: any) => upsertMutation.mutate(data),
    [upsertMutation]
  )

  const defaultActionButtons: ButtonGroupItem[] = useMemo(
    () => [
      {
        children: t('button.search'),
        color: 'primary',
        startIcon: <MdOutlineSearch fontSize='small' />,
        onClick: () => modals.open('advancedSearch'),
        hidden: features?.search === false,
      },
      {
        children: t('button.add'),
        color: 'primary',
        hidden: features?.add === false || !hasPermission(screenCode, ACTIONS.Add),
        startIcon: <AddOutlinedIcon fontSize='small' />,
        onClick: () => handleOpenUpsertModal(EMPTY_GUID),
      },
      {
        children: t('button.download_template'),
        color: 'primary',
        hidden: features?.downloadTemplate === false || !hasPermission(screenCode, ACTIONS.DownloadTemplate),
        startIcon: <FileDownloadOutlinedIcon fontSize='small' />,
        onClick: handleDownloadTemplate,
      },
      {
        children: t('button.upload_file'),
        color: 'primary',
        hidden: features?.uploadFile === false || !hasPermission(screenCode, ACTIONS.UploadData),
        startIcon: <FileUploadOutlinedIcon fontSize='small' />,
        onClick: () => modals.open('upload'),
      },
    ],
    [
      screenCode,
      hasPermission,
      modals,
      handleOpenUpsertModal,
      handleDownloadTemplate,
      features,
      t,
    ]
  )

  // Sử dụng externalActionButtons nếu có truyền, không thì dùng default
  const actionButtons = externalActionButtons || defaultActionButtons

  const tableActionButtons = useMemo(
    () => [
      {
        label: t('button.edit'),
        hidden: features?.edit === false || !hasPermission(screenCode, ACTIONS.Edit),
        icon: <MdOutlineEdit />,
        onClick: (id: string) => handleOpenUpsertModal(id),
        color: theme.palette.primary.main,
      },
      {
        label: t('button.delete'),
        hidden: features?.delete === false || !hasPermission(screenCode, ACTIONS.Delete),
        icon: <MdDelete />,
        onClick: async (id: string | string[]) => {
          const ids = Array.isArray(id) ? id : [id]
          handleDelete(ids)
        },
        color: theme.palette.error.main,
      },
    ],
    [
      screenCode,
      hasPermission,
      handleOpenUpsertModal,
      handleDelete,
      theme.palette.primary.main,
      theme.palette.error.main,
      features,
      t,
    ]
  )

  return (
    <>
      <PageHelmet title={pageTitle ? t(pageTitle) : screenCode} />
      <Stack spacing={3}>
        <SearchArea
          buttonGroup={actionButtons}
          searchSection={
            <SearchSection
              setSearchCriteria={search.setCriteria}
              setPagination={pagination.setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
        />

        <Card variant='outlined' sx={{ px: 3 }}>
          <HDSTablePaginated
            pagination={pagination.pagination}
            setPagination={pagination.setPagination}
            hasSelection
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={tableActionButtons}
          />
        </Card>

        {/* Upload File Modal - chỉ hiển thị khi chức năng upload file được bật */}
        {features?.uploadFile !== false && (
          <FileUploadModal
            open={modals.isOpen('upload')}
            okLoading={uploadFileMutation.isPending}
            onCancel={() => modals.close('upload')}
            onOk={handleUploadFile}
          />
        )}

        {/* Add/Edit Modal - chỉ hiển thị khi chức năng add hoặc edit được bật */}
        {(features?.add !== false || features?.edit !== false) && (
          <HdsManualDialog
            open={modals.isOpen('edit') || modals.isOpen('add')}
            onOk={handleUpsert}
            title={modals.isOpen('edit') ? t('dialog.title.edit') : t('dialog.title.add')}
            okVisible
            okLoading={upsertMutation.isPending}
            onCancel={handleCloseForm}
            fields={form.fields}
            maxWidth='md'
          />
        )}

        {/* Advanced Search Modal - chỉ hiển thị khi chức năng search được bật */}
        {features?.search !== false && (
          <HdsAdvancedSearchModal
            setSearchCriteria={search.setCriteria}
            listItem={tableColumns}
            isOpen={modals.isOpen('advancedSearch')}
            onClose={() => modals.close('advancedSearch')}
          />
        )}

      </Stack>
    </>
  )
}

export default CommonPage
export type { CommonPageFeatures }
