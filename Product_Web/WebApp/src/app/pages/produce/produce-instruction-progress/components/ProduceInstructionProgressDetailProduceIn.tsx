import React from 'react'
import { Stack } from '@mui/material'
import { HdsDialogWrapper, HdsViewTable } from '@shared/components'

interface ProduceInstructionProgressDetailProduceInProps {
  open: boolean | undefined
  title?: string
  listData: Record<string, unknown>[]
  onClose: () => void
}
const ProduceInstructionProgressDetailProduceIn: React.FC<
  ProduceInstructionProgressDetailProduceInProps
> = ({ open = false, title = '', listData, onClose }) => {
  const columns = [
    { header: 'Mã chỉ thị sản xuất', accessorKey: 'woNo', width: '200px' },
    { header: 'Mã nhánh SO', accessorKey: 'branchCode', width: '150px' },
    { header: 'Mã đơn hàng', accessorKey: 'soNo', width: '150px' },
    { header: 'Mã sản phẩm', accessorKey: 'productCode', width: '150px' },
    { header: 'Tên sản phẩm', accessorKey: 'productName', width: '200px' },
    {
      header: 'Số lượng kế hoạch',
      accessorKey: 'quantityPlan',
      width: '150px',
      align: 'right',
    },
    {
      header: 'Số lượng thực tế',
      accessorKey: 'quantity',
      width: '150px',
      align: 'right',
    },

    { header: 'Kho', accessorKey: 'warehouseCode', width: '150px' },
    {
      header: 'Ngày nhập kho',
      accessorKey: 'produceDate',
      width: '150px',
      align: 'center',
    },

    { header: 'Công đoạn', accessorKey: 'processCode', width: '150px' },
    {
      header: 'Thứ tự công đoạn',
      accessorKey: 'numberProcess',
      width: '100px',
      align: 'center',
    },
  ]

  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      okVisible={false}
      okText='Lưu'
      cancelText='Đóng'
      maxWidth='md'
    >
      <Stack spacing={2}>
        <HdsViewTable
          columns={columns}
          dataSource={listData}
          actionButtons={[]}
        />
      </Stack>
    </HdsDialogWrapper>
  )
}

export default React.memo(ProduceInstructionProgressDetailProduceIn)
