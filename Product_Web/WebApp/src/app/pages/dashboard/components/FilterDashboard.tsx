import React from 'react';
import { useForm, Controller, FieldValues } from 'react-hook-form';
import { Box, Select, MenuItem, FormControl, Button } from '@mui/material';
import FilterListIcon from '@mui/icons-material/FilterList';
import { getYear } from 'date-fns';
import { useTranslation } from 'react-i18next';
import { HdsFormInputField } from '@/shared/components';

interface FilterComponentProps {
  handleSearch: (searchDto: Record<string, unknown>) => Promise<void>;
}

const FilterComponent: React.FC<FilterComponentProps> = ({ handleSearch }) => {
  const { t } = useTranslation();
  const currentYear = getYear(new Date()).toString();
  const form = useForm<FieldValues, unknown, undefined>({
    defaultValues: {
      type: 'year',
      value: currentYear,
      year: currentYear,
    },
  });

  const filterType = form.watch('type');

  // Gửi dữ liệu sau khi validate
  const onSubmit = () => {
    // eslint-disable-next-line @typescript-eslint/no-unused-vars
    const { value, ...rest } = form.getValues();
    handleSearch({ ...rest, [String(form.getValues("type"))]: form.getValues("value") });
  };

  return (
    <form onSubmit={form.handleSubmit(onSubmit)} >
      <Box display="flex" gap={2} mb={2} alignItems="center" justifyContent={"start"}>
        {/* Lựa chọn loại lọc */}
        <FormControl size="small" sx={{ minWidth: 150 }}>
          <Controller
            name="type"
            control={form.control}
            render={({ field }) => (
              <Select
                {...field}
                onChange={(e) => {
                  form.setValue('value', '');
                  form.setValue('year', '2025');
                  field.onChange(e);
                }}
              >
                <MenuItem value="week">{t("time.week")}</MenuItem>
                <MenuItem value="month">{t("time.month")}</MenuItem>
                <MenuItem value="quarter">{t("time.quarter")}</MenuItem>
                <MenuItem value="year">{t("time.year")}</MenuItem>
              </Select>
            )}
          />
        </FormControl>
        {(filterType === 'year' || filterType === 'week') && (
          <HdsFormInputField
            field={{
              label: filterType === 'year' ? t("time.year") : t("time.week"),
              type: 'text',
              value: "2025",
              placeholder: filterType === 'year' ? 'VD: 2025' : 'VD: 2',
              width: '200px',
              property: 'value',
              required: filterType === 'week'
            }}
            form={form}
          />

        )}

        {(filterType === 'week' || filterType === 'month' || filterType === 'quarter') && (
          <HdsFormInputField
            field={{
              label: t("time.year"),
              type: 'text',
              value: "2025",
              placeholder: 'VD: 2025',
              width: '200px',
              property: 'year',
            }}
            form={form}
          />
        )}
        <Button type="submit" startIcon={<FilterListIcon />} variant="contained" color="primary">
          {t('dashBoard.filter_data')}
        </Button>
      </Box>

    </form>
  );
};

export default FilterComponent;
