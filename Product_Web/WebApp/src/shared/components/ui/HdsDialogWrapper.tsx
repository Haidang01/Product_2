import React from 'react'
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  DialogProps,
  DialogTitleProps,
  DialogContentProps,
  DialogActionsProps,
  ButtonProps,
} from '@mui/material'
import { useTranslation } from 'react-i18next'

interface HdsDialogWrapperProps {
  open?: boolean
  title?: string
  titleChildren?: React.ReactNode
  onClose: () => void
  onOk?: () => void
  cancelVisible?: boolean
  okVisible?: boolean
  okText?: string
  cancelText?: string
  fullScreen?: boolean
  maxWidth?: DialogProps['maxWidth']
  dialogProps?: DialogProps
  dialogTitleProps?: DialogTitleProps
  dialogContentProps?: DialogContentProps
  dialogActionsProps?: DialogActionsProps
  okButtonProps?: ButtonProps
  cancelButtonProps?: ButtonProps
  children?: React.ReactNode
}

const HdsDialogWrapper: React.FC<HdsDialogWrapperProps> = ({
  open = false,
  title,
  titleChildren,
  onClose,
  onOk,
  cancelVisible = true,
  okVisible = true,
  okText,
  fullScreen = false,
  cancelText,
  maxWidth = 'sm',
  dialogProps,
  dialogTitleProps,
  dialogContentProps,
  dialogActionsProps,
  okButtonProps,
  cancelButtonProps,
  children,
}) => {
  const { t } = useTranslation()

  return (
    <Dialog
      open={open}
      fullWidth
      maxWidth={maxWidth}
      fullScreen={fullScreen}
      onClose={onClose}
      {...dialogProps}
    >
      {(titleChildren || title) && (
        <DialogTitle
          sx={{
            fontSize: '1.3rem',
            padding: '1rem',
            fontWeight: 'bold',
            color: 'primary.main',
          }}
          {...dialogTitleProps}
        >
          {titleChildren || title}
        </DialogTitle>
      )}
      <DialogContent dividers {...dialogContentProps}>
        {children}
      </DialogContent>
      <DialogActions {...dialogActionsProps}>
        {cancelVisible && (
          <Button onClick={onClose} variant='outlined' {...cancelButtonProps}>
            {cancelText || t('button.close')}
          </Button>
        )}
        {okVisible && onOk && (
          <Button
            onClick={onOk}
            variant='contained'
            color='primary'
            {...okButtonProps}
          >
            {okText || t('button.save')}
          </Button>
        )}
      </DialogActions>
    </Dialog>
  )
}

export default React.memo(HdsDialogWrapper)
