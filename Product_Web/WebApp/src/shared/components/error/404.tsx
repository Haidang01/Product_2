import { Box, Button, Typography, useTheme } from '@mui/material'
import { Link } from 'react-router-dom'
import { useState } from 'react'

// Local Imports
import Error404Magnify from '@/assets/error-404-magnify.svg'
import { Page } from '../business/Page'

export default function Error404() {
  const theme = useTheme()
  const [btnHovered, setBtnHovered] = useState(false)

  return (
    <Page title='Error 404'>
      <Box
        component='main'
        sx={{
          minHeight: '100vh',
          display: 'grid',
          gridTemplateColumns: '1fr',
          placeItems: 'center',
          width: '100%',
          bgcolor: 'background.default',
        }}
      >
        <Box
          sx={{
            width: '100%',
            maxWidth: '48rem',
            p: 6,
            textAlign: 'center',
          }}
        >
          {/* SVG Illustration */}
          <img
            src={Error404Magnify}
            alt="Error 404 Illustration"
            style={{
              width: '100%',
              height: 'auto',
            }}
          />

          {/* Title */}
          <Typography
            variant='h5'
            fontWeight='600'
            sx={{
              pt: 4,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[50]
                  : theme.palette.grey[800],
            }}
          >
            Oops. This Page Not Found.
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
            This page you are looking for is not available. Please go back to
            home.
          </Typography>

          {/* Back Button */}
          <Box sx={{ mt: 8 }}>
            <Button
              component={Link}
              to='/'
              variant='contained'
              color='primary'
              size='large'
              sx={{
                height: 44,
                fontSize: '1rem',
                boxShadow: btnHovered
                  ? `0 0 12px ${theme.palette.primary.main}`
                  : 'none',
                transition: 'box-shadow 0.3s ease',
              }}
              onMouseEnter={() => setBtnHovered(true)}
              onMouseLeave={() => setBtnHovered(false)}
            >
              Back To Home
            </Button>
          </Box>
        </Box>
      </Box>
    </Page>
  )
}
