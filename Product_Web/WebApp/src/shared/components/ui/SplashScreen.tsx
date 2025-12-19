import { Box, LinearProgress, Stack } from '@mui/material'
import Logo from '@/assets/react.svg'

export function SplashScreen() {
  return (
    <Box
      sx={{
        position: 'fixed',
        inset: 0,
        display: 'grid',
        placeContent: 'center',
        bgcolor: 'background.default',
        zIndex: 1300,
      }}
    >
      <Stack spacing={2} alignItems='center'>
        <Box
          component='img'
          src={Logo}
          sx={{
            width: 112, // ~size-28 (4 * 28)
            height: 112,
          }}
          alt='Logo'
        />

        {/* Linear Progress as loading bar */}
        <LinearProgress
          color='primary'
          sx={{
            width: 120,
            height: 4,
            borderRadius: 2,
            animationDuration: '1s',
          }}
        />
      </Stack>
    </Box>
  )
}
