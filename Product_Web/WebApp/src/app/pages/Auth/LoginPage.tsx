import React, { useState, useEffect } from 'react'
import {
  TextField,
  Button,
  Typography,
  FormControlLabel,
  Checkbox,
  IconButton,
  InputAdornment,
  Stack,
  Box,
  Paper,
  FormLabel,
} from '@mui/material'
import {
  Visibility,
  VisibilityOff,
  Login as LoginIcon,
} from '@mui/icons-material'
import { useForm, Controller } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useNavigate, useLocation } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import LanguageSelector from '@/shared/components/business/LanguageSelector'
import { PageHelmet } from '@/shared/components'
import { RememberMeData, LoginRequest } from '@/shared/types'
import { decrypt, encrypt } from '@/shared/utils'
import { useLogin } from '@/shared/hooks/useAuthActions'

// Validation schema
const loginSchema = z.object({
  userName: z
    .string()
    .min(1, 'Tên đăng nhập không được để trống')
    .max(50, 'Tên đăng nhập không được quá 50 ký tự'),
  password: z
    .string()
    .min(1, 'Mật khẩu không được để trống')
    .max(100, 'Mật khẩu không được quá 100 ký tự'),
})

type LoginFormData = z.infer<typeof loginSchema>

export const OptimizedLoginPage: React.FC = () => {
  const navigate = useNavigate()
  const location = useLocation()
  const { t } = useTranslation()

  // Use React Query hook for login with remember me callback
  const loginMutation = useLogin((response, credentials) => {
    if (rememberMe) {
      console.log('💾 Saving credentials to localStorage...')
      const rememberData: RememberMeData = {
        encryptedUsername: encrypt(credentials.userName),
        encryptedPassword: encrypt(credentials.password),
        timestamp: Date.now(),
      }
      console.log('🔐 Encrypted credentials:', {
        hasEncryptedUsername: !!rememberData.encryptedUsername,
        hasEncryptedPassword: !!rememberData.encryptedPassword,
        timestamp: rememberData.timestamp
      })

      localStorage.setItem(
        'rememberedCredentials',
        JSON.stringify(rememberData)
      )
    } else {
      localStorage.removeItem('rememberedCredentials')
    }

    // Debug log navigation
    const targetUrl = returnUrl ? decodeURIComponent(returnUrl) : '/'
    console.log('🔄 Navigating to:', targetUrl)

    setTimeout(() => {
      if (returnUrl) {
        navigate(decodeURIComponent(returnUrl))
      } else {
        navigate('/')
      }
    }, 100)
  })

  const isLoading = loginMutation.isPending

  // Get return URL from query params
  const searchParams = new URLSearchParams(location.search)
  const returnUrl = searchParams.get('returnUrl')

  // Local state
  const [showPassword, setShowPassword] = useState(false)
  const [rememberMe, setRememberMe] = useState(true)

  // Form setup
  const {
    control,
    handleSubmit,
    reset,
    formState: { errors, isValid },
  } = useForm<LoginFormData>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      userName: '',
      password: '',
    },
    mode: 'onChange',
  })
  // Load remembered credentials on mount
  useEffect(() => {
    try {
      const rememberedData = localStorage.getItem('rememberedCredentials')

      if (rememberedData) {
        const parsed: RememberMeData = JSON.parse(rememberedData)

        const decryptedUsername = decrypt(parsed.encryptedUsername)
        const decryptedPassword = decrypt(parsed.encryptedPassword)

        if (decryptedUsername && decryptedPassword) {
          // Dùng reset() để set values và trigger validation
          reset({
            userName: decryptedUsername,
            password: decryptedPassword,
          })
          setRememberMe(true)
        } else {
          localStorage.removeItem('rememberedCredentials')
        }
      }
    } catch (error) {
      // Clear corrupted data
      localStorage.removeItem('rememberedCredentials')
    }
  }, [reset])

  // Handle form submission
  const onSubmit = async (data: LoginFormData) => {
    const loginRequest: LoginRequest = {
      userName: data.userName.trim(),
      password: data.password.trim(),
    }

    loginMutation.mutate(loginRequest)
  }

  const handleTogglePassword = () => {
    setShowPassword(!showPassword)
  }

  const handleKeyPress = (event: React.KeyboardEvent) => {
    if (event.key === 'Enter' && isValid) {
      handleSubmit(onSubmit)()
    }
  }

  return (
    <Box
      sx={{
        minHeight: '100vh',
        width: '100%',
        display: 'flex',
        flexDirection: 'column',
        gap: 2,
        alignItems: 'center',
        justifyContent: 'center',
        backgroundImage: `url(${`${import.meta.env.VITE_NODE_ENV === 'development' ? 'http://localhost' : 'http://192.168.0.188'}:${import.meta.env.VITE_API_PORT}/bg.jpg`})`,
      }}
    >
      <PageHelmet title={t('auth.login')} />
      <Box sx={{ position: 'absolute', top: 30, right: 30 }}>
        <LanguageSelector />
      </Box>
      <Paper
        sx={{
          padding: 5,
          borderRadius: '4px',
          width: 400,
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
        }}
      >
        <img
          src='/logo_Product.png'
          alt='logo'
          style={{ width: 200, objectFit: 'cover' }}
        />
        <Typography variant='subtitle1'>{t('auth.welcome_back')}</Typography>
        <Typography variant='subtitle2' sx={{ marginBottom: 4 }}>
          {t('auth.login_to_continue')}
        </Typography>

        {/* Login Form */}
        <Stack
          spacing={2}
          component='form'
          sx={{ width: '100%' }}
          onSubmit={handleSubmit(onSubmit)}
        >
          {/* Username Field */}
          <Controller
            name='userName'
            control={control}
            render={({ field }) => (
              <TextField
                {...field}
                label='Tên đăng nhập'
                variant='outlined'
                fullWidth
                size='small'
                autoComplete='username'
                autoFocus
                error={!!errors.userName}
                helperText={errors.userName?.message}
                onKeyPress={handleKeyPress}
                disabled={isLoading}
              />
            )}
          />

          {/* Password Field */}
          <Controller
            name='password'
            control={control}
            render={({ field }) => (
              <TextField
                {...field}
                label='Mật khẩu'
                type={showPassword ? 'text' : 'password'}
                variant='outlined'
                fullWidth
                size='small'
                autoComplete='current-password'
                error={!!errors.password}
                helperText={errors.password?.message}
                onKeyPress={handleKeyPress}
                disabled={isLoading}
                InputProps={{
                  endAdornment: (
                    <InputAdornment position='end'>
                      <IconButton
                        onClick={handleTogglePassword}
                        onMouseDown={e => e.preventDefault()}
                        disabled={isLoading}
                        edge='end'
                      >
                        {showPassword ? <VisibilityOff /> : <Visibility />}
                      </IconButton>
                    </InputAdornment>
                  ),
                }}
              />
            )}
          />

          <Box
            sx={{
              display: 'flex',
              width: '100%',
              justifyContent: 'space-between',
              alignItems: 'center',
            }}
          >
            <FormControlLabel
              control={
                <Checkbox
                  checked={rememberMe}
                  onChange={e => setRememberMe(e.target.checked)}
                  disabled={isLoading}
                />
              }
              label={t('auth.remember_account')}
              sx={{
                '& .MuiFormControlLabel-label': {
                  fontSize: 14,
                  fontWeight: 500,
                  color: '#333',
                },
              }}
            />
            <FormLabel
              sx={{
                fontSize: 13,
                cursor: 'pointer',
                color: '#1976d2',
                '&:hover': {
                  textDecoration: 'underline',
                },
              }}
            >
              {t('auth.forgot_password')}
            </FormLabel>
          </Box>

          {/* Submit Button */}
          <Button
            type='submit'
            variant='contained'
            fullWidth
            size='medium'
            disabled={!isValid || isLoading}
            startIcon={<LoginIcon />}
            sx={{ py: 0.5 }}
          >
            {isLoading ? 'Đang đăng nhập...' : 'Đăng nhập'}
          </Button>
        </Stack>
      </Paper>
      <Typography variant='body2' color='textDisabled' textAlign='center'>
        © 2024 HD Product. All rights reserved.
      </Typography>
    </Box>
  )
}

export default OptimizedLoginPage
