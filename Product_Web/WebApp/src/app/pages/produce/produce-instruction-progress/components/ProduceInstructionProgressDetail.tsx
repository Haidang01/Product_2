import React from 'react'
import { Stack } from '@mui/material'
import { HdsDialogWrapper, HdsViewTable } from '@shared/components'

interface ProduceInstructionProgressDetailProps {
  open: boolean | undefined
  title?: string
  listData: Record<string, unknown>[]
  onClose: () => void
}
const ProduceInstructionProgressDetail: React.FC<
  ProduceInstructionProgressDetailProps
> = ({ open = false, title = '', listData, onClose }) => {
  const columns = [
    {
      header: 'Mã chỉ thị sản xuất',
      accessorKey: 'WoNo',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Mã nhánh SO',
      accessorKey: 'BranchCode',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Mã đơn hàng',
      accessorKey: 'SoNo',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Mã sản phẩm',
      accessorKey: 'ProductCode',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Tên sản phẩm',
      accessorKey: 'ProductName',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Số lượng kế hoạch',
      accessorKey: 'QuantityPlan',
      width: '250px',
      align: 'left',
    },
    {
      header: 'Số lượng thực tế',
      accessorKey: 'QuantityReal',
      width: '200px',
      align: 'right',
    },
    {
      header: 'Tỉ lệ',
      accessorKey: 'FinishRate',
      width: '200px',
      align: 'right',
      suffix: '%',
    },
    {
      header: 'Ngày chỉ thị',
      accessorKey: 'PlanDate',
      width: '200px',
      align: 'center',
    },
  ]

  const getRowStyle = (rowData: Record<string, unknown>) => {
    const percentage = Number(rowData['percentage']) || 0

    if (0 < percentage && percentage < 100) {
      return { backgroundColor: '#fff3cd' }
    }

    if (percentage >= 100) {
      return { backgroundColor: '#c3e6cb' }
    }
    return {}
  }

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
          getRowStyle={getRowStyle}
          columns={columns}
          dataSource={listData || []}
          actionButtons={[]}
        />
      </Stack>
    </HdsDialogWrapper>
  )
}

export default React.memo(ProduceInstructionProgressDetail)
