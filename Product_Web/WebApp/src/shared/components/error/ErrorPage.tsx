import {
  Box,
  Typography,
  Button,
  Container,
  Paper,
  Stack,
  Alert,
  Accordion,
  AccordionSummary,
  AccordionDetails,
} from '@mui/material';
import {
  Error as ErrorIcon,
  Refresh as RefreshIcon,
  Home as HomeIcon,
  ExpandMore as ExpandMoreIcon,
  BugReport as BugReportIcon,
} from '@mui/icons-material';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

interface ErrorPageProps {
  error?: Error;
  errorInfo?: {
    componentStack?: string;
  };
  title?: string;
  message?: string;
  showDetails?: boolean;
  showReportButton?: boolean;
  onRetry?: () => void;
  onReport?: (error: Error) => void;
}

export const ErrorPage = ({
  error,
  errorInfo,
  title,
  message,
  showDetails = true,
  showReportButton = true,
  onRetry,
  onReport,
}: ErrorPageProps) => {
  const navigate = useNavigate();
  const { t } = useTranslation();

  const handleRetry = () => {
    if (onRetry) {
      onRetry();
    } else {
      window.location.reload();
    }
  };

  const handleGoHome = () => {
    navigate('/');
  };

  const handleReport = () => {
    if (error && onReport) {
      onReport(error);
    }
  };

  const errorTitle = title || t('error.general_title', 'Đã xảy ra lỗi');
  const errorMessage = message || error?.message || t('error.general_message', 'Có lỗi không mong muốn xảy ra. Vui lòng thử lại sau.');

  return (
    <Container maxWidth="md" sx={{ py: 8 }}>
      <Paper
        elevation={3}
        sx={{
          p: 4,
          textAlign: 'center',
          borderRadius: 3,
        }}
      >
        <Box sx={{ mb: 4 }}>
          <ErrorIcon
            sx={{
              fontSize: 80,
              color: 'error.main',
              mb: 2,
            }}
          />
          
          <Typography variant="h4" component="h1" gutterBottom color="error">
            {errorTitle}
          </Typography>
          
          <Typography variant="body1" color="text.secondary" sx={{ mb: 3 }}>
            {errorMessage}
          </Typography>

          <Alert severity="error" sx={{ mb: 3, textAlign: 'left' }}>
            <Typography variant="body2">
              {t('error.user_action', 'Bạn có thể thử:')}
            </Typography>
            <ul style={{ margin: '8px 0', paddingLeft: '20px' }}>
              <li>{t('error.refresh_page', 'Làm mới trang')}</li>
              <li>{t('error.check_connection', 'Kiểm tra kết nối internet')}</li>
              <li>{t('error.try_later', 'Thử lại sau vài phút')}</li>
              <li>{t('error.contact_support', 'Liên hệ bộ phận hỗ trợ nếu lỗi tiếp tục')}</li>
            </ul>
          </Alert>
        </Box>

        <Stack
          direction={{ xs: 'column', sm: 'row' }}
          spacing={2}
          justifyContent="center"
          sx={{ mb: showDetails && (error || errorInfo) ? 3 : 0 }}
        >
          <Button
            variant="contained"
            startIcon={<RefreshIcon />}
            onClick={handleRetry}
            size="large"
          >
            {t('error.retry', 'Thử lại')}
          </Button>
          
          <Button
            variant="outlined"
            startIcon={<HomeIcon />}
            onClick={handleGoHome}
            size="large"
          >
            {t('error.go_home', 'Về trang chủ')}
          </Button>

          {showReportButton && error && (
            <Button
              variant="outlined"
              color="warning"
              startIcon={<BugReportIcon />}
              onClick={handleReport}
              size="large"
            >
              {t('error.report', 'Báo lỗi')}
            </Button>
          )}
        </Stack>

        {showDetails && (error || errorInfo) && (
          <Accordion sx={{ textAlign: 'left' }}>
            <AccordionSummary expandIcon={<ExpandMoreIcon />}>
              <Typography variant="subtitle2">
                {t('error.technical_details', 'Chi tiết kỹ thuật')}
              </Typography>
            </AccordionSummary>
            <AccordionDetails>
              {error && (
                <Box sx={{ mb: 2 }}>
                  <Typography variant="subtitle2" color="error" gutterBottom>
                    Error:
                  </Typography>
                  <Typography
                    variant="body2"
                    component="pre"
                    sx={{
                      fontFamily: 'monospace',
                      fontSize: '0.75rem',
                      backgroundColor: 'grey.100',
                      p: 1,
                      borderRadius: 1,
                      overflow: 'auto',
                      whiteSpace: 'pre-wrap',
                    }}
                  >
                    {error.name}: {error.message}
                    {error.stack && `\n\nStack trace:\n${error.stack}`}
                  </Typography>
                </Box>
              )}
              
              {errorInfo?.componentStack && (
                <Box>
                  <Typography variant="subtitle2" color="error" gutterBottom>
                    Component Stack:
                  </Typography>
                  <Typography
                    variant="body2"
                    component="pre"
                    sx={{
                      fontFamily: 'monospace',
                      fontSize: '0.75rem',
                      backgroundColor: 'grey.100',
                      p: 1,
                      borderRadius: 1,
                      overflow: 'auto',
                      whiteSpace: 'pre-wrap',
                    }}
                  >
                    {errorInfo.componentStack}
                  </Typography>
                </Box>
              )}
            </AccordionDetails>
          </Accordion>
        )}
      </Paper>
    </Container>
  );
};
