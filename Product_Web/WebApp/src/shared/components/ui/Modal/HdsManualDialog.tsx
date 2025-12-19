import React from 'react'
import { AutocompleteOption } from '@/shared/types'
import {
  Breakpoint,
  DialogProps,
  DialogTitleOwnProps,
  DialogContentProps,
  DialogActionsProps,
  ButtonProps,
  Dialog,
  DialogTitle,
  DialogContent,
  Grid2 as Grid,
  Box,
  DialogActions,
  Button,
  CircularProgress,
} from '@mui/material'
import { FieldValues, useForm, UseFormReturn } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import {
  HdsFormAutocompleteField,
  HdsFormTextareaField,
  HdsFormInputField,
} from '@/shared/components/ui/Form'

/**
 * Represents the number of columns in a form layout.
 */
type GridSize = 1 | 2 | 3 | 4
export const generateFormFields = (
  columns: Record<string, unknown>[],
  detail: Record<string, unknown> = {}
  // actions?: Record<string, (value: string) => void>
): HdsField[] => {
  if (!columns) return []

  return columns.map(column => {
    const field: HdsField = {
      label: column.columnName as string,
      property: column.columnCode as string,
      value: String(detail[column.columnCode as string] || ''),
      type: column.inputType as string,
      placeholder: column.columnName as string,
      required: !(column.allowNull as boolean),
      hidden: column.hidden as boolean,
      readOnly: column.readOnly as boolean,
      disabled: column.readOnly as boolean,
      // onChange:
      //   typeof column.columnOnChange === 'string' && actions && actions[column.columnOnChange]
      //     ? (value: string) => actions[column.columnOnChange as string](value)
      //     : undefined,
      // onInput:
      //   typeof column.columnOnInput === 'string' && actions && actions[column.columnOnInput]
      //     ? (value: string) => actions[column.columnOnInput as string](value)
      //     : undefined,
    }

    // Lấy thông tin options cho các trường autocomplete
    const optionsKey = `${field.property}Ls`
    const options = detail[optionsKey]

    return options && field.type === 'autocomplete'
      ? { ...field, options, value: detail[field.property] }
      : { ...field, value: detail[field.property] }
  }) as HdsField[]
}

interface HdsManualDialogProps {
  /**
   * Determines whether the dialog is open or closed.
   * It is a boolean value: `true` for open, `false` for closed.
   */
  open?: boolean

  /**
   * The title displayed in the dialog.
   * This is a string representing the dialog's heading.
   */
  title: string

  /**
   * A list of fields to be displayed in the dialog.
   * Each field will contain a label, value, and other properties related to input.
   */
  fields: HdsField[]

  /**
   * Function to be called when the cancel action is triggered.
   * This is used to close the dialog or perform any cancellation logic.
   */
  onCancel: () => void

  /**
   * Optional property to specify the size of the dialog.
   * It can be one of the values: 1, 2, 3, or 4.
   */
  size?: GridSize

  /**
   * Optional property to specify the maximum width of the dialog.
   * This defines how wide the dialog can be based on the screen size.
   */
  maxWidth?: Breakpoint

  /**
   * Boolean value that determines whether the OK button is visible.
   * Default value is `true`.
   */
  okVisible?: boolean

  /**
   * Boolean value that determines whether the Cancel button is visible.
   * Default value is `true`.
   */
  cancelVisible?: boolean

  /**
   * Text to be displayed on the OK button.
   * This can be a string or a boolean value.
   */
  okText?: string | boolean

  /**
   * Function to be called when the OK button is clicked.
   * This is used to submit the form data or perform any other action.
   */
  onOk: (formData: FieldValues) => Promise<void>

  /**
   * Text to be displayed on the Cancel button.
   * This can be a string or a boolean value.
   */
  cancelText?: string | boolean

  /**
   * Additional props to customize the dialog component.
   * It can include any other props supported by the Dialog component.
   */
  dialogProps?: DialogProps

  /**
   * Props to customize the dialog title component.
   * This allows overriding the default properties of the dialog's title.
   */
  dialogTitleProps?: DialogTitleOwnProps

  /**
   * Props to customize the dialog content component.
   * It allows overriding the default properties for the dialog's content.
   */
  dialogContentProps?: DialogContentProps

  /**
   * Props to customize the dialog actions component.
   * This allows modifying the action buttons or other related elements.
   */
  dialogActionsProps?: DialogActionsProps

  /**
   * Props to customize the OK button.
   * These props will be applied directly to the OK button in the dialog.
   */
  okButtonProps?: ButtonProps

  /**
   * Props to customize the Cancel button.
   * These props will be applied directly to the Cancel button in the dialog.
   */
  cancelButtonProps?: ButtonProps

  /**
   * Boolean value that determines whether the OK button shows loading state.
   * When true, the button will show a loading spinner and be disabled.
   */
  okLoading?: boolean

  externalForm?: UseFormReturn<FieldValues, unknown, FieldValues>
}

export type HdsFormFieldType =
  | React.InputHTMLAttributes<unknown>['type']
  | 'autocomplete'
  | 'textarea'

export interface HdsField {
  /**
   * The label text displayed next to the input field.
   * This is a string that describes what the field is for.
   */
  label?: string

  /**
   * The property name associated with the field's value.
   * This is used to identify the field in the form data.
   */
  property: string

  /**
   * The current value of the field.
   * This can be a string or a number, depending on the type of field.
   */
  value: string | number

  /**
   * The type of the input field.
   * This can be a standard HTML input type or 'autocomplete' for an autocomplete field.
   */
  type: HdsFormFieldType

