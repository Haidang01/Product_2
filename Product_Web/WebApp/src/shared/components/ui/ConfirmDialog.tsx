import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  DialogContentText,
  Button,
  Box,
  Typography,
  Alert,
} from '@mui/material';
import { ReactNode } from 'react';
import WarningIcon from '@mui/icons-material/Warning';
import ErrorIcon from '@mui/icons-material/Error';
import InfoIcon from '@mui/icons-material/Info';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';

export type ConfirmDialogType = 'warning' | 'error' | 'info' | 'success';

interface ConfirmDialogProps {
  open: boolean;
  onClose: () => void;
  onConfirm: () => void;
  title?: string;
  message?: string | ReactNode;
  type?: ConfirmDialogType;
  confirmText?: string;
  cancelText?: string;
  loading?: boolean;
  maxWidth?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  showIcon?: boolean;
  severity?: 'warning' | 'error' | 'info' | 'success';
}

const typeIcons = {
  warning: <WarningIcon color="warning" sx={{ fontSize: 48 }} />,
  error: <ErrorIcon color="error" sx={{ fontSize: 48 }} />,
  info: <InfoIcon color="info" sx={{ fontSize: 48 }} />,
  success: <CheckCircleIcon color="success" sx={{ fontSize: 48 }} />,
};

const typeColors = {
  warning: 'warning',
  error: 'error', 
  info: 'info',
  success: 'success',
} as const;

export const ConfirmDialog = ({
  open,
  onClose,
  onConfirm,
  title = 'Xác nhận',
  message = 'Bạn có chắc chắn muốn thực hiện hành động này?',
  type = 'warning',
  confirmText = 'Xác nhận',
  cancelText = 'Hủy',
  loading = false,
  maxWidth = 'sm',
  showIcon = true,
  severity,
}: ConfirmDialogProps) => {
  const handleConfirm = () => {
    onConfirm();
  };

  const icon = typeIcons[type];
  const color = typeColors[type];

  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth={maxWidth}
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: 2,
        },
      }}
    >
      <DialogTitle sx={{ pb: 1 }}>
        {showIcon && (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 1 }}>
            {icon}
            <Typography variant="h6" component="div">
              {title}
            </Typography>
          </Box>
        )}
        {!showIcon && title}
      </DialogTitle>
      
      <DialogContent>
        {severity ? (
          <Alert severity={severity} sx={{ mb: 2 }}>
            {typeof message === 'string' ? (
              <DialogContentText component="div">
                {message}
              </DialogContentText>
            ) : (
              message
            )}
          </Alert>
        ) : (
          typeof message === 'string' ? (
            <DialogContentText>
              {message}
            </DialogContentText>
          ) : (
            message
          )
        )}
      </DialogContent>
      
      <DialogActions sx={{ px: 3, pb: 3 }}>
        <Button
          onClick={onClose}
          disabled={loading}
          variant="outlined"
          color="inherit"
        >
          {cancelText}
        </Button>
        <Button
          onClick={handleConfirm}
          disabled={loading}
          variant="contained"
          color={color}
          autoFocus
        >
          {loading ? 'Đang xử lý...' : confirmText}
        </Button>
      </DialogActions>
    </Dialog>
  );
};
