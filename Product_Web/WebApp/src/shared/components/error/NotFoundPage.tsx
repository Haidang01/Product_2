import {
  Box,
  Typography,
  Button,
  Container,
  Paper,
  Stack,
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
  Divider,
} from '@mui/material';
import {
  SearchOff as NotFoundIcon,
  Home as HomeIcon,
  ArrowBack as BackIcon,
  Dashboard as DashboardIcon,
  Person as PersonIcon,
  Inventory as InventoryIcon,
  ShoppingCart as ShoppingCartIcon,
  Assessment as ReportIcon,
} from '@mui/icons-material';
import { useNavigate, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

interface NotFoundPageProps {
  title?: string;
  message?: string;
  showSuggestions?: boolean;
  customSuggestions?: Array<{
    label: string;
    path: string;
    icon?: React.ReactNode;
  }>;
}

export const NotFoundPage = ({
  title,
  message,
  showSuggestions = true,
  customSuggestions,
}: NotFoundPageProps) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { t } = useTranslation();

  const handleGoHome = () => {
    navigate('/');
  };

  const handleGoBack = () => {
    navigate(-1);
  };

  const handleNavigate = (path: string) => {
    navigate(path);
  };

  const defaultSuggestions = [
    {
      label: t('navigation.dashboard', 'Dashboard'),
      path: '/dashboard',
      icon: <DashboardIcon />,
    },
    {
      label: t('navigation.master', 'Quản lý master'),
      path: '/master',
      icon: <PersonIcon />,
    },
    {
      label: t('navigation.inventory', 'Quản lý kho'),
      path: '/inventory',
      icon: <InventoryIcon />,
    },
    {
      label: t('navigation.sales', 'Quản lý bán hàng'),
      path: '/sales',
      icon: <ShoppingCartIcon />,
    },
    {
      label: t('navigation.reports', 'Báo cáo'),
      path: '/reports',
      icon: <ReportIcon />,
    },
  ];

  const suggestions = customSuggestions || defaultSuggestions;

  const pageTitle = title || t('error.not_found_title', 'Không tìm thấy trang');
  const pageMessage = message || t('error.not_found_message', 'Trang bạn đang tìm kiếm không tồn tại hoặc đã bị di chuyển.');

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
          <NotFoundIcon
            sx={{
              fontSize: 120,
              color: 'text.secondary',
              mb: 2,
            }}
          />
          
          <Typography variant="h1" component="h1" sx={{ fontSize: '6rem', fontWeight: 'bold', color: 'primary.main', mb: 1 }}>
            404
          </Typography>
          
          <Typography variant="h4" component="h2" gutterBottom>
            {pageTitle}
          </Typography>
          
          <Typography variant="body1" color="text.secondary" sx={{ mb: 3, maxWidth: 600, mx: 'auto' }}>
            {pageMessage}
          </Typography>

          <Typography variant="body2" color="text.secondary" sx={{ mb: 4 }}>
            URL: <code style={{ backgroundColor: '#f5f5f5', padding: '2px 6px', borderRadius: '4px' }}>
              {location.pathname}
            </code>
          </Typography>
        </Box>

        <Stack
          direction={{ xs: 'column', sm: 'row' }}
          spacing={2}
          justifyContent="center"
          sx={{ mb: showSuggestions ? 4 : 0 }}
        >
          <Button
            variant="contained"
            startIcon={<HomeIcon />}
            onClick={handleGoHome}
            size="large"
          >
            {t('error.go_home', 'Về trang chủ')}
          </Button>
          
          <Button
            variant="outlined"
            startIcon={<BackIcon />}
            onClick={handleGoBack}
            size="large"
          >
            {t('error.go_back', 'Quay lại')}
          </Button>
        </Stack>

        {showSuggestions && suggestions.length > 0 && (
          <>
            <Divider sx={{ my: 3 }}>
              <Typography variant="body2" color="text.secondary">
                {t('error.suggestions', 'Hoặc bạn có thể truy cập')}
              </Typography>
            </Divider>

            <Box sx={{ maxWidth: 400, mx: 'auto' }}>
              <List>
                {suggestions.map((suggestion, index) => (
                  <ListItem
                    key={index}
                    component="button"
                    onClick={() => handleNavigate(suggestion.path)}
                    sx={{
                      borderRadius: 1,
                      mb: 1,
                      cursor: 'pointer',
                      '&:hover': {
                        backgroundColor: 'action.hover',
                      },
                    }}
                  >
                    {suggestion.icon && (
                      <ListItemIcon sx={{ minWidth: 40 }}>
                        {suggestion.icon}
                      </ListItemIcon>
                    )}
                    <ListItemText
                      primary={suggestion.label}
                      primaryTypographyProps={{
                        variant: 'body2',
                      }}
                    />
                  </ListItem>
                ))}
              </List>
            </Box>
          </>
        )}

        <Box sx={{ mt: 4, pt: 3, borderTop: 1, borderColor: 'divider' }}>
          <Typography variant="body2" color="text.secondary">
            {t('error.need_help', 'Cần hỗ trợ?')}{' '}
            <Button
              variant="text"
              size="small"
              onClick={() => window.open('mailto:support@hds.com', '_blank')}
            >
              {t('error.contact_support', 'Liên hệ hỗ trợ')}
            </Button>
          </Typography>
        </Box>
      </Paper>
    </Container>
  );
};