  /**
   * Placeholder text that appears in the input field when it is empty.
   * This provides a hint to the user about what should be entered.
   */
  placeholder?: string

  /**
   * Determines whether the field is required.
   * If `true`, the field must be filled out before submission.
   */
  required?: boolean

  /**
   * Optional property that provides a list of options for autocomplete fields.
   * This is used when the type is 'autocomplete' and allows the user to choose from a list.
   */
  options?: AutocompleteOption[]

  /**
   * Determines whether the field is read-only.
   * If `true`, the field cannot be edited by the user.
   * Default value is `false`.
   */
  readOnly?: boolean

  /**
   * Determines whether the field is disabled.
   * If `true`, the field cannot be interacted with by the user.
   * Default value is `false`.
   */
  disabled?: boolean

  /**
   * The width of the field in the form layout.
   * This can be a string representing the width in pixels or a percentage.
   */
  width?: string

  /**
   *
   * Function to be called when the value of the field changes.
   * This is used to update the state or perform any other action based on the new value.
   */
  onChange?: (value: string) => void

  /**
   * The minimum number of rows for a textarea field.
   * This is used to set the initial height of the textarea.
   * Default value is `3`.
   */
  minRows?: number

  /**
   * The maximum number of rows for a textarea field.
   * This is used to limit the height of the textarea.
   * Default value is `6`.
   */
  maxRows?: number

  /**
   * Function to be called when the user finishes typing in the field.
   * This is used to trigger an action after the user has entered text.
   */
  onInput?: (value: string) => void

  hidden?: boolean
}

/**
 * Get the number of columns based on the breakpoint.
 * This function is used to adapt the layout for different screen sizes.
 */
const getSize = (maxWidth: Breakpoint): number =>
  ({
    xs: 1,
    sm: 1,
    md: 2,
    lg: 3,
    xl: 4,
  })[maxWidth] || 1

/**
 * Props for the HdsManualDialog component.
 */
const HdsManualDialog: React.FC<HdsManualDialogProps> = ({
  open,
  title,
  fields,
  size,
  externalForm,
  maxWidth,
  okVisible = true,
  cancelVisible = true,
  okText,
  cancelText,
  onOk,
  onCancel,
  dialogProps,
  dialogTitleProps,
  dialogContentProps,
  dialogActionsProps,
  okButtonProps,
  cancelButtonProps,
  okLoading = false,
}) => {
  const { t } = useTranslation()
  const internalForm = useForm<FieldValues, unknown, undefined>()
  const form = externalForm || internalForm
  //Reset the form when the dialog is opened
  useEffect(() => {
    form.reset()
  }, [open])

  // Submit form data when the Ok button is clicked
  const onSubmit = async () => {
    const formData = form.getValues()
    await onOk(formData)
  }

  const renderField = (field: HdsField) => {
    switch (field.type) {
      case 'autocomplete':
        return (
          <HdsFormAutocompleteField
            form={form as UseFormReturn<FieldValues, unknown, undefined>}
            field={field}
            onChangeEnd={field.onChange}
          />
        )

      case 'textarea':
        return (
          <HdsFormTextareaField
            form={form as UseFormReturn<FieldValues, unknown, undefined>}
            field={field}
          />
        )

      default:
        return (
          <HdsFormInputField
            form={form as UseFormReturn<FieldValues, unknown, undefined>}
            field={field}
          />
        )
    }
  }
  return (
    <Dialog
      open={open || false}
      scroll={'paper'}
      transitionDuration={300}
      TransitionProps={{
        easing: 'ease-in-out',
      }}
      fullWidth
      onClose={onCancel}
      maxWidth={maxWidth}
      {...dialogProps}
    >
      <form
        id={`hds-manual-dialog-${title}`}
        onSubmit={form.handleSubmit(onSubmit)}
      >
        <DialogTitle
          sx={{
            fontSize: '1.3rem',
            padding: '1rem',
            fontWeight: 'bold',
            color: 'primary.main',
          }}
          {...dialogTitleProps}
        >
          {title}
        </DialogTitle>
        <DialogContent dividers {...dialogContentProps} sx={{ padding: 3 }}>
          <Grid container spacing={3}>
            {fields.map(field => {
              if (field.hidden) return

              return (
                <Grid
                  key={field.property}
                  size={12 / (size || getSize(maxWidth || 'xs'))}
                  sx={{
                    display: 'flex',
                    justifyContent: 'center',
                    alignItems: 'center',
                  }}
                >
                  <Box
                    sx={{
                      display: 'flex',
                      justifyContent: 'center',
                      alignItems: 'center',
                      width: '100%',
                    }}
                  >
                    {renderField(field)}
                  </Box>
                </Grid>
              )
            })}
          </Grid>
        </DialogContent>
        <DialogActions sx={{ padding: '1rem' }} {...dialogActionsProps}>
          {cancelVisible && (
            <Button
              onClick={onCancel}
              variant='outlined'
              size='medium'
              {...cancelButtonProps}
            >
              {cancelText || t('button.close')}
            </Button>
          )}
          {okVisible && (
            <Button
              type='submit'
              size='medium'
              color='primary'
              variant='contained'
              disabled={okLoading}
              startIcon={
                okLoading ? (
                  <CircularProgress size={16} color='inherit' />
                ) : undefined
              }
              {...okButtonProps}
            >
              {okText || t('button.save')}
            </Button>
          )}
        </DialogActions>
      </form>
    </Dialog>
  )
}

export default HdsManualDialog
