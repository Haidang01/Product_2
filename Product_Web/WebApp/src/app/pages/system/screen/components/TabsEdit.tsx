import React, { useState } from 'react'
import { Stack, Grid2 as Grid, Divider } from '@mui/material'
import { useForm } from 'react-hook-form'
import { Tabs, Tab, Box } from '@mui/material'
import systemScreenService from '@/shared/api/services/screenServices'
import {
  HdsDialogWrapper,
  HdsFormInputField,
  HdsEditTable,
  HdsFormAutocompleteField,
  HdsFormTextareaField,
} from '@/shared/components'
import { ColumnConfig } from '@/shared/components/ui/Table/HdsEditTable'
import useFetchControl from '@/shared/hooks/useFetchControl'
import { ListSelectOptionUpsert } from '../SystemScreenPage'
import _ from 'lodash'
import { convertArrayKeysToCamelCase } from '@shared/utils/formatData.ts'
interface SystemScreenProps {
  open: boolean
  title?: string
  listOption: ListSelectOptionUpsert
  handleUpsert: (data: any) => Promise<void>
  onClose: () => void
  editData?: any
}

const SystemScreenModal: React.FC<SystemScreenProps> = ({
  open,
  title = 'Chỉnh sửa',
  listOption: { screenOptions },
  handleUpsert,
  onClose,
  editData,
}) => {
  console.log(screenOptions)
  const [dataScreen, setDataScreen] = useState<Record<string, unknown>[]>([])
  const [disabledParent, setDisabledParent] = useState(true)
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([])
  const [dataSearchArea, setDataSearchArea] = useState<
    Record<string, unknown>[]
  >([])
  const [dataSearchManual, setDataSearchManual] = useState<
    Record<string, unknown>[]
  >([])
  const [dataView, setDataView] = useState<Record<string, unknown>[]>([])
  const [dataAddEdit, setDataAddEdit] = useState<Record<string, unknown>[]>([])
  const [dataUpsertMapping, setDataUpsertMapping] = useState<
    Record<string, unknown>[]
  >([])
  const [dataUpsertMappingDetail, setDataUpsertMappingDetail] = useState<
    Record<string, unknown>[]
  >([])
  const [dataUpload, setDataUpload] = useState<Record<string, unknown>[]>([])
  const [dataUploadMapping, setDataUploadMapping] = useState<
    Record<string, unknown>[]
  >([])
  const [dataUploadMappingDetail, setDataUploadMappingDetail] = useState<
    Record<string, unknown>[]
  >([])
  const [dataDelete, setDataDelete] = useState<Record<string, unknown>[]>([])
  const [dataModal, setDataModal] = useState<Record<string, unknown>[]>([])
  const [dataModalDetail, setDataModalDetail] = useState<
    Record<string, unknown>[]
  >([])
  const [dataExport, setDataExport] = useState<Record<string, unknown>[]>([])
  const [dataExportFilter, setDataExportFilter] = useState<
    Record<string, unknown>[]
  >([])
  const [dataExportDetail, setDataExportDetail] = useState<
    Record<string, unknown>[]
  >([])
  const [listDeleteId, setListDeleteId] = useState<string[]>([])

  const [selectedTab, setSelectedTab] = useState(0) // State to manage selected tab
  const [screenName, setScreenName] = useState<string>('')
  const [dictionaryOptions, setSelectOptionDictionary] = useState<
    { label: string; value: string }[]
  >([])

  useEffect(() => {
    const fetchDictionaryCodes = async () => {
      const result = await systemScreenService.getDictionaryCodes()
      setSelectOptionDictionary(result)
    }
    fetchDictionaryCodes()
  }, [])
  const form = useForm()
  const { data: tableConfig, refetch: refreshTableConfig } =
    useFetchControl('SystemScreen')

  useEffect(() => {
    if (open && editData) {
      form.reset(editData)
      if (editData.screenCode) {
        screenChange(editData.screenCode)
      }
    }
  }, [open, editData])

  useEffect(() => {
    if (open) {
      form.reset()
      setScreenName('')
      setDataScreen([])
      setDataSearchArea([])
      setDataSearchManual([])
      setDataView([])
      setDataAddEdit([])
      setDataUpsertMapping([])
      setDataUpload([])
      setDataExport([])
      setDataDelete([])
      setDataModal([])
      setDataModalDetail([])
      setDataExportFilter([])
      setDataExportDetail([])
    }
  }, [open])

  const handleControlTypeChange = (value: string) => {
    form.setValue('controlType', value)

    if (value === 'DropdownItem') {
      setDisabledParent(false)
    } else {
      setDisabledParent(true)
      form.setValue('parentControl', '')
    }
  }
  const selectOptionBooleans = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'Có', value: 'true' },
    { label: 'Không', value: 'false' },
  ]
  const selectOptionNull = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'Có', value: 'false' },
    { label: 'Không', value: 'true' },
  ]
  const selectOptionInputType = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'text', value: 'text' },
    { label: 'number', value: 'number' },
    { label: 'autocomplete', value: 'numautocompleteber' },
  ]
  const selectOptionType = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'Button', value: 'Button' },
    { label: 'Dropdown', value: 'Dropdown' },
    { label: 'DropdownItem', value: 'DropdownItem' },
  ]
  const onSubmit = async () => {
    const formData = form.getValues()
    const data = {
      ...formData,
      dataSearchArea,
      dataSearchManual,
      dataView,
      dataAddEdit,
      dataUpsertMapping,
      dataUpsertMappingDetail,
      dataUpload,
      dataUploadMapping,
      dataUploadMappingDetail,
      dataExport,
      dataDelete,
      dataModal,
      dataModalDetail,
      dataExportFilter,
      dataExportDetail,
    }
    await handleUpsert(data)
  }
  const screenChange = async (selectedOption: any) => {
    try {
      const value =
        typeof selectedOption === 'object'
          ? selectedOption?.value
          : selectedOption
      if (!value) return

      const data = await systemScreenService.getUpdateDetail(value)
      if (!data) return

      setDataSearchArea((data.dataSearchArea as []) ?? [])
      setDataSearchManual((data.dataSearchManual as []) ?? [])
      setDataView((data.dataView as []) ?? [])
      setDataAddEdit((data.dataAddEdit as []) ?? [])
      setDataUpsertMapping((data.dataUpsertMapping as []) ?? [])
      setDataUpsertMappingDetail((data.dataUpsertMappingDetail as []) ?? [])
      setDataUpload((data.dataUpload as []) ?? [])
      setDataUploadMapping((data.dataUploadMapping as []) ?? [])
      setDataUploadMappingDetail((data.dataUploadMappingDetail as []) ?? [])
      setDataDelete((data.dataDelete as []) ?? [])
      setDataModal((data.dataModal as []) ?? [])
      setDataModalDetail((data.dataModalDetail as []) ?? [])
      setDataExport((data.dataExport as []) ?? [])
      setDataExportFilter((data.dataExportFilter as []) ?? [])
      setDataExportDetail((data.dataExportDetail as []) ?? [])

      const scr: any = data.dataSystemScreen

      form.reset({
        screenCode: scr.ScreenCode || '',
        screenName: scr.ScreenName || '',
        tableName: scr.TableName || '',
        viewApiPath: scr.ViewApiPath || '',
        viewSelectCommand: scr.ViewSelectCommand || '',
        viewOrderBy: scr.ViewOrderBy || '',
        upsertApiPath: scr.UpsertApiPath || '',
        downloadApiPath: scr.DownloadApiPath || '',
        downloadTemplatePath: scr.DownloadTemplatePath || '',
        uploadApiPath: scr.UploadApiPath || '',
        uploadRowHeaderIndex: scr.UploadRowHeaderIndex || '',
      })
    } catch (error) {
      console.error('Error fetching screen details:', error)
    }
  }

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setSelectedTab(newValue) // Change selected tab
  }

  const columnsSearchArea: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ControlCode',
      label: 'Mã control',
      type: 'input',
      width: '250px',
    },
    {
      field: 'ControlName',
      label: 'Tên control',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ControlType',
      label: 'Kiểu control',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionType,
      onchange: value => handleControlTypeChange((value as any)?.value),
    },
    {
      field: 'ControlAction',
      label: 'Tên hàm thực hiện',
      type: 'input',
      width: '150px',
    },
    {
      field: 'controlColor',
      label: 'Màu control',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ControlIcon',
      label: 'Icon hiển thị',
      type: 'input',
      width: '250px',
    },
    {
      field: 'ControlParent',
      label: 'Mã control cha',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsSearchManual: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'ColumnId', label: 'Trường Id', type: 'input', width: '150px' },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'ColumnName', label: 'Tên trường', type: 'input', width: '150px' },
    { field: 'InputType', label: 'Loại nhập', type: 'input', width: '150px' },
    {
      field: 'DefaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    { field: 'RowOrder', label: 'Thứ tự dòng', type: 'input', width: '200px' },
    {
      field: 'ColumnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyName',
      label: 'Tên khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyCondition',
      label: 'Điều kiện khóa ngoại',
      type: 'input',
      width: '150px',
    },
    { field: 'OnInput', label: 'Tên hàm nhập', type: 'input', width: '200px' },
    { field: 'OnChange', label: 'Tên hàm chọn', type: 'input', width: '200px' },
    {
      field: 'Hidden',
      label: 'Ẩn cột',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'SelectCommand',
      label: 'Câu lệnh lấy dữ liệu',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsView: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ColumnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'ColumnName', label: 'Tên trường', type: 'input', width: '150px' },
    {
      field: 'InputType',
      label: 'Kiểu nhập liệu',
      type: 'input',
      width: '150px',
    },
    {
      field: 'Style',
      label: 'Kiểu hiển thị',
      type: 'input',
      width: '150px',
    },
    {
      field: 'Hidden',
      label: 'Ẩn cột',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    { field: 'Width', label: 'Size cột', type: 'input', width: '200px' },
    {
      field: 'SearchVisible',
      label: 'Hiển thị ô tìm kiếm',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'ForeignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyName',
      label: 'Tên khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsAddEdit: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'TableName', label: 'Tên bảng', type: 'input', width: '150px' },
    {
      field: 'ModalAdd',
      label: 'Popup thêm mới',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    {
      field: 'ModalEdit',
      label: 'Popup chỉnh sửa',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'ColumnName', label: 'Tên trường', type: 'input', width: '150px' },
    {
      field: 'UniqueKey',
      label: 'Khóa duy nhất',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    {
      field: 'InputType',
      label: 'Loại nhập',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionInputType,
    },
    {
      field: 'DataType',
      label: 'Kiểu dữ liệu',
      type: 'input',
      width: '250px',
    },
    {
      field: 'ColumnLimit',
      label: 'Giới hạn data',
      type: 'input',
      width: '200px',
    },
    {
      field: 'AllowNull',
      label: 'Trường bắt buộc',
      type: 'autocomplete',
      options: selectOptionNull,
      width: '200px',
    },
    {
      field: 'DefaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ReadOnly',
      label: 'Chỉ đọc',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'Hidden',
      label: 'Ẩn trường',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    { field: 'RowOrder', label: 'Thứ tự dòng', type: 'input', width: '200px' },
    {
      field: 'ColumnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '200px',
    },
    {
      field: 'Formula',
      label: 'Công thức tính',
      type: 'input',
      width: '200px',
    },
    {
      field: 'OnInput',
      label: 'Tên hàm nhập',
      type: 'input',
      width: '200px',
    },
    {
      field: 'OnChange',
      label: 'Tên hàm chọn',
      type: 'input',
      width: '200px',
    },
    { field: 'TabIndex', label: 'Thứ tự tab', type: 'input', width: '200px' },
    { field: 'RowSpan', label: 'Gộp hàng', type: 'input', width: '200px' },
    { field: 'ColumnSpan', label: 'Gộp cột', type: 'input', width: '200px' },
    {
      field: 'SelectCommand',
      label: 'Câu lệnh lấy dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'UpdateAction',
      label: 'Hành động cập nhật',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyId',
      label: 'ID khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ForeignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'autocomplete',
      width: '200px',
      options: dictionaryOptions,
    },
  ]
  const columnsUpsertMapping: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'TableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'InsertAction',
      label: 'Hành động thêm mới',
      type: 'autocomplete',
      width: '200px',
      options: [
        { label: 'Vui lòng chọn', value: ' ' },
        { label: 'Insert', value: 'Insert' },
        { label: 'Update', value: 'Update' },
      ],
    },
    {
      field: 'UpdateAction',
      label: 'Hành động cập nhật',
      type: 'autocomplete',
      width: '200px',
      options: [
        { label: 'Vui lòng chọn', value: ' ' },
        { label: 'Insert', value: 'Insert' },
        { label: 'Update', value: 'Update' },
      ],
    },
    {
      field: 'MappingType',
      label: 'Điều kiện ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'TableData',
      label: 'Bảng dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ConditionMapping',
      label: 'Điều kiện dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'QueryData',
      label: 'Câu truy vấn',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ConditionData',
      label: 'Điều kiện dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ListKeyMapping',
      label: 'Danh sách khóa ánh xạ',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsUpsertMappingDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'TableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ColumnUpsert',
      label: 'Cột upsert',
      type: 'input',
      width: '200px',
    },
    {
      field: 'InputType',
      label: 'Kiểu nhập',
      type: 'input',
      width: '200px',
    },
    {
      field: 'ColumnMapping',
      label: 'Cột ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'MappingTypeException',
      label: 'Loại ánh xạ ngoại lệ',
      type: 'autocomplete',
      width: '200px',
      options: [
        { label: 'Cộng dồn', value: 'Cộng dồn' },
        { label: 'Cộng chuỗi', value: 'Cộng chuỗi' },
      ],
    },
    {
      field: 'Formula',
      label: 'Công thức tính',
      type: 'input',
      width: '200px',
    },
    {
      field: 'DefaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    {
      field: 'KeyMapping',
      label: 'Khóa ánh xạ',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsUpload: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ColumnCode',
      label: 'Mã cột',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ColumnHeader',
      label: 'Tên trường excel',
      type: 'input',
      width: '150px',
    },
    {
      field: 'UniqueKey',
      label: 'Khóa duy nhất',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionNull,
    },
    { field: 'ColumnType', label: 'Loại cột', type: 'input', width: '150px' },
    { field: 'DataType', label: 'Kiểu dữ liệu', type: 'input', width: '150px' },
    {
      field: 'CellAddress',
      label: 'Vị trí ô trong excel',
      type: 'input',
      width: '150px',
    },
    {
      field: 'AllowNull',
      label: 'Trường bắt buộc',
      type: 'autocomplete',
      options: selectOptionNull,
      width: '150px',
    },
    {
      field: 'UpdateAction',
      label: 'Hành động cập nhật',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ForeignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ForeignKeyId',
      label: 'ID khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ForeignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ForeignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'autocomplete',
      width: '150px',
      options: dictionaryOptions,
    },
  ]
  const columnsUploadMapping: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'TableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'InsertAction',
      label: 'Hành động khi thêm',
      type: 'input',
      width: '150px',
    },
    {
      field: 'UpdateAction',
      label: 'Hành động khi cập nhật',
      type: 'input',
      width: '150px',
    },
    {
      field: 'MappingType',
      label: 'Loại ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ConditionMapping',
      label: 'Điều kiện ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ListKeyMapping',
      label: 'Danh sách khóa ánh xạ',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsUploadMappingDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'TableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ColumnUpload',
      label: 'Cột upload',
      type: 'input',
      width: '150px',
    },
    {
      field: 'InputType',
      label: 'Kiểu nhập dữ liệu',
      type: 'input',
      width: '150px',
    },
    {
      field: 'ColumnMapping',
      label: 'Cột ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'MappingTypeException',
      label: 'Loại ánh xạ ngoại lệ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'Formula',
      label: 'Công thức tính',
      type: 'input',
      width: '150px',
    },
    {
      field: 'DefaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsDelete: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'TableName', label: 'Tên bảng', type: 'input', width: '150px' },
    { field: 'TableType', label: 'Loại bảng', type: 'input', width: '150px' },
    { field: 'Condition', label: 'Điều kiện', type: 'input', width: '150px' },

    {
      field: 'MessageException',
      label: 'Thông báo lỗi',
      type: 'input',
      width: '150px',
    },
    {
      field: 'MessageParams',
      label: 'Tham số',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsModal: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ModalId',
      label: 'Mã modal',
      type: 'input',
      width: '150px',
      disabled: true,
    },
    { field: 'ModalName', label: 'Tên modal', type: 'input', width: '150px' },
    {
      field: 'SelectCommand',
      label: 'Câu lệnh select',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsExport: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ExportName',
      label: 'Tên export',
      type: 'input',
      width: '80px',
      disabled: true,
    },
    {
      field: 'SelectCommand',
      label: 'Câu lệnh select',
      type: 'input',
      width: '80px',
    },
    {
      field: 'RowHeaderIndex',
      label: 'Vị trí dòng tiêu đề',
      type: 'input',
      width: '80px',
    },
  ]
  const columnsModalDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'ControlId', label: 'Mã control', type: 'input', width: '150px' },
    {
      field: 'ModalId',
      label: 'Mã modal',
      type: 'input',
      width: '150px',
      disabled: true,
    },
    { field: 'ColumnCode', label: 'Mã cột', type: 'input', width: '150px' },
    {
      field: 'ControlName',
      label: 'Tên control',
      type: 'input',
      width: '150px',
    },
    { field: 'InputType', label: 'Loại nhập', type: 'input', width: '150px' },
    { field: 'RowOrder', label: 'Thứ tự dòng', type: 'input', width: '150px' },
    {
      field: 'ColumnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    { field: 'RowSpan', label: 'Số dòng', type: 'input', width: '150px' },
    { field: 'ColumnSpan', label: 'Số cột', type: 'input', width: '150px' },
  ]
  const columnsExportFilter: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'ControlId', label: 'Mã control', type: 'input', width: '150px' },
    {
      field: 'ExportName',
      label: 'Tên export',
      type: 'input',
      width: '150px',
      disabled: true,
    },
    { field: 'ControlCode', label: 'Mã trường', type: 'input', width: '150px' },
    {
      field: 'ControlName',
      label: 'Tên trường',
      type: 'input',
      width: '150px',
    },
    { field: 'InputType', label: 'Loại nhập', type: 'input', width: '150px' },
    {
      field: 'DefaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '150px',
    },
    { field: 'RowOrder', label: 'Thứ tự dòng', type: 'input', width: '150px' },
    {
      field: 'ColumnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    {
      field: 'SelectCommand',
      label: 'Câu lệnh truy vấn',
      type: 'input',
      width: '150px',
    },
    { field: 'OnInput', label: 'Tên hàm nhập', type: 'input', width: '150px' },
    { field: 'OnChange', label: 'Tên hàm chọn', type: 'input', width: '150px' },
  ]
  const columnsExportDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'ColumnCode', label: 'Mã cột', type: 'input', width: '150px' },
    {
      field: 'ExportName',
      label: 'Tên export',
      type: 'input',
      width: '150px',
      disabled: true,
    },
    {
      field: 'ColumnHeader',
      label: 'Tiêu đề cột',
      type: 'input',
      width: '150px',
    },
    { field: 'ColumnType', label: 'Loại cột', type: 'input', width: '150px' },
    { field: 'DataType', label: 'Kiểu dữ liệu', type: 'input', width: '150px' },
    { field: 'CellAddress', label: 'Địa chỉ ô', type: 'input', width: '150px' },
    {
      field: 'AllowNull',
      label: 'Trường bắt buộc',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionNull,
    },
  ]
  // const columns = tableConfig?.listColumnMiniTable?.map((x) => ({
  //     field: x.columnCode as string,
  //     label: x.columnName as string,
  //     type: x.columnInputType === 'action' || x.columnInputType === 'autocomplete' ? x.columnInputType : 'input',
  //     width: x.columnInputType === 'action' ? '80px' : '200px'
  // })) as ColumnConfig[];
  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      onOk={form.handleSubmit(onSubmit)}
      okText='Lưu'
      cancelText='Đóng'
      maxWidth='lg'
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={3}>
              <HdsFormAutocompleteField
                field={{
                  label: 'Mã màn hình',
                  property: 'screenCode',
                  required: true,
                  disabled: true,
                  value: '',
                  options: screenOptions,
                  placeholder: 'Chọn mã màn hình',
                }}
                form={form}
                // onChangeEnd={screenChange}
              />
            </Grid>

            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Tên màn hình',
                  property: 'screenName',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập tên màn hình',
                }}
                form={form}
                // onChangeEnd={screenChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Tên bảng',
                  property: 'tableName',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập tên bảng',
                }}
                form={form}
                // onChangeEnd={screenChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Api luồng view',
                  property: 'viewApiPath',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập Api luồng view',
                }}
                form={form}
                // onChangeEnd={screenChange}
              />
            </Grid>
          </Grid>
          <Grid container spacing={2}>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'API luồng Download Template',
                  property: 'downloadApiPath',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập API luồng Download Template',
                }}
                form={form}
                //onChangeEnd={productParentChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'API luồng Upsert',
                  property: 'upsertApiPath',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập API luồng Upsert',
                }}
                form={form}
                //onChangeEnd={productParentChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'API luồng Upload',
                  property: 'uploadApiPath',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập API luồng Upload',
                }}
                form={form}
                //onChangeEnd={productParentChange}
              />
            </Grid>
          </Grid>
          <Grid container spacing={2}>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Đường dẫn file mẫu Upload',
                  property: 'downloadTemplatePath',
                  required: false,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập đường dẫn file mẫu Upload',
                }}
                form={form}
                //onChangeEnd={productParentChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Dòng tiêu đề file Upload',
                  property: 'uploadRowHeaderIndex',
                  required: false,
                  value: '',
                  placeholder: 'Nhập dòng tiêu đề file Upload',
                }}
                form={form}
                //onChangeEnd={productParentChange}
              />
            </Grid>
          </Grid>
          <Divider />

          {/* Tab Component */}
          <Tabs
            value={selectedTab}
            onChange={handleTabChange}
            aria-label='Bom tabs'
          >
            <Tab label={`Câu truy vấn luồng View (${dataScreen.length})`} />
            <Tab label={`SearchArea (${dataSearchArea.length})`} />
            <Tab label={`SearchManual (${dataSearchManual.length})`} />

            <Tab label={`View (${dataView.length})`} />
            <Tab label={`Add/Edit (${dataAddEdit.length})`} />
            <Tab label={`UpsertMapping (${dataUpsertMapping.length})`} />
            <Tab
              label={`UpsertMappingDetail (${dataUpsertMappingDetail.length})`}
            />
            <Tab label={`Upload (${dataUpload.length})`} />
            <Tab label={`UploadMapping (${dataUploadMapping.length})`} />
            <Tab
              label={`UploadMappingDetail (${dataUploadMappingDetail.length})`}
            />
            <Tab label={`Delete (${dataDelete.length})`} />
            <Tab label={`Modal (${dataModal.length})`} />
            <Tab label={`ModalDetail (${dataModalDetail.length})`} />
            <Tab label={`Export (${dataExport.length})`} />
            <Tab label={`ExportFilter (${dataExportFilter.length})`} />
            <Tab label={`ExportDetail (${dataExportDetail.length})`} />
          </Tabs>
          {/* <Tab label={`Export (${dataExport.length})`} /> */}
          <Box sx={{ marginTop: 2 }}>
            {/*
             Display content based on selected tab */}
            {selectedTab === 0 && (
              <Grid container spacing={2}>
                <Grid size={12}>
                  <HdsFormTextareaField
                    field={{
                      label: 'Câu select luồng view',
                      property: 'viewSelectCommand',
                      required: true,
                      type: 'textarea',
                      value: '',
                      minRows: 10,
                      placeholder: 'Câu select luồng view',
                    }}
                    form={form}
                  />
                </Grid>
                <Grid size={12}>
                  <HdsFormTextareaField
                    field={{
                      label: 'ORDER BY luồng view',
                      property: 'viewOrderBy',
                      required: true,
                      type: 'textarea',
                      value: '',
                      placeholder: 'ORDER BY luồng view',
                    }}
                    form={form}
                  />
                </Grid>
              </Grid>
            )}

            {/* View */}
            {selectedTab === 3 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataView}
                columns={columnsView}
                dataSource={dataView}
              />
            )}

            {/* SearchArea */}
            {selectedTab === 1 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataSearchArea}
                columns={columnsSearchArea}
                dataSource={dataSearchArea}
              />
            )}

            {/* SearchManual */}
            {selectedTab === 2 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataSearchManual}
                columns={columnsSearchManual}
                dataSource={dataSearchManual}
              />
            )}

            {/* Add/Edit */}
            {selectedTab === 4 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataAddEdit}
                columns={columnsAddEdit}
                dataSource={dataAddEdit}
              />
            )}

            {/* Mapping dữ liệu Thêm/Sửa */}
            {selectedTab === 5 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpsertMapping}
                columns={columnsUpsertMapping}
                dataSource={dataUpsertMapping}
              />
            )}

            {/* Chi tiết Mapping Thêm/Sửa */}
            {selectedTab === 6 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpsertMappingDetail}
                columns={columnsUpsertMappingDetail}
                dataSource={dataUpsertMappingDetail}
              />
            )}

            {/* Upload */}
            {selectedTab === 7 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpload}
                columns={columnsUpload}
                dataSource={dataUpload}
              />
            )}

            {/* Mapping Upload */}
            {selectedTab === 8 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUploadMapping}
                columns={columnsUploadMapping}
                dataSource={dataUploadMapping}
              />
            )}

            {/* Chi tiết Mapping Upload */}
            {selectedTab === 9 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUploadMappingDetail}
                columns={columnsUploadMappingDetail}
                dataSource={dataUploadMappingDetail}
              />
            )}

            {/* Delete */}
            {selectedTab === 10 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataDelete}
                columns={columnsDelete}
                dataSource={dataDelete}
              />
            )}
            {selectedTab === 11 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataModal}
                columns={columnsModal}
                dataSource={dataModal}
              />
            )}
            {selectedTab === 12 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataModalDetail}
                columns={columnsModalDetail}
                dataSource={dataModalDetail}
              />
            )}
            {selectedTab === 13 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataExport}
                columns={columnsExport}
                dataSource={dataExport}
              />
            )}
            {selectedTab === 14 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataExportFilter}
                columns={columnsExportFilter}
                dataSource={dataExportFilter}
              />
            )}
            {selectedTab === 15 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataExportDetail}
                columns={columnsExportDetail}
                dataSource={dataExportDetail}
              />
            )}

            {/* {selectedTab === 5 && (
                            <HdsEditTable
                                setListDeleteId={setListDeleteId}
                                setDataSource={setDataDelete}
                                columns={columnsDelete}
                                dataSource={dataDelete}
                            />
                        )} */}
          </Box>
        </Stack>
      </form>
    </HdsDialogWrapper>
  )
}

export default React.memo(SystemScreenModal)
