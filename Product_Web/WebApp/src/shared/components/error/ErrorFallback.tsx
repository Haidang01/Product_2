import { Box, Button, Typography, Paper } from '@mui/material';
import { ErrorOutline, Refresh } from '@mui/icons-material';
import { FallbackProps } from 'react-error-boundary';

export function ErrorFallback({ error, resetErrorBoundary }: FallbackProps) {
  return (
    <Box
      display="flex"
      flexDirection="column"
      alignItems="center"
      justifyContent="center"
      minHeight="400px"
      p={3}
    >
      <Paper
        elevation={3}
        sx={{
          p: 4,
          textAlign: 'center',
          maxWidth: 500,
        }}
      >
        <ErrorOutline
          color="error"
          sx={{ fontSize: 64, mb: 2 }}
        />
        
        <Typography variant="h5" gutterBottom>
          Đã xảy ra lỗi
        </Typography>
        
        <Typography variant="body1" color="text.secondary" paragraph>
          Ứng dụng đã gặp lỗi không mong muốn. Vui lòng thử lại hoặc liên hệ với quản trị viên.
        </Typography>
        
        {import.meta.env.DEV && (
          <Typography
            variant="body2"
            color="error"
            sx={{
              mt: 2,
              p: 2,
              bgcolor: 'error.light',
              borderRadius: 1,
              fontFamily: 'monospace',
              textAlign: 'left',
              whiteSpace: 'pre-wrap',
            }}
          >
            {error.message}
          </Typography>
        )}
        
        <Button
          variant="contained"
          startIcon={<Refresh />}
          onClick={resetErrorBoundary}
          sx={{ mt: 3 }}
        >
          Thử lại
        </Button>
      </Paper>
    </Box>
  );
}
