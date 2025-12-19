import React, { useState } from 'react'
import {
  Avatar,
  Menu,
  MenuItem,
  IconButton,
  Divider,
  ListItemIcon,
  Typography,
  Box,
  Snackbar,
  Alert,
} from '@mui/material'
import { Logout, AccountCircle, VpnKey } from '@mui/icons-material'
import { useNavigate } from 'react-router-dom'
import { Stack } from '@mui/system'
import { useTranslation } from 'react-i18next'
import { FieldValues } from 'react-hook-form'
import { HdsManualDialog } from '../ui'
import { useLogout } from '@/shared/hooks/useAuthActions'
import { useAuthStore } from '@/app/store/authStore'

const UserMenu: React.FC = () => {
  const { t } = useTranslation()
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null)
  const open = Boolean(anchorEl)
  const navigate = useNavigate()
  const { logout } = useLogout()
  const [modelState, setModelState] = useState({
    isChangePassword: false,
  })
  const [toast, setToast] = useState<{
    message: string
    severity: 'success' | 'error' | 'info' | 'warning'
    open: boolean
  }>({
    message: '',
    severity: 'info',
    open: false,
  })
  const userInfo = useAuthStore(state => state.userInfo)
  // Giả sử bạn có thông tin người dùng từ localStorage hoặc API
  const userName = userInfo?.isHdCore ? userInfo?.userName + " (HD_Core)" : userInfo?.userName 
  const userEmail = userInfo?.email || ''

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget)
  }

  const handleMenuClose = () => {
    setAnchorEl(null)
  }

  const handleLogout = () => {
    logout()
    handleMenuClose()
  }

  const handleCloseToast = () => {
    setToast(prev => ({ ...prev, open: false }))
  }

  const changePassword = async (formData: FieldValues) => {
    console.log(formData)

    // const response = await userService.changePassword(formData);
    // if (response) {
    //     toast.success('Đổi mật khẩu thành công!');
    //     setModelState({ ...modelState, isChangePassword: false });
    //     localStorage.removeItem('authToken');
    //     localStorage.removeItem('userInfo');
    //     navigate('/login', { replace: true });
    // }
  }

  return (
    <>
      <IconButton onClick={handleMenuOpen} sx={{ ml: 2, p: 0 }}>
        <Avatar alt='User Avatar' src='/avatar.png' />
      </IconButton>
      <Menu
        anchorEl={anchorEl}
        open={open}
        onClose={handleMenuClose}
        onClick={handleMenuClose}
        PaperProps={{
          elevation: 3,
          sx: { mt: 1.5, width: 260 },
        }}
        anchorOrigin={{
          vertical: 'bottom',
          horizontal: 'right',
        }}
        transformOrigin={{
          vertical: 'top',
          horizontal: 'right',
        }}
      >
        <Box sx={{ px: 2, py: 1, textAlign: 'center' }}>
          <Stack direction='row' spacing={1}>
            <Avatar
              alt={userName}
              src='/avatar.png'
              sx={{
                width: 50,
                height: 50,
                margin: '0 auto',
                transition: 'transform 0.3s ease-in-out',
                '&:hover': {
                  transform: 'scale(4)',
                  bottom: -30,
                  left: 20,
                },
              }}
            />
            <Box sx={{ textAlign: 'left' }}>
              <Typography variant='subtitle1' sx={{ fontWeight: 600 }}>
                {userName}
              </Typography>
              <Typography variant='body2' color='text.secondary'>
                {userEmail}
              </Typography>
            </Box>
          </Stack>
        </Box>
        <Divider sx={{ mb: 1 }} />

        {/* Menu Tùy Chọn */}
        <MenuItem onClick={() => navigate('/profile')}>
          <ListItemIcon>
            <AccountCircle fontSize='small' />
          </ListItemIcon>
          <Typography variant='inherit'>
            {t('user_menu.account_info')}
          </Typography>
        </MenuItem>
        <MenuItem
          onClick={() =>
            setModelState({ ...modelState, isChangePassword: true })
          }
        >
          <ListItemIcon>
            <VpnKey fontSize='small' />
          </ListItemIcon>
          <Typography variant='inherit'>
            {t('user_menu.change_password')}
          </Typography>
        </MenuItem>
        <Divider />
        <MenuItem onClick={handleLogout}>
          <ListItemIcon>
            <Logout fontSize='small' />
          </ListItemIcon>
          <Typography variant='inherit'>{t('user_menu.logout')}</Typography>
        </MenuItem>
      </Menu>
      <HdsManualDialog
        open={modelState.isChangePassword}
        onOk={changePassword}
        title={'Đổi mật khẩu'}
        okVisible
        onCancel={() =>
          setModelState({ ...modelState, isChangePassword: false })
        }
        fields={[
          {
            label: 'Mật khẩu cũ',
            property: 'oldPassword',
            type: 'password',
            required: true,
            value: '',
          },
          {
            label: 'Mật khẩu mới',
            property: 'newPassword',
            type: 'password',
            required: true,
            value: '',
          },
          {
            label: 'Nhập lại mật khẩu mới',
            property: 'confirmPassword',
            type: 'password',
            required: true,
            value: '',
          },
        ]}
        maxWidth='xs'
      />

      {/* MUI Snackbar thay thế cho react-toastify */}
      <Snackbar
        open={toast.open}
        autoHideDuration={5000}
        onClose={handleCloseToast}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert
          onClose={handleCloseToast}
          severity={toast.severity}
          sx={{ width: '100%' }}
          variant='filled'
        >
          {toast.message}
        </Alert>
      </Snackbar>
    </>
  )
}

export default UserMenu
