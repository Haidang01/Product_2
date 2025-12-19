import React from 'react'
import { HdsDialogWrapper, HdsEditTable } from '@shared/components'
import { ColumnConfig } from '@shared/components/ui/Table/HdsEditTable.tsx'

interface PrintLabelModalProps {
  open: boolean
  title?: string
  dataSource?: Record<string, unknown>[]
  onClose: () => void
}

const DetailModal: React.FC<PrintLabelModalProps> = ({
  open,
  title = 'Chỉnh sửa',
  onClose,
  dataSource,
}) => {
  const columns: ColumnConfig[] = [
    {
      field: 'ProductCode',
      label: 'Mã sản phẩm',
      type: 'text',
      width: '150px',
    },
    {
      field: 'ProductName',
      label: 'Tên sản phẩm',
      type: 'text',
      width: '150px',
    },
    { field: 'Unit', label: 'ĐVT', type: 'text', width: '150px' },
    { field: 'WarehouseCode', label: 'Kho', type: 'text', width: '150px' },
    { field: 'LocationCode', label: 'Vị trí', type: 'text', width: '150px' },
    {
      field: 'StartQty',
      label: 'SL đầu kỳ',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'Quantity',
      label: 'Nhập trong kỳ',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityShip',
      label: 'Xuất trong kỳ',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityNG',
      label: 'Hàng NG',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'EndQty',
      label: 'SL tồn cuối',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityCarton',
      label: 'SL Carton',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityPallet',
      label: 'SL Pallet',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityStockMin',
      label: 'Tồn kho tối thiểu',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'QuantityStockMax',
      label: 'Tồn kho tối đa',
      type: 'text',
      width: '150px',
      align: 'right',
    },
    {
      field: 'StockInDate',
      label: 'Ngày nhập gần nhất',
      type: 'text',
      width: '150px',
      align: 'center',
    },
  ]
  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      okText='Lưu'
      cancelText='Đóng'
      maxWidth='xl'
    >
      <HdsEditTable
        hasAddButton={false}
        hasDeleteButton={false}
        columns={columns ?? []}
        dataSource={dataSource ?? []}
      />
    </HdsDialogWrapper>
  )
}

export default React.memo(DetailModal)
