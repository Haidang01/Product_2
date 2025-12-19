import { useEffect, useMemo, useCallback } from 'react'
import { useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useForm, FieldValues } from 'react-hook-form'
import {
  keepPreviousData,
  useMutation,
  useQueryClient,
} from '@tanstack/react-query'
import { MdOutlineSearch, MdOutlineEdit, MdDelete } from 'react-icons/md'
import { Card, Stack, useTheme } from '@mui/material'
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined'
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined'
import AddOutlinedIcon from '@mui/icons-material/AddOutlined'
import ArrowForwardIcon from '@mui/icons-material/ArrowForward'
import { toast } from 'sonner'
import { usePermissionStore } from '@/app/store'
import { globalLoading } from '@/app/store'
import { saleOrderService } from '@/shared/api'
import {
  PageHelmet,
  FileUploadModal,
  HdsManualDialog,
  HdsAdvancedSearchModal,
  mapTableConfigToUi,
  HDSTablePaginated,
} from '@/shared/components'
import {
  ButtonGroupItem,
  SearchArea,
  SearchSection,
} from '@/shared/components/business'
import PAGE_ROUTES from '@/shared/constants/page'
import useFetchControl from '@/shared/hooks/useFetchControl'
import {
  useModals,
  usePagination,
  useSearch,
  useFormData,
} from '@/shared/hooks/useSimpleState'
import { useServiceHooks } from '@/shared/hooks/api'
import { ACTIONS, HdsField } from '@/shared/types'
import {
  downloadFileFromBase64,
  fileToBase64,
  generateFormFields,
  showSweetAlert,
  generateSelectSectionOptions,
} from '@/shared/utils'
import { QUERY_KEYS } from '@/shared/constants/queryKeys'
import { parseNumber } from '@/shared/utils/stringUtils'
import { EMPTY_GUID } from '@/shared/constants'

