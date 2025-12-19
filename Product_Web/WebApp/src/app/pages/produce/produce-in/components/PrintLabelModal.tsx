import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { useForm } from 'react-hook-form';
import HdsEditTable, { ColumnConfig } from '@/components/ui/HdsEditTable';
import { HdsDialogWrapper, HdsFormInputField } from '@/components/ui';
import produceInService from '@/api/services/produceInService';

interface PrintLabelModalProps {
  open: boolean;
  title?: string;
  handleSubmit: (data: any) => Promise<void>;
  onClose: () => void;
}

const PrintLabelModal: React.FC<PrintLabelModalProps> = ({ open, title = 'Chỉnh sửa', handleSubmit, onClose }) => {
  const form = useForm();
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([]);

  const onSubmit = async () => {
    const data = dataSource.filter((x: any) => x.checked);
    await handleSubmit(data);
  };

  const columns: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '50px' },
    { field: 'checkBox', label: '', type: 'checkBox', width: '50px', disabledCondition: (row) => row.quantity === 0 },
    { field: 'wo', label: 'Mã chỉ thị sản xuất', type: 'text', width: '150px' },
    { field: 'productCode', label: 'Mã sản phẩm', type: 'text', width: '150px' },
    { field: 'productName', label: 'Tên sản phẩm', type: 'text', width: '150px' },
    { field: 'lotNo', label: 'LotNo', type: 'text', width: '150px' },
    { field: 'quantity', label: 'Số lượng', type: 'text', width: '150px' },
    { field: 'warehouse', label: 'Kho', type: 'text', width: '150px' },
  ];

  const getDataTable = async () => {
    const { produceDate } = form.getValues();
    const response = await produceInService.getPrintData(produceDate);
    setDataSource(response.dataTable);
  };
  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      onOk={form.handleSubmit(onSubmit)}
      okText="In"
      cancelText="Đóng"
      maxWidth="xl"
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={4}>
              <HdsFormInputField
                field={{
                  label: 'Ngày sản xuất',
                  property: 'produceDate',
                  type: 'date',
                }}
                onChangeEnd={getDataTable}
                form={form}
              />
            </Grid>
          </Grid>
          <Divider />
          <HdsEditTable
            setDataSource={setDataSource}
            hasAddButton={false}
            hasDeleteButton={false}
            columns={columns ?? []}
            dataSource={dataSource ?? []}
          />
        </Stack>
      </form>
    </HdsDialogWrapper>
  );
};

export default React.memo(PrintLabelModal);
