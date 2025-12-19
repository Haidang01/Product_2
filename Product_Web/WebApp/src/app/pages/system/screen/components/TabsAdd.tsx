import React, { useState } from 'react'
import { Stack, Grid2 as Grid, Divider } from '@mui/material'
import { FieldValues, useForm } from 'react-hook-form'
import { Tabs, Tab, Box } from '@mui/material'
import {
  HdsDialogWrapper,
  HdsFormInputField,
  HdsEditTable,
} from '@/shared/components'
import { ColumnConfig } from '@/shared/components/ui/Table/HdsEditTable'
import useFetchControl from '@/shared/hooks/useFetchControl'
import { bool } from 'sharp'
import { HdsFormTextareaField } from '@shared/components'
import systemScreenService from '@shared/api/services/screenServices.ts'

interface SystemScreenProps {
  open: boolean
  title?: string
  handleUpsert: (data: any) => Promise<void>
  onClose: () => void
}

const SystemScreenModal: React.FC<SystemScreenProps> = ({
  open,
  title = 'Thêm mới',
  handleUpsert,
  onClose,
}) => {
  const [dataScreen, setDataScreen] = useState<Record<string, unknown>[]>([])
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

  const form = useForm<FieldValues, unknown, undefined>()
  const { data: tableConfig, refetch: refreshTableConfig } =
    useFetchControl('SystemScreen')

  useEffect(() => {
    refreshTableConfig()
  }, [])

  const onSubmit = async () => {
    const formData = form.getValues()
    const data = {
      ...formData,
      dataSearchArea,
      dataSearchManual: (dataSearchManual as Record<string, any>[]).map(x => ({
        ...x,
        rowOrder: +x.rowOrder,
        columnOrder: +x.columnOrder,
        hidden: Boolean(x.hidden),
      })),

      dataView: (dataView as Record<string, any>[]).map(x => ({
        ...x,
        columnNumber: +x.columnNumber,
        columnHidden: Boolean(x.columnHidden),
        searchVisible: Boolean(x.searchVisible),
      })),
      dataAddEdit: (dataAddEdit as Record<string, any>[]).map(x => ({
        ...x,
        columnOrder: +x.columnOrder,
        rowOrder: +x.rowOrder,
        tabIndex: +x.tabIndex,
        rowSpan: +x.rowSpan,
        columnSpan: +x.columnSpan,
        modalAdd: Boolean(x.modalAdd),
        modalEdit: Boolean(x.modalEdit),
        uniqueKey: Boolean(x.uniqueKey),
        allowNull: Boolean(x.allowNull),
        readOnly: Boolean(x.readOnly),
        hidden: Boolean(x.hidden),
      })),
      dataUpsertMapping,
      dataUpsertMappingDetail: (
        dataUpsertMappingDetail as Record<string, any>[]
      ).map(x => ({
        ...x,
        keyMapping: Boolean(x.keyMapping),
      })),
      dataUpload: (dataUpload as Record<string, any>[]).map(x => ({
        ...x,
        uniqueKey: Boolean(x.uniqueKey),
        allowNull: Boolean(x.allowNull),
      })),
      dataUploadMapping,
      dataUploadMappingDetail,
      dataExport: (dataExport as Record<string, any>[]).map(x => ({
        ...x,
        rowHeaderIndex: +x.rowHeaderIndex,
      })),
      dataDelete,
      dataModal,
      dataModalDetail: (dataModalDetail as Record<string, any>[]).map(x => ({
        ...x,
        columnOrder: +x.columnOrder,
        rowOrder: +x.rowOrder,
        rowSpan: +x.rowSpan,
        columnSpan: +x.columnSpan,
      })),
      dataExportFilter: (dataExportFilter as Record<string, any>[]).map(x => ({
        ...x,
        columnOrder: +x.columnOrder,
        rowOrder: +x.rowOrder,
      })),
      dataExportDetail: (dataExportDetail as Record<string, any>[]).map(x => ({
        ...x,
        allowNull: Boolean(x.allowNull),
      })),
    }
    await handleUpsert(data)
  }

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setSelectedTab(newValue) // Change selected tab
  }
  const [disabledParent, setDisabledParent] = useState(true)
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
    { label: 'Có', value: false },
    { label: 'Không', value: true },
  ]
  const selectOptionType = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'Button', value: 'Button' },
    { label: 'Dropdown', value: 'Dropdown' },
    { label: 'DropdownItem', value: 'DropdownItem' },
  ]
  const selectOptionInputType = [
    { label: 'Vui lòng chọn', value: ' ' },
    { label: 'text', value: 'text' },
    { label: 'number', value: 'number' },
    { label: 'autocomplete', value: 'numautocompleteber' },
  ]
  const columnsScreen: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'viewSelectCommand',
      label: 'Câu select luồng view',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsSearchArea: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'ControlCode',
      label: 'Mã control',
      type: 'input',
      width: '250px',
    },
    {
      field: 'controlName',
      label: 'Tên control',
      type: 'input',
      width: '150px',
    },
    {
      field: 'controlType',
      label: 'Kiểu control',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionType,
      onchange: value => handleControlTypeChange((value as any)?.value),
    },
    {
      field: 'controlAction',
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
      field: 'controlIcon',
      label: 'Icon hiển thị',
      type: 'input',
      width: '250px',
    },
    {
      field: 'controlParent',
      label: 'Mã control cha',
      type: 'input',
      width: '200px',
      disabled: disabledParent,
    },
  ]
  const columnsSearchManual: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'columnId', label: 'Trường Id', type: 'input', width: '150px' },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'columnName', label: 'Tên trường', type: 'input', width: '150px' },
    { field: 'inputType', label: 'Loại nhập', type: 'input', width: '150px' },
    {
      field: 'defaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    { field: 'rowOrder', label: 'Thứ tự dòng', type: 'input', width: '200px' },
    {
      field: 'columnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyName',
      label: 'Tên khóa ngoại',
      type: 'input',
      width: '200px',
    },
    { field: 'condition', label: 'Điều kiện', type: 'input', width: '150px' },
    {
      field: 'foreignKeyCondition',
      label: 'Điều kiện khóa ngoại',
      type: 'input',
      width: '150px',
    },
    { field: 'onInput', label: 'Tên hàm nhập', type: 'input', width: '200px' },
    { field: 'onChange', label: 'Tên hàm chọn', type: 'input', width: '200px' },
    {
      field: 'hidden',
      label: 'Ẩn cột',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'selectCommand',
      label: 'Câu lệnh lấy dữ liệu',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsView: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'columnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'columnName', label: 'Tên trường', type: 'input', width: '150px' },
    {
      field: 'inputType',
      label: 'Kiểu nhập liệu',
      type: 'input',
      width: '150px',
    },
    {
      field: 'style',
      label: 'Kiểu hiển thị',
      type: 'input',
      width: '150px',
    },
    {
      field: 'hidden',
      label: 'Ẩn cột',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    { field: 'width', label: 'Size cột', type: 'input', width: '200px' },
    {
      field: 'searchVisible',
      label: 'Hiển thị ô tìm kiếm',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'foreignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyName',
      label: 'Tên khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsAddEdit: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'tableName', label: 'Tên bảng', type: 'input', width: '150px' },
    {
      field: 'modalAdd',
      label: 'Popup thêm mới',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    {
      field: 'modalEdit',
      label: 'Popup chỉnh sửa',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    { field: 'ColumnCode', label: 'Mã trường', type: 'input', width: '150px' },
    { field: 'columnName', label: 'Tên trường', type: 'input', width: '150px' },
    {
      field: 'uniqueKey',
      label: 'Khóa duy nhất',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '150px',
    },
    {
      field: 'inputType',
      label: 'Loại nhập',
      type: 'autocomplete',
      width: '150px',
      options: selectOptionInputType,
    },
    {
      field: 'dataType',
      label: 'Kiểu dữ liệu',
      type: 'input',
      width: '250px',
    },
    {
      field: 'columnLimit',
      label: 'Giới hạn data',
      type: 'input',
      width: '200px',
    },
    {
      field: 'allowNull',
      label: 'Trường bắt buộc',
      type: 'autocomplete',
      options: selectOptionNull,
      width: '200px',
    },
    {
      field: 'defaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    {
      field: 'readOnly',
      label: 'Chỉ đọc',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    {
      field: 'hidden',
      label: 'Ẩn trường',
      type: 'autocomplete',
      options: selectOptionBooleans,
      width: '200px',
    },
    { field: 'rowOrder', label: 'Thứ tự dòng', type: 'input', width: '200px' },
    {
      field: 'columnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '200px',
    },
    {
      field: 'formula',
      label: 'Công thức tính',
      type: 'input',
      width: '200px',
    },
    {
      field: 'onInput',
      label: 'Tên hàm nhập',
      type: 'input',
      width: '200px',
    },
    {
      field: 'onChange',
      label: 'Tên hàm chọn',
      type: 'input',
      width: '200px',
    },
    { field: 'tabIndex', label: 'Thứ tự tab', type: 'input', width: '200px' },
    { field: 'rowSpan', label: 'Gộp hàng', type: 'input', width: '200px' },
    { field: 'columnSpan', label: 'Gộp cột', type: 'input', width: '200px' },
    {
      field: 'selectCommand',
      label: 'Câu lệnh lấy dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'updateAction',
      label: 'Hành động cập nhật',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyName',
      label: 'Tên khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyId',
      label: 'ID khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '200px',
    },
    {
      field: 'foreignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'autocomplete',
      width: '200px',
      options: dictionaryOptions,
    },
    {
      field: 'foreignKeyCodition',
      label: 'Điều kiện khóa ngoại',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsUpsertMapping: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'tableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'insertAction',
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
      field: 'updateAction',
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
      field: 'mappingType',
      label: 'Điều kiện ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'tableData',
      label: 'Bảng dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'conditionMapping',
      label: 'Điều kiện dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'queryData',
      label: 'Câu truy vấn',
      type: 'input',
      width: '200px',
    },
    {
      field: 'conditionData',
      label: 'Điều kiện dữ liệu',
      type: 'input',
      width: '200px',
    },
    {
      field: 'listKeyMapping',
      label: 'Danh sách khóa ánh xạ',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsUpsertMappingDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'tableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'columnUpsert',
      label: 'Cột upsert',
      type: 'input',
      width: '200px',
    },
    {
      field: 'inputType',
      label: 'Kiểu nhập',
      type: 'input',
      width: '200px',
    },
    {
      field: 'columnMapping',
      label: 'Cột ánh xạ',
      type: 'input',
      width: '200px',
    },
    {
      field: 'mappingTypeException',
      label: 'Loại ánh xạ ngoại lệ',
      type: 'autocomplete',
      width: '200px',
      options: [
        { label: 'Cộng dồn', value: 'Cộng dồn' },
        { label: 'Cộng chuỗi', value: 'Cộng chuỗi' },
      ],
    },
    {
      field: 'formula',
      label: 'Công thức tính',
      type: 'input',
      width: '200px',
    },
    {
      field: 'defaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '200px',
    },
    {
      field: 'keyMapping',
      label: 'Khóa ánh xạ',
      type: 'input',
      width: '200px',
    },
  ]
  const columnsUpload: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'columnCode',
      label: 'Mã cột',
      type: 'input',
      width: '150px',
    },
    {
      field: 'columnHeader',
      label: 'Tên trường excel',
      type: 'input',
      width: '150px',
    },
    {
      field: 'uniqueKey',
      label: 'Khóa duy nhất',
      type: 'input',
      width: '150px',
    },
    { field: 'columnType', label: 'Loại cột', type: 'input', width: '150px' },
    { field: 'dataType', label: 'Kiểu dữ liệu', type: 'input', width: '150px' },
    {
      field: 'cellAddress',
      label: 'Vị trí ô trong excel',
      type: 'input',
      width: '150px',
    },
    {
      field: 'allowNull',
      label: 'Trường bắt buộc',
      type: 'autocomplete',
      options: selectOptionNull,
      width: '150px',
    },
    {
      field: 'updateAction',
      label: 'Hành động cập nhật',
      type: 'input',
      width: '150px',
    },
    {
      field: 'foreignKeyTable',
      label: 'Bảng khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'foreignKeyId',
      label: 'ID khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'foreignKeyCode',
      label: 'Code khóa ngoại',
      type: 'input',
      width: '150px',
    },
    {
      field: 'foreignKeyDictionary',
      label: 'Mã loại Dictionary',
      type: 'input',
      width: '150px',
      options: dictionaryOptions,
    },
  ]
  const columnsUploadMapping: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'tableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'insertAction',
      label: 'Hành động khi thêm',
      type: 'input',
      width: '150px',
    },
    {
      field: 'updateAction',
      label: 'Hành động khi cập nhật',
      type: 'input',
      width: '150px',
    },
    {
      field: 'mappingType',
      label: 'Loại ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'conditionMapping',
      label: 'Điều kiện ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'listKeyMapping',
      label: 'Danh sách khóa ánh xạ',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsUploadMappingDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    {
      field: 'tableMapping',
      label: 'Bảng ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'columnUpload',
      label: 'Cột upload',
      type: 'input',
      width: '150px',
    },
    {
      field: 'inputType',
      label: 'Kiểu nhập dữ liệu',
      type: 'input',
      width: '150px',
    },
    {
      field: 'columnMapping',
      label: 'Cột ánh xạ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'mappingTypeException',
      label: 'Loại ánh xạ ngoại lệ',
      type: 'input',
      width: '150px',
    },
    {
      field: 'formula',
      label: 'Công thức tính',
      type: 'input',
      width: '150px',
    },
    {
      field: 'defaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsDelete: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'tableName', label: 'Tên bảng', type: 'input', width: '150px' },
    { field: 'tableType', label: 'Loại bảng', type: 'input', width: '150px' },
    { field: 'condition', label: 'Điều kiện', type: 'input', width: '150px' },
    {
      field: 'messageException',
      label: 'Thông báo lỗi',
      type: 'input',
      width: '150px',
    },
    {
      field: 'messageParams',
      label: 'Tham số',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsModal: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'modalId', label: 'Mã modal', type: 'input', width: '150px' },
    { field: 'modalName', label: 'Tên modal', type: 'input', width: '150px' },
    {
      field: 'selectCommand',
      label: 'Câu lệnh select',
      type: 'input',
      width: '150px',
    },
  ]
  const columnsExport: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'exportName', label: 'Tên export', type: 'input', width: '80px' },
    {
      field: 'selectCommand',
      label: 'Câu lệnh select',
      type: 'input',
      width: '80px',
    },
    {
      field: 'rowHeaderIndex',
      label: 'Vị trí dòng tiêu đề',
      type: 'input',
      width: '80px',
    },
  ]
  const columnsModalDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'controlId', label: 'Mã control', type: 'input', width: '150px' },
    { field: 'modalId', label: 'Mã modal', type: 'input', width: '150px' },
    { field: 'columnCode', label: 'Mã cột', type: 'input', width: '150px' },
    {
      field: 'controlName',
      label: 'Tên control',
      type: 'input',
      width: '150px',
    },
    { field: 'inputType', label: 'Loại nhập', type: 'input', width: '150px' },
    { field: 'rowOrder', label: 'Thứ tự dòng', type: 'input', width: '150px' },
    {
      field: 'columnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    { field: 'rowSpan', label: 'Số dòng', type: 'input', width: '150px' },
    { field: 'columnSpan', label: 'Số cột', type: 'input', width: '150px' },
  ]
  const columnsExportFilter: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'controlId', label: 'Mã control', type: 'input', width: '150px' },
    { field: 'exportName', label: 'Tên export', type: 'input', width: '150px' },
    { field: 'controlCode', label: 'Mã trường', type: 'input', width: '150px' },
    {
      field: 'controlName',
      label: 'Tên trường',
      type: 'input',
      width: '150px',
    },
    { field: 'inputType', label: 'Loại nhập', type: 'input', width: '150px' },
    {
      field: 'defaultValue',
      label: 'Giá trị mặc định',
      type: 'input',
      width: '150px',
    },
    { field: 'rowOrder', label: 'Thứ tự dòng', type: 'input', width: '150px' },
    {
      field: 'columnOrder',
      label: 'Thứ tự cột',
      type: 'input',
      width: '150px',
    },
    {
      field: 'selectCommand',
      label: 'Câu lệnh truy vấn',
      type: 'input',
      width: '150px',
    },
    { field: 'onInput', label: 'Tên hàm nhập', type: 'input', width: '150px' },
    { field: 'onChange', label: 'Tên hàm chọn', type: 'input', width: '150px' },
  ]
  const columnsExportDetail: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'columnCode', label: 'Mã cột', type: 'input', width: '150px' },
    { field: 'exportName', label: 'Tên export', type: 'input', width: '150px' },
    {
      field: 'columnHeader',
      label: 'Tiêu đề cột',
      type: 'input',
      width: '150px',
    },
    { field: 'columnType', label: 'Loại cột', type: 'input', width: '150px' },
    { field: 'dataType', label: 'Kiểu dữ liệu', type: 'input', width: '150px' },
    { field: 'cellAddress', label: 'Địa chỉ ô', type: 'input', width: '150px' },
    {
      field: 'allowNull',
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
      maxWidth={'xl'}
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Mã màn hình',
                  property: 'screenCode',
                  required: true,
                  type: 'text',
                  value: '',
                  placeholder: 'Nhập mã màn hình',
                }}
                form={form}
                //onChangeEnd={productParentChange}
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
                //onChangeEnd={productParentChange}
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
                //onChangeEnd={productParentChange}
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
                //onChangeEnd={productParentChange}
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
          <Box sx={{ marginTop: 2 }}>
            {/* Display content based on selected tab */}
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
                    //onChangeEnd={productParentChange}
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
                    //onChangeEnd={productParentChange}
                  />
                </Grid>
              </Grid>
            )}
            {selectedTab === 1 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataSearchArea}
                columns={columnsSearchArea}
                dataSource={dataSearchArea}
              />
            )}
            {selectedTab === 2 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataSearchManual}
                columns={columnsSearchManual}
                dataSource={dataSearchManual}
              />
            )}
            {selectedTab === 3 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataView}
                columns={columnsView}
                dataSource={dataView}
              />
            )}
            {selectedTab === 4 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataAddEdit}
                columns={columnsAddEdit}
                dataSource={dataAddEdit}
              />
            )}
            {selectedTab === 5 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpsertMapping}
                columns={columnsUpsertMapping}
                dataSource={dataUpsertMapping}
              />
            )}

            {selectedTab === 6 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpsertMappingDetail}
                columns={columnsUpsertMappingDetail}
                dataSource={dataUpsertMappingDetail}
              />
            )}
            {selectedTab === 7 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUpload}
                columns={columnsUpload}
                dataSource={dataUpload}
              />
            )}
            {selectedTab === 8 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUploadMapping}
                columns={columnsUploadMapping}
                dataSource={dataUploadMapping}
              />
            )}
            {selectedTab === 9 && (
              <HdsEditTable
                setListDeleteId={setListDeleteId}
                setDataSource={setDataUploadMappingDetail}
                columns={columnsUploadMappingDetail}
                dataSource={dataUploadMappingDetail}
              />
            )}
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
