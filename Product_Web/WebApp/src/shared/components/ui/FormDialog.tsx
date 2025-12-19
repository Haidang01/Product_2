import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  IconButton,
  Box,
  Typography,
  Divider,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import { ReactNode, FormEvent } from 'react';

interface FormDialogProps {
  open: boolean;
  onClose: () => void;
  onSubmit?: (event: FormEvent<HTMLFormElement>) => void;
  title?: string;
  children: ReactNode;
  submitText?: string;
  cancelText?: string;
  loading?: boolean;
  maxWidth?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  fullWidth?: boolean;
  fullScreen?: boolean;
  showCloseButton?: boolean;
  disableSubmit?: boolean;
  submitColor?: 'primary' | 'secondary' | 'error' | 'warning' | 'info' | 'success';
  actions?: ReactNode;
  hideActions?: boolean;
}

export const FormDialog = ({
  open,
  onClose,
  onSubmit,
  title,
  children,
  submitText = 'Lưu',
  cancelText = 'Hủy',
  loading = false,
  maxWidth = 'md',
  fullWidth = true,
  fullScreen = false,
  showCloseButton = true,
  disableSubmit = false,
  submitColor = 'primary',
  actions,
  hideActions = false,
}: FormDialogProps) => {
  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (onSubmit) {
      onSubmit(event);
    }
  };

  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth={maxWidth}
      fullWidth={fullWidth}
      fullScreen={fullScreen}
      PaperProps={{
        sx: {
          borderRadius: fullScreen ? 0 : 2,
        },
      }}
    >
      {title && (
        <>
          <DialogTitle sx={{ m: 0, p: 2, pr: showCloseButton ? 6 : 2 }}>
            <Typography variant="h6" component="div">
              {title}
            </Typography>
            {showCloseButton && (
              <IconButton
                aria-label="close"
                onClick={onClose}
                sx={{
                  position: 'absolute',
                  right: 8,
                  top: 8,
                  color: (theme) => theme.palette.grey[500],
                }}
              >
                <CloseIcon />
              </IconButton>
            )}
          </DialogTitle>
          <Divider />
        </>
      )}
      
      <Box
        component="form"
        onSubmit={handleSubmit}
        sx={{ display: 'flex', flexDirection: 'column', height: '100%' }}
      >
        <DialogContent sx={{ flex: 1, p: 3 }}>
          {children}
        </DialogContent>
        
        {!hideActions && (
          <>
            <Divider />
            <DialogActions sx={{ p: 3, gap: 1 }}>
              {actions || (
                <>
                  <Button
                    onClick={onClose}
                    disabled={loading}
                    variant="outlined"
                    color="inherit"
                  >
                    {cancelText}
                  </Button>
                  <Button
                    type="submit"
                    disabled={loading || disableSubmit}
                    variant="contained"
                    color={submitColor}
                  >
                    {loading ? 'Đang xử lý...' : submitText}
                  </Button>
                </>
              )}
            </DialogActions>
          </>
        )}
      </Box>
    </Dialog>
  );
};
