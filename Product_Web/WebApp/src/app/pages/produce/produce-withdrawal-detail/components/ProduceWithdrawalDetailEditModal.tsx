import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import HdsEditTable, { ColumnConfig } from '@/components/ui/HdsEditTable';
import { HdsDialogWrapper, HdsFormInputField } from '@/components/ui';
import { ListDataOptionUpsert } from '..';
import stockWithdrawalService from '@/api/services/produceWithdrawalDetailService';
import { AutocompleteOption } from '@/@types';

interface ProduceWithdrawalDetailEditModalProps {
  open?: boolean;
  title?: string;
  valueOption: ListDataOptionUpsert;
  handleUpsert: (data: FieldValues) => Promise<void>;
  onClose: () => void;
}

const ProduceWithdrawalDetailEditModal: React.FC<ProduceWithdrawalDetailEditModalProps> = ({
  open = false,
  title = 'Chỉnh sửa',
  valueOption: { wo, productCode },
  handleUpsert,
  onClose,
}) => {
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([]);
  const form = useForm();
  const [listDeleteId, setListDeleteId] = useState<string[]>([]);

  const onSubmit = async () => {
    const formData = form.getValues();
    const data = { ...formData, dataTable: dataSource, listDeleteId };
    await handleUpsert(data);
  };
  const changeQuantity = (value: string | AutocompleteOption, index: number) => {
    const updatedDataSource = [...dataSource];
    updatedDataSource[index] = {
      ...updatedDataSource[index],
      withdrawalQty: typeof value === 'string' ? value : (value?.label ?? ''),
    };
    setDataSource(updatedDataSource);
  };

  const columns: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '50px' },
    {
      field: 'productParent',
      label: 'Sản phẩm cha',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'productCode',
      label: 'Mã sản phẩm',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'productName',
      label: 'Sản phẩm con',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'lotNo',
      label: 'LotNo',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'usageRate',
      label: 'Tỉ lệ sử dụng',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'withdrawalQuantityPlan',
      label: 'Kế hoạch trích rút',
      type: 'text',
      disabled: true,
      width: '200px',
    },
    {
      field: 'withdrawalQty',
      label: 'Thực tế trích rút',
      type: 'input',
      disabled: true,
      width: '200px',
    },
  ];

  const getData = async () => {
    const { productCode, wo } = form.getValues();
    if (productCode && wo) {
      const response = await stockWithdrawalService.getEditDetail(productCode, wo);
      setDataSource(response);
    }
  };

  const columnsWithOnChange = columns.map((col) =>
    col.field === 'withdrawalQty' ? { ...col, onchange: changeQuantity } : col,
  );

  return (
    <HdsDialogWrapper
      open={open}
      title={title}
      onClose={onClose}
      onOk={form.handleSubmit(onSubmit)}
      okText="Lưu"
      cancelText="Đóng"
      maxWidth="lg"
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={4}>
              <HdsFormInputField
                field={{
                  label: 'WO',
                  property: 'wo',
                  required: true,
                  type: 'text',
                  value: wo,
                  width: '350px',
                  readOnly: true,
                }}
                form={form}
                onChangeEnd={getData}
              />
            </Grid>
            <Grid size={4}>
              <HdsFormInputField
                field={{
                  label: 'Sản phẩm',
                  property: 'productCode',
                  required: true,
                  type: 'text',
                  value: productCode,
                  readOnly: true,
                }}
                form={form}
                onChangeEnd={getData}
              />
            </Grid>
            <Grid size={4}>
              <HdsFormInputField
                field={{
                  label: 'Lý do chỉnh sửa',
                  property: 'updateDicription',
                  required: true,
                  type: 'text',
                  value: '',
                  placeholder: 'Lý do chỉnh sửa',
                }}
                form={form}
              />
            </Grid>
          </Grid>
          <Divider />
          <HdsEditTable
            setListDeleteId={setListDeleteId}
            setDataSource={setDataSource}
            columns={columnsWithOnChange}
            dataSource={dataSource}
          />
        </Stack>
      </form>
    </HdsDialogWrapper>
  );
};

export default React.memo(ProduceWithdrawalDetailEditModal);
