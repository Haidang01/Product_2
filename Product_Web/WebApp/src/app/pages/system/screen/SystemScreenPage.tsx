import { usePermissionStore } from '@/app/store'
import systemScreenService from '@/shared/api/services/screenServices'
import {
  ButtonGroupItem,
  PageHelmet,
  SearchArea,
  SearchSection,
  HdsManualDialog,
  HdsAdvancedSearchModal,
  FileUploadModal,
  mapTableConfigToUi,
  HDSTablePaginated,
} from '@/shared/components'
import PAGE_ROUTES from '@/shared/constants/page'
import useFetchControl from '@/shared/hooks/useFetchControl'
import { ACTIONS, AutocompleteOption, HdsField } from '@/shared/types'
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined'
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined'
import {
  downloadFileFromBase64,
  fileToBase64,
  showSweetAlert,
  generateSelectSectionOptions,
} from '@/shared/utils'
import AddOutlinedIcon from '@mui/icons-material/AddOutlined'
import { Card, useTheme } from '@mui/material'
import { Stack } from '@mui/system'
import { keepPreviousData } from '@tanstack/react-query'
import { MRT_PaginationState } from 'material-react-table'
import { FieldValues } from 'react-hook-form'
import { MdDelete, MdOutlineSearch, MdPanoramaFishEye } from 'react-icons/md'
import { toast } from 'sonner'
import TabsAdd from './components/TabsAdd'
import { EMPTY_GUID } from '@/shared/constants'
import TabsEdit from '@app/pages/system/screen/components/TabsEdit.tsx'

