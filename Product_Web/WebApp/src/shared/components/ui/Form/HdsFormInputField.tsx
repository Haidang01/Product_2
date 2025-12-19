import React, { CSSProperties } from 'react'
import { FieldValues, UseFormReturn, Controller } from 'react-hook-form'
import HdsInputField from './HdsInputField'
import { HdsField } from '../Modal/HdsManualDialog'
import { SxProps, Theme } from '@mui/material'
import { useTranslation } from 'react-i18next'
/**
 * Props for the `HdsFormInputField` component.
 */
export interface HdsFormInputFieldProps {
  field: HdsField
  form: UseFormReturn<FieldValues, unknown, undefined>
  format?: string
  sx?: SxProps<Theme>
  onChangeStart?: (value: string) => void
  onChangeEnd?: (value: string) => void
  containerStyle?: CSSProperties
}

// const DEFAULT_FORMAT = '#,##0';

// eslint-disable-next-line react/display-name
const HdsFormInputField = React.forwardRef<
  HTMLInputElement,
  HdsFormInputFieldProps
>(
  (
    {
      sx,
      field,
      // format = DEFAULT_FORMAT,
      form: {
        control,
        formState: { errors },
      },
      onChangeStart,
      onChangeEnd,
      containerStyle,
    },
    ref
  ) => {
    const { t } = useTranslation()
    const combinedSx: SxProps<Theme> = { ...sx, width: field.width }

    return (
      <Controller
        name={field.property}
        control={control}
        defaultValue={field.value ?? ''}
        rules={
          field.required
            ? { required: t('validation.required') || 'Giá trị là bắt buộc' }
            : undefined
        }
        render={({ field: { ref: innerRef, ...controllerField } }) => {
          const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
            if (field.readOnly) return
            const val = e.target.value
            onChangeStart?.(val)
            controllerField.onChange(val)
            onChangeEnd?.(val)
          }

          const handleInput = (e: React.FormEvent<HTMLInputElement>) => {
            const val = (e.target as HTMLInputElement).value
            controllerField.onChange(val)
            field.onInput?.(val)
          }

          return (
            <HdsInputField
              {...controllerField}
              inputRef={ref || innerRef}
              label={field.label}
              margin='normal'
              size='small'
              fullWidth
              style={containerStyle}
              sx={combinedSx}
              required={field.required || false}
              readOnly={field.readOnly}
              type={field.type}
              placeholder={field.placeholder}
              error={!!errors[field.property]}
              helperText={errors[field.property]?.message?.toString() || ''}
              disabled={field.disabled}
              onChange={handleChange}
              onInput={handleInput}
              onBlur={controllerField.onBlur}
              // format={format}
            />
          )
        }}
      />
    )
  }
)

export default HdsFormInputField
