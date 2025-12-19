import React, { forwardRef, useEffect, useState } from 'react'
import TextField, {
  TextFieldProps,
  TextFieldVariants,
} from '@mui/material/TextField'
import { cleanFinalFormat, formatNumber } from '@/shared/utils/formatData'

interface HdsInputFieldProps<Variant extends TextFieldVariants>
  extends Omit<TextFieldProps, 'variant'> {
  variant?: Variant
  readOnly?: boolean
}

const HdsInputField = function HdsInputField<Variant extends TextFieldVariants>(
  {
    size = 'small',
    required,
    label,
    variant = 'outlined' as Variant,
    type = 'text',
    value,
    onChange,
    readOnly,
    inputRef,
    ...props
  }: HdsInputFieldProps<Variant>,
  ref: React.Ref<HTMLInputElement>
): React.JSX.Element {
  const [displayValue, setDisplayValue] = useState<string>(
    (value as string) ?? ''
  )

  const isNumberType = type === 'number'

  const rawValue = value as string | number

  // Đồng bộ khi value thay đổi từ bên ngoài
  useEffect(() => {
    if (
      isNumberType &&
      rawValue !== undefined &&
      rawValue !== null &&
      rawValue !== ''
    ) {

      setDisplayValue(formatNumber(rawValue.toString()))
    } else {
      setDisplayValue(rawValue?.toString() ?? '')
    }
  }, [rawValue, isNumberType])

  // Xử lý khi người dùng nhập
  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (readOnly) return
    const val = e.target.value

    if (isNumberType) {
      // Format realtime và loại bỏ ký tự không hợp lệ
      const formatted = formatNumber(val)
      setDisplayValue(formatted)

      // Giá trị raw (không có dấu ",")
      const raw = formatted.replace(/,/g, '')
      const parsedValue = raw === '' || raw === '-' ? null : raw

      onChange?.({
        ...e,
        target: {
          ...e.target,
          value: parsedValue,
        },
      } as React.ChangeEvent<HTMLInputElement>)
    } else {
      setDisplayValue(val)
      onChange?.(e)
    }
  }

  // Khi blur: clean dữ liệu
  const handleBlur = () => {
    if (!isNumberType) return
    setDisplayValue(cleanFinalFormat(displayValue))
  }

  // Render dấu * khi required
  const labelContent = label ? (
    <>
      {label}
      {required && (
        <span style={{ color: 'red', fontSize: '14px', fontWeight: 600 }}>
          *
        </span>
      )}
    </>
  ) : undefined

  return (
    <TextField
      {...props}
      ref={ref}
      autoComplete='off'
      size={size}
      inputRef={inputRef}
      fullWidth
      type={isNumberType ? 'text' : type}
      variant={variant}
      value={displayValue}
      onChange={handleChange}
      onBlur={handleBlur}
      sx={{ my: 0, ...props.sx }}
      label={labelContent}
      error={props.error}
      inputProps={{
        ...props.inputProps,
        readOnly: readOnly,
      }}
      slotProps={{
        inputLabel: type === 'date' || value ? { shrink: true } : undefined,
      }}
    // {...props}
    />
  )
}

export default forwardRef(HdsInputField)
