import React from 'react'
import { Autocomplete, SxProps, Theme } from '@mui/material'
import { Controller, FieldValues, UseFormReturn } from 'react-hook-form'
import { HdsField } from '../Modal/HdsManualDialog'
import HdsInputField from './HdsInputField'

/**
 * Props for the `HdsFormAutocompleteField` component.
 */
export interface HdsFormAutocompleteFieldProps {
  /** Field config */
  field: HdsField

  /** Form controller từ react-hook-form */
  form: UseFormReturn<FieldValues, unknown, undefined>

  /** Callback khi bắt đầu thay đổi */
  onChangeStart?: (value: string) => void

  /** Callback khi kết thúc thay đổi */
  onChangeEnd?: (value: string) => void

  /** Custom style cho Autocomplete */
  sxAutocomplete?: SxProps<Theme>

  /** Cho phép chọn nhiều giá trị */
  multiple?: boolean
}

const HdsFormAutocompleteField: React.FC<HdsFormAutocompleteFieldProps> = ({
  field,
  form: {
    control,
    formState: { errors },
  },
  sxAutocomplete,
  onChangeStart,
  onChangeEnd,
  multiple = false,
}) => {
  const combinedStyles = { ...sxAutocomplete, width: field.width }
  const autocompleteOptions =
    (multiple
      ? field.options?.filter(opt => opt.value && opt.value.trim() !== '')
      : field.options) || []

  return (
    <Controller
      name={field.property}
      control={control}
      defaultValue={
        multiple
          ? field.value || '' // Nếu multiple thì mặc định là mảng rỗng
          : field.value || null
      }
      rules={field.required ? { required: 'Giá trị là bắt buộc' } : {}}
      render={({ field: controllerField }) => (
        <Autocomplete
          {...controllerField}
          multiple={multiple}
          size='small'
          fullWidth
          sx={combinedStyles}
          readOnly={field.readOnly}
          disabled={field.disabled}
          getOptionDisabled={option => option.value === ''}
          getOptionLabel={option => option.label || ''}
          onChange={(_, selectedOptions) => {
            // Nếu multiple thì selectedOptions là array, ngược lại là 1 object
            const selectedValue = multiple
              ? (selectedOptions as { value: string }[])
                  .map(opt => opt.value)
                  .join(';') // Ghép các giá trị bằng dấu ";"
              : (selectedOptions as { value: string } | null)?.value || ''
            onChangeStart?.(selectedValue)
            controllerField.onChange(selectedValue)
            onChangeEnd?.(selectedValue)
          }}
          options={autocompleteOptions}
          value={
            multiple
              ? autocompleteOptions.filter(option =>
                  (controllerField.value || []).includes(option.value)
                )
              : autocompleteOptions.find(
                  option => option.value === controllerField.value
                ) || null
          }
          renderInput={params => (
            <HdsInputField
              {...params}
              required={field.required || false}
              label={field.label}
              readOnly={field.readOnly}
              placeholder={field.placeholder}
              error={!!errors[field.property]}
              helperText={errors[field.property]?.message?.toString() || ''}
            />
          )}
        />
      )}
    />
  )
}

export default HdsFormAutocompleteField
