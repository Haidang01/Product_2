import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import HdsEditTable, { ColumnConfig } from '@/components/ui/HdsEditTable';
import { HdsDialogWrapper, HdsFormAutocompleteField } from '@/components/ui';
import { ListSelectOptionUpsert } from '..';
import stockWithdrawalService from '@/api/services/produceWithdrawalDetailService';
import { AutocompleteOption } from '@/@types';

interface ProduceWithdrawalDetailAddModalProps {
  open?: boolean;
  title?: string;
  listOption: ListSelectOptionUpsert;
  handleUpsert: (data: FieldValues) => Promise<void>;
  onClose: () => void;
  setListOption: React.Dispatch<React.SetStateAction<ListSelectOptionUpsert>>;
}

const ProduceWithdrawalDetailAddModal: React.FC<ProduceWithdrawalDetailAddModalProps> = ({
  open = false,
  title = 'Chỉnh sửa',
  listOption: { productOptions, woOptions },
  handleUpsert,
  onClose,
  setListOption,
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
    { field: 'productParent', label: 'Sản phẩm cha', type: 'text', disabled: true, width: '200px' },
    { field: 'productCode', label: 'Mã sản phẩm', type: 'text', disabled: true, width: '200px' },
    { field: 'productName', label: 'Sản phẩm con', type: 'text', disabled: true, width: '200px' },
    { field: 'lotNo', label: 'LotNo', type: 'text', disabled: true, width: '200px' },
    { field: 'usageRate', label: 'Tỉ lệ sử dụng', type: 'text', disabled: true, width: '200px' },
    { field: 'withdrawalQuantityPlan', label: 'Kế hoạch trích rút', type: 'text', disabled: true, width: '200px' },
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
  async function handleChangeWo(): Promise<void> {
    const { wo } = form.getValues();
    if (wo) {
      const response = await stockWithdrawalService.getProductOptionsByWo(wo);
      form.setValue('productCode', '');
      setDataSource([]);
      setListDeleteId([]);
      setListOption((prev) => ({
        ...prev,
        productOptions: response,
      }));
    }
  }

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
      maxWidth="md"
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={6}>
              <HdsFormAutocompleteField
                field={{
                  label: 'WO',
                  property: 'wo',
                  required: true,
                  options: woOptions,
                  type: 'autocomplete',
                  value: '',
                  placeholder: 'Chọn Wo',
                }}
                form={form}
                onChangeEnd={handleChangeWo}
              />
            </Grid>
            <Grid size={6}>
              <HdsFormAutocompleteField
                field={{
                  label: 'Sản phẩm',
                  property: 'productCode',
                  required: true,
                  options: productOptions,
                  type: 'autocomplete',
                  value: '',
                  placeholder: 'Chọn sản phẩm',
                }}
                form={form}
                onChangeEnd={getData}
              />
            </Grid>
          </Grid>
          <Divider />
          <HdsEditTable
            setListDeleteId={setListDeleteId}
            hasAddButton={false}
            hasDeleteButton={false}
            setDataSource={setDataSource}
            columns={columnsWithOnChange}
            dataSource={dataSource}
          />
        </Stack>
      </form>
    </HdsDialogWrapper>
  );
};

export default React.memo(ProduceWithdrawalDetailAddModal);
