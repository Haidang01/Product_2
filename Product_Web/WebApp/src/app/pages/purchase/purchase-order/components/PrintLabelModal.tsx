import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import { AutocompleteOption } from '@/shared/types';
import HdsEditTable, { ColumnConfig } from '@/shared/components/ui/Table/HdsEditTable';
import purchaseOrderService from '@/shared/api/services/purchaseOrderService';
import { HdsDialogWrapper, HdsFormAutocompleteField, HdsFormInputField } from '@/shared/components';

interface PrintLabelModalProps {
  open: boolean;
  title?: string;
  handleSubmit: (data: any) => Promise<void>;
  onClose: () => void;
}

const PrintLabelModal: React.FC<PrintLabelModalProps> = ({ open, title, handleSubmit, onClose }) => {
  const form = useForm<FieldValues, unknown, undefined>();
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([]);
  const [listPoNo, setListPoNo] = useState<AutocompleteOption[]>([]);

  const onSubmit = async () => {
    const data = dataSource.filter((x: any) => x.checked);
    await handleSubmit(data);
  };

  const columns: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '50px' },
    { field: 'checkBox', label: '', type: 'checkBox', width: '50px', disabledCondition: (row) => row.quantity === 0 },
    { field: 'poNo', label: 'Mã đơn nhập kho', type: 'text', width: '150px' },
    { field: 'productCode', label: 'Mã sản phẩm', type: 'text', width: '150px' },
    { field: 'productName', label: 'Tên sản phẩm', type: 'text', width: '150px' },
    { field: 'lotNo', label: 'LotNo', type: 'text', width: '150px' },
    { field: 'quantity', label: 'Số lượng', type: 'text', width: '150px' },
  ];
  const getListPoNo = async () => {
    const { orderDate } = form.getValues();
    const poNos = await purchaseOrderService.getListPoNo(orderDate);
    setListPoNo(poNos);
  };

  const getDataTable = async () => {
    const { orderDate, poNo } = form.getValues();
    const response = await purchaseOrderService.getPrintData(orderDate, poNo || '');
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
                  label: 'Ngày đặt hàng',
                  property: 'orderDate',
                  type: 'date',
                  value: form.getValues('orderDate') || '',
                }}
                onChangeEnd={() => {
                  getListPoNo();
                  getDataTable();
                }}
                form={form}
              />
            </Grid>
            <Grid size={4}>
              <HdsFormAutocompleteField
                field={{
                  label: 'Mã đơn hàng ',
                  property: 'poNo',
                  required: false,
                  options: listPoNo || [],
                  type: 'autocomplete',
                  value: listPoNo?.length > 0 && listPoNo[0] ? listPoNo[0].value : '',
                  placeholder: 'Chọn mã đơn hàng',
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
