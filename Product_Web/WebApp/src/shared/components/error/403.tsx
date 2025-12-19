import { Box, Button, Typography, useTheme } from '@mui/material'
import { useNavigate } from 'react-router-dom'
import { useState, useEffect } from 'react'
import { toast } from 'sonner'

// Local Imports
import { Page } from '../business/Page'
import { useAuthStore } from '@/app/store/authStore'
import usePermissionStore from '@/app/store/usePermissionStore'
import { authService } from '@/shared/api'

export default function Error403() {
  const theme = useTheme()
  const navigate = useNavigate()
  const [btnHovered, setBtnHovered] = useState(false)
  const [isRefreshing, setIsRefreshing] = useState(false)
  
  const { userInfo } = useAuthStore()
  const { setPermissions } = usePermissionStore()

  useEffect(() => {
    const refreshPermissions = async () => {
      if (!userInfo?.userName) {
        console.log('No user info available for permission refresh')
        return
      }

      try {
        setIsRefreshing(true)
        const newPermissions = await authService.getPermissions(userInfo.userName)
        
        setPermissions(newPermissions as any)
      } catch (error) {
        console.error('❌ Failed to refresh permissions:', error)
      } finally {
        setIsRefreshing(false)
      }
    }

    const timer = setTimeout(refreshPermissions, 1000)
    
    return () => clearTimeout(timer)
  }, [userInfo?.userName, setPermissions])

  const handleGoBack = () => {
    navigate(-1)
  }

  const handleGoHome = () => {
    navigate('/dashboard')
  }



  return (
    <Page title='Error 403'>
      <Box
        component='main'
        sx={{
          minHeight: '100vh',
          display: 'grid',
          gridTemplateColumns: '1fr',
          placeItems: 'center',
          width: '100%',
          bgcolor: 'background.default',
          p: 4,
        }}
      >
        <Box
          sx={{
            width: '100%',
            maxWidth: '48rem',
            textAlign: 'center',
          }}
        >
          {/* Error code */}
          <Typography
            variant='h1'
            fontWeight='bold'
            sx={{
              fontSize: '8rem',
              color: 'error.main',
              mb: 2,
            }}
          >
            403
          </Typography>

          {/* Title */}
          <Typography
            variant='h4'
            fontWeight='600'
            sx={{
              mb: 2,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[50]
                  : theme.palette.grey[800],
            }}
          >
            Bạn không có quyền truy cập
          </Typography>

          {/* Description */}
          <Typography
            variant='body1'
            sx={{
              mb: 2,
              color:
                theme.palette.mode === 'dark'
                  ? theme.palette.grey[200]
                  : theme.palette.grey[500],
            }}
          >
            Bạn không có quyền thực hiện hành động này.
          </Typography>

          {/* Status message */}
          <Typography
            variant='body2'
            sx={{
              mb: 4,
              color: isRefreshing ? 'primary.main' : 'success.main',
              fontStyle: 'italic',
              fontWeight: 500,
            }}
          >
            {isRefreshing ? '🔄 Đang tự động cập nhật quyền của bạn...' : '✅ Quyền đã được cập nhật. Vui lòng thử lại thao tác.'}
          </Typography>

          {/* Action Buttons */}
          <Box sx={{ display: 'flex', gap: 2, justifyContent: 'center', flexWrap: 'wrap' }}>
            <Button
              variant='outlined'
              color='primary'
              size='large'
              onClick={handleGoBack}
              sx={{
                height: 44,
                fontSize: '1rem',
              }}
            >
              Quay lại
            </Button>
            
            <Button
              variant='contained'
              color='primary'
              size='large'
              onClick={handleGoHome}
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
              Về trang chủ
            </Button>
          </Box>
        </Box>
      </Box>
    </Page>
  )
}