const SaleOrderPage = () => {
  const theme = useTheme()
  const { t, i18n } = useTranslation()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const externalForm = useForm()
  const screenCode = PAGE_ROUTES.SALE.SALE_ORDER.screenCode
  const hasPermission = usePermissionStore(state => state.hasPermission)

  // Simple Hooks
  const modals = useModals()
  const pagination = usePagination()
  const search = useSearch()
  const form = useFormData()

  const {
    search: createSearchHook,
    upsert,
    control,
    delete: deleteData,
    downloadTemplate,
    uploadFile,
  } = useServiceHooks({
    service: saleOrderService,
    options: {
      showLoading: true,
      showToast: true,
    },
  })
  const {
    refetch: refreshDataSource, // tạo alias
  } = createSearchHook(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  ) as { data: any; isLoading: boolean; refetch: () => void } // cast nếu cần

  const { data: dataSource, isLoading } = createSearchHook(
    search.criteria,
    pagination.pagination.pageIndex,
    pagination.pagination.pageSize
  )

  const [openModal, setOpenModal] = useState({
    upload: false,
    add: false,
    edit: false,
  })
  const uploadEditMutation = useMutation({
    mutationFn: (base64: string) => saleOrderService.uploadFileEdit(base64),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: [
          QUERY_KEYS.BASE_SERVICE.SEARCH,
          saleOrderService.getScreenCode(),
        ],
      })
      modals.close('uploadEdit')
      toast.success(t('message.upload_file_success'))
    },
    onError: () => {
      toast.error(t('message.uploadError'))
    },
  })

  const handleDownloadTemplate = useCallback(() => {
    downloadTemplate.mutate(undefined, {
      onSuccess: (base64: string) => {
        downloadFileFromBase64(base64, t('saleOrder.fileName'))
      },
    })
  }, [downloadTemplate, t])

  const handleExportData = useCallback(async () => {
    const base64 = await saleOrderService.handleExportData(dataSource?.data)
    downloadFileFromBase64(base64, t('saleOrder.fileName'))
  }, [dataSource, t])

  const handleUploadFile = useCallback(
    async (selectedFile: File | null) => {
      if (selectedFile) {
        try {
          const base64Data = await fileToBase64(selectedFile)
          uploadFile.mutate(base64Data, {
            onSuccess: () => {
              modals.close('upload')
            },
          })
        } catch (error) {
          toast.error(t('message.uploadError'))
        }
      }
    },
    [uploadFile, modals, t]
  )

  const handleUploadFileEdit = useCallback(
    async (selectedFile: File | null) => {
      if (selectedFile) {
        try {
          const base64Data = await fileToBase64(selectedFile)
          uploadEditMutation.mutate(base64Data)
        } catch (error) {
          globalLoading.hide()
          toast.error(t('message.uploadError'))
        }
      }
    },
    [uploadEditMutation, t]
  )

  const calculateAmount = useCallback(() => {
    const price = parseNumber(externalForm.getValues('price'))
    const quantityPlan = parseNumber(externalForm.getValues('quantityPlan'))

    if (quantityPlan && price) {
      externalForm.setValue('amount', quantityPlan * price)
    }
  }, [externalForm])

  const calculateQuantityCarton = useCallback(() => {
    const quantityPlan = parseNumber(externalForm.getValues('quantityPlan'))
    const quantityPerPallet = parseNumber(
      externalForm.getValues('quantityPerPallet')
    )
    if (quantityPerPallet && quantityPlan) {
      externalForm.setValue(
        'quantityPallet',
        Math.ceil(quantityPlan / quantityPerPallet)
      )
    }
  }, [externalForm])
  const handleCalculateFields = useCallback(() => {
    const price = parseNumber(externalForm.getValues('price'))
    const quantityPlan = parseNumber(externalForm.getValues('quantityPlan'))
    const quantityReal = parseNumber(externalForm.getValues('quantityReal'))
    const quantityPerPallet = parseNumber(
      externalForm.getValues('quantityPerPallet')
    )
    if (quantityPlan && price) {
      externalForm.setValue('amount', quantityPlan * price)
    }
    if (quantityPlan != null && quantityReal != null) {
      externalForm.setValue('quantityRemain', quantityPlan - quantityReal)
    }
    if (quantityPlan && quantityPerPallet) {
      externalForm.setValue(
        'quantityPallet',
        Math.ceil(quantityPlan / quantityPerPallet)
      )
    }
  }, [externalForm])

  const salePrice = useCallback(async () => {
    const price = await saleOrderService.getPrice(externalForm.getValues())
    externalForm.setValue('price', price || '')
  }, [externalForm])

  const onChangeProduct = useCallback(
    async (value: string) => {
      const detail = await saleOrderService.getProductCode(value)
      if (detail != null) {
        externalForm.setValue('customerProductCode', detail.customerProductCode)
        externalForm.setValue('quantityPerPallet', detail.quantityPerPallet)
        calculateQuantityCarton()
      }
    },
    [externalForm, calculateQuantityCarton]
  )

  const getOnChangeHandler = useCallback(
    (property: string) => {
      switch (property) {
        case 'productId':
          return onChangeProduct
        case 'customerId':
        case 'poDate':
          return salePrice
        default:
          return undefined
      }
    },
    [onChangeProduct, salePrice]
  )

  const openUpsertModal = useCallback(
    async (id?: string) => {
      try {
        globalLoading.show(t('loading'))
        const detail = await saleOrderService.getDetail(id || EMPTY_GUID)

        const fields = detail.id
          ? control.data?.formUpdateConfig
          : control.data?.formInsertConfig

        const mappedFields = generateFormFields(fields || [], detail).map(
          field => ({
            ...field,
            onInput:
              field.property === 'price' ||
              field.property === 'quantityPlan' ||
              field.property === 'quantityPerPallet' ||
              field.property === 'quantityReal'
                ? handleCalculateFields
                : undefined,
            onChange: getOnChangeHandler(field.property),
            hidden:
              field.property === 'status' && !detail.id ? true : field.hidden,
          })
        )

        form.setForm(
          detail.id as string,
          detail,
          mappedFields as unknown as HdsField[]
        )
        modals.open(detail.id ? 'edit' : 'add')
        globalLoading.hide()
      } catch (error) {
        globalLoading.hide()
        toast.error(t('message.genericError'))
      }
    },
    [control, form, modals, calculateAmount, getOnChangeHandler, t]
  )

  const handleCloseForm = useCallback(() => {
    form.resetForm()
    modals.close('add')
    modals.close('edit')
  }, [form, modals])

  const buttonGroup: ButtonGroupItem[] = useMemo(
    () => [
      {
        children: t('button.search'),
        color: 'primary',
        startIcon: <MdOutlineSearch fontSize='small' />,
        onClick: () => modals.open('advancedSearch'),
      },
      {
        children: t('button.add'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.Add),
        startIcon: <AddOutlinedIcon fontSize='small' />,
        onClick: () => openUpsertModal(),
      },
      {
        children: t('button.download_template'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
        startIcon: <FileDownloadOutlinedIcon fontSize='small' />,
        onClick: handleDownloadTemplate,
      },
      {
        children: t('button.upload_file'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.UploadData),
        startIcon: <FileUploadOutlinedIcon fontSize='small' />,
        onClick: () => modals.open('upload'),
      },
      {
        children: t('button.upload_file_update'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.UploadData),
        startIcon: <FileUploadOutlinedIcon fontSize='small' />,
        onClick: () => modals.open('uploadEdit'),
      },
      {
        children: t('button.export'),
        color: 'primary',
        hidden: !hasPermission(screenCode, ACTIONS.ExportData),
        startIcon: <FileUploadOutlinedIcon fontSize='small' />,
        onClick: handleExportData,
      },
      {
        children: t('button.order_history'),
        color: 'primary',
        startIcon: <ArrowForwardIcon fontSize='small' />,
        onClick: () => navigate(PAGE_ROUTES.SALE.HISTORY_SALE_ORDER.path),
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
      navigate,
    ]
  )

  const handleDelete = useCallback(
    async (id: string) => {
      showSweetAlert({
        title: t('alert.are_you_sure'),
        text: t('alert.cannot_undo'),
        icon: 'warning',
        confirmButtonText: t('alert.confirm_delete'),
        cancelButtonText: t('alert.cancel_delete'),
        onConfirm: async () => {
          const payload = Array.isArray(id) ? id.flat() : [id]
          const response = await saleOrderService.remove(payload)
          if (response.success) {
            refreshDataSource()
            toast.success(t('message.delete_success'))
          }
        },
      })
    },
    [t]
  )

  const handleUpsert = useCallback(
    async (data: FieldValues) => {
      const poDate = data.poDate
      const deliveryDate = data.deliveryDate
      const start = new Date(poDate)
      const end = new Date(deliveryDate)
      if (start > end) {
        toast.error(t('saleOrder.poDateValidation'))
        return
      }

      upsert.mutate(
        { ...data, id: form.selectedId || EMPTY_GUID },
        {
          onSuccess: () => {
            handleCloseForm()
          },
        }
      )
    },
    [upsert, form.selectedId, handleCloseForm, t]
  )

  useEffect(() => {
    control.refetch()
  }, [i18n.language])

  const tableColumns = useMemo(
    () => mapTableConfigToUi(control.data?.tableConfig),
    [control]
  )

  return (
    <>
      <PageHelmet title={t('saleOrder.title')} />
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
        <Card variant='outlined' sx={{ px: 3 }}>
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
                onClick: async (id: string) => handleDelete(id),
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

        <FileUploadModal
          open={modals.isOpen('uploadEdit')}
          okLoading={uploadEditMutation.isPending}
          onCancel={() => modals.close('uploadEdit')}
          onOk={handleUploadFileEdit}
        />

        <HdsManualDialog
          externalForm={externalForm}
          open={modals.isOpen('edit') || modals.isOpen('add')}
          onOk={handleUpsert}
          title={
            modals.isOpen('edit')
              ? t('dialog.title.edit')
              : t('dialog.title.add')
          }
          okVisible
          okLoading={upsert.isPending}
          onCancel={handleCloseForm}
          fields={form.fields}
          maxWidth='lg'
        />
      </Stack>
      <HdsAdvancedSearchModal
        setSearchCriteria={search.setCriteria}
        listItem={tableColumns}
        isOpen={modals.isOpen('advancedSearch')}
        onClose={() => modals.close('advancedSearch')}
      />
    </>
  )
}

export default SaleOrderPage
