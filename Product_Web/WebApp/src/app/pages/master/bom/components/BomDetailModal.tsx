import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import { AutocompleteOption } from '@/shared/types';
import masterBomService from '@/shared/api/services/masterBomService';
import HdsEditTable, { ColumnConfig } from '@/shared/components/ui/Table/HdsEditTable';
import { HdsDialogWrapper, HdsFormAutocompleteField, HdsFormInputField } from '@/shared/components';

interface BomDetailModalProps {
  open: boolean;
  title?: string;
  listOption: any;
  handleUpsert: (data: FieldValues) => Promise<void>;
  onClose: () => void;
}

const BomDetailModal: React.FC<BomDetailModalProps> = ({
  open,
  title = 'Chỉnh sửa',
  listOption: { productParentOptions, productOptions, warehouseOptions },
  handleUpsert,
  onClose,
}) => {
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([]);
  const [versionOption, setVersionOption] = useState<AutocompleteOption[]>();
  const form = useForm<FieldValues, unknown, undefined>();

  const onSubmit = async () => {
    const formData = form.getValues();
    const data = { ...formData, dataTable: dataSource };
    await handleUpsert(data);
  };
  const productParentChange = async (value: string) => {
    const data = await masterBomService.getUpdateDetail(value);
    setVersionOption(data.versions as AutocompleteOption[]);
    const resetData = Array.isArray(data.bomUpdateDetails)
      ? data.bomUpdateDetails.map((item: Record<string, unknown>) => ({
        ...item,
        Id: 0,
      }))
      : [];
    setDataSource(resetData);
  };
  const ChangeEndDate = async (value: string) => {
    const updatedDataSource = dataSource.map((x) => ({
      ...x,
      endDate: value,
    }));
    setDataSource(updatedDataSource);
  };
  const ChangeStartDate = async (value: string) => {
    const updatedDataSource = dataSource.map((x) => ({
      ...x,
      startDate: value,
    }));
    setDataSource(updatedDataSource);
  };
  const columns: ColumnConfig[] = [
    { field: 'action', label: '#', type: 'action', width: '80px' },
    { field: 'productChildCode', label: 'Item con', type: 'autocomplete', options: productOptions, width: '250px' },
    { field: 'usageRate', label: 'Tỉ lệ sử dụng', type: 'input', width: '150px' },
    { field: 'ratioNG', label: 'Tỉ lệ NG', type: 'input', width: '150px' },
    { field: 'quantityNG', label: 'NG', type: 'input', width: '150px' },
    {
      field: 'workCenter',
      label: 'Trung tâm sản xuất',
      options: warehouseOptions,
      type: 'autocomplete',
      width: '250px',
    },
    { field: 'startDate', label: 'Ngày bắt đầu', type: 'text', width: '200px' },
    { field: 'endDate', label: 'Ngày kết thúc', type: 'text', width: '200px' },
  ];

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
            <Grid size={3}>
              <HdsFormAutocompleteField
                field={{
                  label: 'Item cha',
                  property: 'productParentCode',
                  required: true,
                  options: productParentOptions,
                  type: 'autocomplete',
                  value: '',
                  placeholder: 'Chọn item cha',
                }}
                form={form}
                onChangeEnd={productParentChange}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Ngày bắt đầu',
                  property: 'startDate',
                  required: true,
                  type: 'date',
                  value: '',
                  placeholder: 'Ngày bắt đầu',
                }}
                form={form}
                onChangeEnd={ChangeStartDate}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Ngày kết thúc',
                  property: 'entDate',
                  required: true,
                  type: 'date',
                  value: '',
                  placeholder: 'Ngày kết thúc',
                }}
                form={form}
                onChangeEnd={ChangeEndDate}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormAutocompleteField
                field={{
                  label: 'Phiên bản',
                  property: 'version',
                  required: true,
                  options: versionOption,
                  type: 'autocomplete',
                  value: '',
                  placeholder: 'Phiên bản',
                }}
                form={form}
              />
            </Grid>
          </Grid>
          <Divider />
          <HdsEditTable setDataSource={setDataSource} columns={columns} dataSource={dataSource} hasAddButton={false} />
        </Stack>
      </form>
    </HdsDialogWrapper>
  );
};

export default React.memo(BomDetailModal);
