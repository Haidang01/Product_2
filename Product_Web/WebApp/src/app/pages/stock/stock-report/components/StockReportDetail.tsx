import React from 'react';
import { Stack } from '@mui/material';
import { HdsDialogWrapper, HdsViewTable } from '@/components/ui';

interface StockReportDetailProps {
  open: boolean | undefined;
  title?: string;
  listData: Record<string, unknown>[];
  onClose: () => void;
}
const StockReportDetail: React.FC<StockReportDetailProps> = ({
  open = false,
  title = 'Chi tiết tồn kho',
  listData,
  onClose,
}) => {
  const columns = [
    { header: 'Mã sản phẩm', accessorKey: 'product', width: '250px', align: 'left', type: 'text', },
    { header: 'Kho', accessorKey: 'warehouse', width: '250px', align: 'left', type: 'text' },
    { header: 'Vị trí', accessorKey: 'location', width: '250px', align: 'left', type: 'text' },
    { header: 'Số lot', accessorKey: 'lotNo', width: '50px', align: 'left', type: 'text' },
    { header: 'Số lượng tồn kho', accessorKey: 'quantityStock', width: '200px', align: 'right', type: 'text' },
    { header: 'Ngày nhập kho', accessorKey: 'stockInDate', width: '200px', align: 'center', type: 'text' },
  ];

  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      okVisible={false}
      okText="Lưu"
      cancelText="Đóng"
      maxWidth="md"
    >
      <Stack spacing={2}>
        <HdsViewTable
          columns={columns}
          dataSource={listData}
          actionButtons={[]}
        />
      </Stack>
    </HdsDialogWrapper>
  );
};

export default React.memo(StockReportDetail);