export interface ListSelectOptionUpsert {
  screenOptions: AutocompleteOption[]
}
const SystemScreenPage = () => {
  const theme = useTheme()
  const { t, i18n } = useTranslation()
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  })
  const screenCode = PAGE_ROUTES.SYSTEM.SYSTEM_SCREEN.screenCode
  const hasPermission = usePermissionStore(state => state.hasPermission)

  const [formFields, setFormFields] = useState<HdsField[]>([])
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null)
  const [listOption, setListOption] = useState<ListSelectOptionUpsert>({
    screenOptions: [],
  })

  const [modalState, setModalState] = useState({
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
    isSearArea: false,
    isView: false,
    isUpsert: false,
    isUpload: false,
    isExport: false,
  })
  //```````````````````````````Download/Upload``````````````````````````````````````//
  const handleDownloadTemplate = async (uploadType: string) => {
    const base64 = await systemScreenService.downloadTemplate(uploadType)
    if (uploadType == 'SearchArea') {
      downloadFileFromBase64(base64, 'SearchArea.xlsx')
    } else if (uploadType == 'View') {
      downloadFileFromBase64(base64, 'View.xlsx')
    } else if (uploadType == 'Upsert') {
      downloadFileFromBase64(base64, 'Upsert.xlsx')
    } else if (uploadType == 'Upload') {
      downloadFileFromBase64(base64, 'Upload.xlsx')
    } else if (uploadType == 'Export') {
      downloadFileFromBase64(base64, 'Export.xlsx')
    }
  }
  const { data: tableConfig, refetch: refreshTableConfig } =
    useFetchControl(screenCode)

  const tableColumns = useMemo(
    () => mapTableConfigToUi(tableConfig?.tableConfig),
    [tableConfig]
  )

  const [searchCriteria, setSearchCriteria] = useState<any>({})
  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['system-screen', pagination.pageIndex, pagination.pageSize],
    queryFn: () =>
      systemScreenService.search(
        searchCriteria,
        pagination.pageIndex,
        pagination.pageSize
      ),
    placeholderData: keepPreviousData,
    enabled: true,
  })
  const [openModal, setOpenModal] = useState({
    upload: false,
    add: false,
    edit: false,
  })
  const toggleModal = (modalKey: string, isOpen: boolean) => {
    setModalState(prev => ({ ...prev, [modalKey]: isOpen }))
  }
  const [editData, setEditData] = useState<any>(null)

  const actionButtons: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize='small' />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: t('button.add'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Add),
      startIcon: <AddOutlinedIcon fontSize='small' />,
      onClick: () => handleOpenAddModal(),
    },

    {
      buttonLabel: t('button.download_template'),
      hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
      startIcon: <FileDownloadOutlinedIcon fontSize='small' />,
      options: [
        {
          label: 'Tải file mẫu SearchArea',
          onClick: () => handleDownloadTemplate('SearchArea'),
        },
        {
          label: 'Tải file mẫu View',
          onClick: () => handleDownloadTemplate('View'),
        },
        {
          label: 'Tải file mẫu Upsert',
          onClick: () => handleDownloadTemplate('Upsert'),
        },
        {
          label: 'Tải file mẫu Upload',
          onClick: () => handleDownloadTemplate('Upload'),
        },
        {
          label: 'Tải file mẫu Export',
          onClick: () => handleDownloadTemplate('Export'),
        },
      ],
    },
    {
      buttonLabel: t('button.upload_file'),
      hidden: !hasPermission(screenCode, ACTIONS.UploadData),
      startIcon: <FileUploadOutlinedIcon fontSize='small' />,
      options: [
        {
          label: 'Upload dữ liệu SearchArea',
          onClick: () => toggleModal('SearchArea', true),
        },
        {
          label: 'Upload dữ liệu View',
          onClick: () => toggleModal('View', true),
        },
        {
          label: 'Upload dữ liệu Upsert',
          onClick: () => toggleModal('Upsert', true),
        },
        {
          label: 'Upload dữ liệu Upload',
          onClick: () => toggleModal('Upload', true),
        },
        {
          label: 'Upload dữ liệu Export',
          onClick: () => toggleModal('Export', true),
        },
      ],
    },
  ]
  const handleOpenAddModal = async () => {
    const bom = await systemScreenService.getDetail(EMPTY_GUID)
    setOpenModal(prev => ({ ...prev, add: true }))
  }
  const handleOpenEditModal = async () => {
    const systemScreen = await systemScreenService.getDetail(EMPTY_GUID)
    debugger
    setOpenModal(prev => ({ ...prev, edit: true }))
    setListOption(prev => ({
      ...prev,
      screenOptions: systemScreen.screenCodes as AutocompleteOption[],
    }))
  }
  const openUpsertModal = async (id: string | string[]) => {
    const realId = Array.isArray(id) ? id[0] : id
    if (!realId) return
    try {
      const res = await systemScreenService.getDetail(realId)
      if (!res || !res.data) {
        console.warn('Không tìm thấy dữ liệu với id:', realId)
        return
      }

      setEditData(res.data)
      setSelectedEntityId(realId)
      setListOption(prev => ({
        ...prev,
        screenOptions: res.screenCodes as AutocompleteOption[],
      }))
      setOpenModal(prev => ({ ...prev, edit: true }))
    } catch (err) {
      console.error('Lỗi khi lấy chi tiết màn hình:', err)
    }
  }

  const handleUpsert = async (data: FieldValues) => {
    const isUpdate = !!selectedEntityId && selectedEntityId !== EMPTY_GUID

    const response = await systemScreenService.upsert({
      ...data,
      id: selectedEntityId || EMPTY_GUID,
      isUpdate,
    })
    if (response.success) {
      setSelectedEntityId(null)
      refreshDataSource()
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false)
      toast.success(t('message.save_success'))
    }
  }

  const handleUploadFile = async (file: File | null, type: string) => {
    if (file) {
      const base64Data = await fileToBase64(file)
      const response = await systemScreenService.uploadFile(base64Data, type)
      if (response.success) {
        refreshDataSource()
        toggleModal('isUploadOpen', false)
        toast.success(t('message.upload_file_success'))
      }
    }
  }
  const handleDelete = async (ids: string) => {
    showSweetAlert({
      title: t('alert.are_you_sure'),
      text: t('alert.cannot_undo'),
      icon: 'warning',
      confirmButtonText: t('alert.confirm_delete'),
      cancelButtonText: t('alert.cancel_delete'),
      onConfirm: async () => {
        const response = await systemScreenService.deleteById(ids)
        if (response.success) {
          refreshDataSource()
          toast.success(t('message.delete_success'))
        }
      },
      onCancel: () => {
        return
      },
    })
  }
  useEffect(() => {
    refreshTableConfig()
  }, [i18n.language])

  useEffect(() => {
    refreshDataSource()
  }, [searchCriteria])

  return (
    <>
    <PageHelmet title= { 'Quản lý chức năng'} />
    <Stack spacing={ 3 }>
      <SearchArea
          buttonGroup={ actionButtons }
  searchSection = {
            < SearchSection
  setSearchCriteria = { setSearchCriteria }
  setPagination = { setPagination }
  selectOptions = { generateSelectSectionOptions(tableColumns) }
    />
          }
        />
  < Card variant = 'outlined' sx = {{ px: 3 }}>
    <HDSTablePaginated
            pagination={ pagination }
setPagination = { setPagination }
hasSelection
loading = { isLoading }
columns = { tableColumns }
dataSource = { dataSource }
actionButtons = {
  [
    {
      label: 'View',
      icon: <MdPanoramaFishEye />,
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

  < HdsManualDialog
open = { modalState.isEditOpen || modalState.isAddOpen }
onOk = { handleUpsert }
title = {
  modalState.isEditOpen
    ? t('dialog.title.edit')
    : t('dialog.title.add')
}
okVisible
onCancel = {() => {
  setSelectedEntityId(null)
  setFormFields([])
  toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false)
}}
fields = { formFields }
maxWidth = 'md'
  />
  </Stack>
{
  openModal.add && (
    <TabsAdd
          handleUpsert={ data => handleUpsert(data, false) } // 👈 thêm false
  title = 'Thêm mới'
  open = { openModal.add }
  onClose = {() => setOpenModal(prev => ({ ...prev, add: false }))
}
        />
      )}

{
  openModal.edit && (
    <TabsEdit
          handleUpsert={ handleUpsert }
  title = 'Chỉnh sửa'
  open = { openModal.edit }
  onClose = {() => setOpenModal(prev => ({ ...prev, edit: false }))
}
listOption = { listOption }
editData = { editData }
  />
      )}

<HdsAdvancedSearchModal
        setSearchCriteria={ setSearchCriteria }
listItem = { tableColumns }
isOpen = { modalState.isAdvancedSearchOpen }
onClose = {() => toggleModal('isAdvancedSearchOpen', false)}
      />
  < FileUploadModal
open = { modalState.isSearArea }
onCancel = {() => toggleModal('isSearArea', false)}
onOk = { file => handleUploadFile(file, 'SearArea') }
  />
  <FileUploadModal
        open={ modalState.isView }
onCancel = {() => toggleModal('isView', false)}
onOk = { file => handleUploadFile(file, 'View') }
  />
  <FileUploadModal
        open={ modalState.isUpsert }
onCancel = {() => toggleModal('isUpsert', false)}
onOk = { file => handleUploadFile(file, 'Upsert') }
  />
  <FileUploadModal
        open={ modalState.isUpload }
onCancel = {() => toggleModal('isUpload', false)}
onOk = { file => handleUploadFile(file, 'Upload') }
  />
  <FileUploadModal
        open={ modalState.isExport }
onCancel = {() => toggleModal('isExport', false)}
onOk = { file => handleUploadFile(file, 'Export') }
  />
  </>
  )
}

export default SystemScreenPage
