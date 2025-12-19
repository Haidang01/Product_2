import { Box, Typography, useTheme } from '@mui/material'
// Import SVG as React component
import Authorize from '@/assets/authorize.svg'
import { Page } from '../business/Page'

export default function Error401() {
  const theme = useTheme()

  return (
    <Page title='Error 401'>
      <Box
        component='main'
        sx={{
          minHeight: '100vh',
          position: 'relative',
          display: 'grid',
          gridTemplateColumns: '1fr',
          placeItems: 'center',
          p: 4,
          bgcolor: 'background.default',
        }}
      >
        <Box
          sx={{
            width: '100%',
            maxWidth: '26rem',
            textAlign: 'center',
          }}
        >
          <Box
            sx={{
              width: '100%',
              '& svg': {
                width: '100%',
                height: 'auto',
                '--primary': theme.palette.primary.main,
                '--dark-500':
                  theme.palette.mode === 'dark'
                    ? theme.palette.grey[500]
                    : theme.palette.grey[700],
              },
            }}
          >
            <Authorize />
          </Box>

          {/* Error code */}
          <Typography
            variant='h2'
            fontWeight='bold'
            sx={{
              pt: 4,
              color: theme.palette.primary.main,
            }}
          >
            401
          </Typography>

          {/* Title */}
          <Typography
            variant='h5'
            fontWeight='semibold'
            sx={{
              pt: 4,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[50]
                  : theme.palette.grey[800],
            }}
          >
            You are not authorized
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
            You are missing the required rights to be able to access this page.
          </Typography>
        </Box>
      </Box>
    </Page>
  )
}
