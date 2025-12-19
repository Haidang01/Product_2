import {
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Button,
  styled,
  Slide,
  Box,
  CircularProgress,
} from '@mui/material'
import CloudUploadIcon from '@mui/icons-material/CloudUpload'
import UploadOutlinedIcon from '@mui/icons-material/UploadOutlined'
import { TransitionProps } from '@mui/material/transitions'
import React from 'react'
import { useTranslation } from 'react-i18next'

const HiddenInput = styled('input')({
  display: 'none', // Ẩn input
})

const StyledDialog = styled(Dialog)(({ theme }) => ({
  '& .MuiDialog-container': {
    alignItems: 'start',
    paddingTop: theme.spacing(10),
  },
  '& .MuiDialogActions-root': {
    padding: theme.spacing(1),
  },
}))

const Transition = React.forwardRef(function Transition(
  props: TransitionProps & { children: React.ReactElement },
  ref: React.Ref<unknown>
) {
  return <Slide direction='down' ref={ref} {...props} />
})

interface FileUploadModalProps {
  title?: string
  okText?: string
  cancelText?: string
  open?: boolean
  onOk: (file: File | null) => void
  onCancel: () => void
  okLoading?: boolean
}

const FileUploadModal: React.FC<FileUploadModalProps> = ({
  open = false,
  title,
  okText,
  cancelText,
  onOk,
  onCancel,
  okLoading = false,
}) => {
  const { t } = useTranslation()
  const [file, setFile] = React.useState<File | null>(null)

  React.useEffect(() => {
    if (!open) setFile(null)
  }, [open])

  return (
    <StyledDialog
      open={open}
      onClose={onCancel}
      TransitionComponent={Transition}
      keepMounted
      fullWidth
      maxWidth='xs'
    >
      <DialogTitle fontSize='20px' fontWeight={500}>
        {title || t('dialog.title.upload_file')}
      </DialogTitle>
      <DialogContent dividers>
        <Box
          sx={{
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            justifyContent: 'center',
          }}
        >
          <Button
            component='label'
            variant='outlined'
            startIcon={<CloudUploadIcon />}
          >
            {t('button.select_file')}
            <HiddenInput
              type='file'
              accept='.xlsx'
              onChange={e => {
                const target = e.target as HTMLInputElement
                const selectedFile =
                  target.files && target.files[0] ? target.files[0] : null
                setFile(selectedFile)
                target.value = ''
              }}
            />
          </Button>
          {file && (
            <div style={{ marginTop: '10px', fontSize: '14px' }}>
              {file.name}
            </div>
          )}
        </Box>
      </DialogContent>
      <DialogActions
        sx={{
          px: 10,
        }}
      >
        <Button onClick={onCancel}>{cancelText || t('button.close')}</Button>
        <Button
          onClick={() => onOk(file)}
          startIcon={okLoading ? <CircularProgress size={16} color="inherit" /> : <UploadOutlinedIcon />}
          size='small'
          variant='contained'
          color='primary'
          disabled={!file || okLoading}
        >
          {(okText || t('button.save'))}
        </Button>
      </DialogActions>
    </StyledDialog>
  )
}

export default FileUploadModal
