import {
  Backdrop,
  CircularProgress,
  Typography,
  Box,
} from '@mui/material'
import { useTranslation } from 'react-i18next'
import { useLoadingStore } from '@/app/store/useLoadingStore'

interface GlobalLoaderProps {
  open?: boolean
  size?: number
  message?: string
}


export function GlobalLoader({
  open,
  size,
  message,
}: GlobalLoaderProps) {
  const {t} = useTranslation()
  const { isLoading, message: storeMessage, size: storeSize } = useLoadingStore()

  const isOpen = open !== undefined ? open : isLoading
  const displaySize = size || storeSize || 60
  const displayMessage = message || storeMessage || t('loading')

  if (!isOpen) return null

  return (
    <Backdrop
      sx={{ 
        color: '#fff', 
        zIndex: (theme) => theme.zIndex.drawer + 1,
        backgroundColor: 'rgba(0, 0, 0, 0.5)'
      }}
      open={isOpen}
    >
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          gap: 2,
        }}
      >
        <CircularProgress color="inherit" size={displaySize} />
        {displayMessage && (
          <Typography
            variant="body1"
            sx={{
              color: 'white',
              textAlign: 'center',
              opacity: 0.9,
              fontWeight: 'medium',
            }}
          >
            {displayMessage}
          </Typography>
        )}
      </Box>
    </Backdrop>
  )
}
