import React, { useState } from 'react';
import { Stack, Grid2 as Grid, Divider } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import { AutocompleteOption } from '@/shared/types';
import useFetchControl from '@/shared/hooks/useFetchControl';
import masterBomService from '@/shared/api/services/masterBomService';
import HdsEditTable, { ColumnConfig } from '@/shared/components/ui/Table/HdsEditTable';
import { HdsDialogWrapper, HdsFormAutocompleteField, HdsFormInputField } from '@/shared/components';

interface BomEditModalProps {
  open: boolean;
  title?: string;
  listOption: any;
  handleUpsert: (data: any) => Promise<void>;
  onClose: () => void;
}

const BomEditModal: React.FC<BomEditModalProps> = ({
  open,
  title = 'Chỉnh sửa',
  listOption: { productParentBomOptions, productOptions, warehouseOptions, bomTypeOptions },
  handleUpsert,
  onClose,
}) => {
  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([]);
  const [versionOption, setVersionOption] = useState<AutocompleteOption[]>();
  const [, setListDeleteId] = React.useState<string[]>([]);
  const form = useForm<FieldValues, unknown, undefined>();
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl('MasterBom');
  useEffect(() => {
    refreshTableConfig();
  }, []);

  const onSubmit = async () => {
    const formData = form.getValues();
    const data = { ...formData, dataTable: dataSource };
    await handleUpsert(data);
  };
  const productParentChange = async (value: string) => {
    const data = await masterBomService.getUpdateDetail(value);
    setVersionOption(data.versions);
    console.log(data.bomUpdateDetails[0].startDate);

    form.setValue('startDate', data.bomUpdateDetails[0].startDate);
    form.setValue('classification', data.classification);
    form.setValue('version', data.version);
    form.setValue('formula', data.formula);

    setDataSource(data.bomUpdateDetails);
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

  const changeProductChildCode = async (option: AutocompleteOption, index: number) => {
    const data = await masterBomService.getClassificationByProductCode(option.value);
    const updatedDataSource = [...dataSource];
    const type = data === 'Raw' ? 'Percent' : 'Rate';
    updatedDataSource[index] = {
      ...updatedDataSource[index],
      bomType: bomTypeOptions.find((x: any) => x.value === type)?.label,
      productChildCode: option.value,
      classification: data,
    };
    setDataSource(updatedDataSource);
  };

  const columns = tableConfig?.listColumnMiniTable?.map((x) => {
    const { columnCode, columnName, columnInputType, columnDataType } = x as any;
    const optionsMap: Record<string, any> = {
      productChildCode: productOptions,
      manufactor: warehouseOptions,
      bomType: bomTypeOptions,
    };
    return {
      field: columnCode as string,
      label: columnName as string,
      type: columnInputType as string,
      inputType: columnInputType === 'input' ? (columnDataType as string | undefined) : undefined,
      options: optionsMap[columnCode as string],
      width: columnInputType === 'action' ? '80px' : '250px',
      onchange: columnCode === 'productChildCode' ? changeProductChildCode : undefined,
    } as ColumnConfig;
  });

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
                  options: productParentBomOptions,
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
                  label: 'Loại',
                  property: 'classification',
                  type: 'text',
                  value: '',
                }}
                form={form}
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
                  property: 'endDate',
                  required: false,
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

            <Grid size={3}>
              <HdsFormInputField
                field={{
                  label: 'Formula',
                  property: 'formula',
                  required: true,
                  type: 'text',
                  value: '',
                  placeholder: 'Formula',
                }}
                form={form}
              />
            </Grid>
          </Grid>
          <Divider />
          <HdsEditTable
            setListDeleteId={setListDeleteId}
            setDataSource={setDataSource}
            columns={columns as any}
            dataSource={dataSource}
          />
        </Stack>
      </form>
    </HdsDialogWrapper>
  );
};

export default React.memo(BomEditModal);
