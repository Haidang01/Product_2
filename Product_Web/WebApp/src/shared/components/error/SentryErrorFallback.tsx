import { useCallback, useEffect } from 'react';
import { Box, Button, Typography, Paper } from '@mui/material';
import { ErrorOutline, Refresh, BugReport } from '@mui/icons-material';
import { FallbackProps } from 'react-error-boundary';

/**
 * Enhanced Error Fallback component that integrates with Sentry for error reporting.
 * Provides a user-friendly error message and options to recover from the error.
 */
export function ErrorFallback({ error, resetErrorBoundary }: FallbackProps) {
  useEffect(() => {
    // Attempt to load Sentry for additional error reporting
    // This is non-blocking and won't prevent the fallback from rendering
    if (import.meta.env.VITE_ENABLE_SENTRY === 'true') {
      import('@sentry/react').then(({ captureException, showReportDialog }) => {
        // Capture the error in Sentry
        const eventId = captureException(error);

        // Optionally show the Sentry feedback dialog after a short delay
        if (import.meta.env.PROD) {
          setTimeout(() => {
            showReportDialog({ eventId });
          }, 2000);
        }
      }).catch(err => {
        // Silent fail if Sentry can't be loaded
        console.error('Failed to load Sentry for error reporting:', err);
      });
    }
  }, [error]);

  const handleReportIssue = useCallback(() => {
    // Open the Sentry report dialog when the user clicks "Report Issue"
    if (import.meta.env.VITE_ENABLE_SENTRY === 'true') {
      import('@sentry/react').then(({ showReportDialog }) => {
        showReportDialog();
      }).catch(err => {
        console.error('Failed to show report dialog:', err);
        // Fallback for when Sentry fails - could redirect to a custom error reporting page
        window.open('mailto:support@example.com?subject=Error Report&body=' +
          encodeURIComponent(`Error: ${error.message}\n\nStack: ${error.stack || 'No stack trace available'}`));
      });
    } else {
      // Fallback when Sentry is not enabled
      window.open('mailto:support@example.com?subject=Error Report&body=' +
        encodeURIComponent(`Error: ${error.message}\n\nStack: ${error.stack || 'No stack trace available'}`));
    }
  }, [error]);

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

        {import.meta.env.MODE === 'development' && (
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
            {error.stack && (
              <>
                <br />
                <br />
                {error.stack.split('\n').slice(0, 3).join('\n')}
              </>
            )}
          </Typography>
        )}

        <Box sx={{ mt: 3, display: 'flex', gap: 2, justifyContent: 'center' }}>
          <Button
            variant="contained"
            startIcon={<Refresh />}
            onClick={resetErrorBoundary}
          >
            Thử lại
          </Button>

          <Button
            variant="outlined"
            color="secondary"
            startIcon={<BugReport />}
            onClick={handleReportIssue}
          >
            Báo cáo lỗi
          </Button>
        </Box>
      </Paper>
    </Box>
  );
}
