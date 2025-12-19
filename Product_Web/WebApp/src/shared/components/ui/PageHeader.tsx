import { Box, Typography, Breadcrumbs, Link, Divider } from '@mui/material';
import { ReactNode } from 'react';

export interface PageHeaderProps {
  title: string;
  subtitle?: string;
  breadcrumbs?: Array<{
    label: string;
    href?: string;
  }>;
  actions?: ReactNode;
}

export const PageHeader = ({ 
  title, 
  subtitle, 
  breadcrumbs, 
  actions 
}: PageHeaderProps) => {
  return (
    <Box sx={{ mb: 3 }}>
      {breadcrumbs && (
        <Breadcrumbs sx={{ mb: 1 }}>
          {breadcrumbs.map((breadcrumb, index) => (
            breadcrumb.href ? (
              <Link 
                key={index} 
                underline="hover" 
                color="inherit" 
                href={breadcrumb.href}
              >
                {breadcrumb.label}
              </Link>
            ) : (
              <Typography key={index} color="text.primary">
                {breadcrumb.label}
              </Typography>
            )
          ))}
        </Breadcrumbs>
      )}
      
      <Box 
        sx={{ 
          display: 'flex', 
          justifyContent: 'space-between', 
          alignItems: 'center',
          mb: 2 
        }}
      >
        <Box>
          <Typography variant="h4" component="h1" gutterBottom>
            {title}
          </Typography>
          {subtitle && (
            <Typography variant="body1" color="text.secondary">
              {subtitle}
            </Typography>
          )}
        </Box>
        
        {actions && (
          <Box sx={{ display: 'flex', gap: 1 }}>
            {actions}
          </Box>
        )}
      </Box>
      
      <Divider />
    </Box>
  );
};
