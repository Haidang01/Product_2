import { Box, Typography, useTheme } from '@mui/material'
import { ReactComponent as RepairServer } from '@/assets/repair-server.svg'
import { Page } from '../business/Page'

export default function Error500() {
  const theme = useTheme()

  return (
    <Page title='Error 500'>
      <Box
        component='main'
        sx={{
          minHeight: '100vh',
          display: 'grid',
          gridTemplateColumns: '1fr',
          placeItems: 'center',
          width: '100%',
          p: 4,
          bgcolor: 'background.default',
        }}
      >
        <Box sx={{ width: '100%', maxWidth: '26rem', textAlign: 'center' }}>
          {/* SVG Illustration */}
          <RepairServer
            style={
              {
                '--primary': theme.palette.primary.main,
                '--dark-400':
                  theme.palette.mode === 'dark'
                    ? theme.palette.grey[400]
                    : theme.palette.grey[500],
                '--dark-600':
                  theme.palette.mode === 'dark'
                    ? theme.palette.grey[600]
                    : theme.palette.grey[700],
              } as React.CSSProperties
            }
            width='100%'
            height='auto'
          />

          {/* Error code */}
          <Typography
            variant='h1'
            fontWeight='bold'
            sx={{
              pt: 8,
              fontSize: '4.5rem',
              color: theme.palette.primary.main,
            }}
          >
            500
          </Typography>

          {/* Title */}
          <Typography
            variant='h5'
            fontWeight={600}
            sx={{
              pt: 4,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[50]
                  : theme.palette.grey[800],
            }}
          >
            Internal Server Error
          </Typography>

          {/* Description */}
          <Typography
            variant='body1'
            sx={{
              pt: 2,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[200]
                  : theme.palette.grey[500],
            }}
          >
            The server has been deserted for a while. Please be patient or try
            again later.
          </Typography>
        </Box>
      </Box>
    </Page>
  )
}
