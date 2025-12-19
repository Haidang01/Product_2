import React, { CSSProperties } from 'react';
import { FieldValues, UseFormReturn, Controller } from 'react-hook-form';
import { FormHelperText, Stack, TextareaAutosize, useTheme } from '@mui/material';
import { HdsField } from '../Modal/HdsManualDialog';
import { useTranslation } from 'react-i18next';

export interface HdsFormInputFieldProps {
  /**
   * The field data used to define the properties of the form input.
   * This is an object of type `HdsField` containing information such as field name, value, validation rules, and more.
   */
  field: HdsField;

  /**
   * The form control object from `react-hook-form`.
   * This object manages the form state, validation, error handling, and provides methods like `control`, `watch`, and `setValue`.
   */
  form: UseFormReturn<FieldValues, unknown, undefined>;

  /**
   * Optional inline styles for customizing the appearance of the form input element.
   * This can include properties like `width`, `padding`, `border`, etc., to modify the input's visual style.
   */
  style?: CSSProperties;
}

// eslint-disable-next-line react/display-name
const HdsFormTextareaField = React.forwardRef<HTMLTextAreaElement, HdsFormInputFieldProps>(
  (
    {
      field,
      form: {
        control,
        formState: { errors },
      },
      style,
    },
    ref,
  ) => {
    // Get the translation function from i18n
    const { t } = useTranslation();
    // Get the current theme
    const theme = useTheme();
    // Get the field name and error message from the form state
    const error = errors[field.property];

    // Focus event handler to set the outline color based on error or active state
    const handleFocus = (e: React.FocusEvent<HTMLTextAreaElement>) => {
      e.target.style.outline = `1px solid ${error ? theme.palette.error.main : theme.palette?.primary.main}`;
    };

    // Blur event handler to remove outline after focus loss
    const handleBlur = (e: React.FocusEvent<HTMLTextAreaElement>) => {
      e.target.style.outline = '1px solid transparent';
    };

    return (
      <Controller
        name={field.property}
        control={control}
        defaultValue={field.value || ''}
        rules={{ required: field.required ? t('validation.required') : false }}
        render={({ field: controllerField }) => (
          <Stack spacing={1} direction={'column'} sx={{ width: '100%' }}>
            <TextareaAutosize
              {...controllerField}
              ref={ref}
              minRows={field.minRows || 3}
              maxRows={field.maxRows || 6}
              disabled={field.disabled}
              readOnly={field.readOnly}
              placeholder={field.placeholder || ''}
              onFocus={handleFocus}
              onBlur={handleBlur}
              onChange={(e) => controllerField.onChange(e.target.value)}
              style={{
                ...style,
                width: '100%',
                outline: '1px solid transparent',
                boxSizing: 'border-box',
                fontSize: '0.875rem',
                fontWeight: 400,
                lineHeight: 1.5,
                padding: '8px 12px',
                border: `1px solid ${error ? theme.palette.error.main : theme.palette.divider}`,
                borderRadius: '4px',
              }}
            />
            {error && <FormHelperText error>{error.message?.toString()}</FormHelperText>}
          </Stack>
        )}
      />
    );
  },
);

export default HdsFormTextareaField;
