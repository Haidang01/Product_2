import {
  Divider,
  Drawer,
  IconButton,
  Paper,
  Toolbar,
  Typography,
  Stack,
  Box,
  Chip,
} from '@mui/material'
import CloseIcon from '@mui/icons-material/Close'
import {
  FormatColorFillOutlined as ColorIcon,
  LightModeOutlined as LightIcon,
  DarkModeOutlined as DarkIcon,
  DesktopMacOutlined as SystemIcon,
} from '@mui/icons-material'
import SimpleBarScroll from '@/shared/components/ui/SimpleBar'
import VerticalLayout from '@/assets/vertical-layout.svg'
import CollapsedLayout from '@/assets/collapsed-layout.svg'
import useSettingStore, {
  ThemeMode,
} from '../../../../app/store/useSettingStore'
import { useTranslation } from 'react-i18next'

type SettingDrawerProps = {
  open: boolean
  onClose: () => void
}

export default function SettingDrawer({ open, onClose }: SettingDrawerProps) {
  const { t } = useTranslation()
  const {
    primaryColor,
    setPrimaryColor,
    mode,
    toggleTheme,
    drawerOpen,
    toggleLayout,
  } = useSettingStore()
  const colors = ['#02af9b', '#17917a', '#5470c6', '#4caf50', '#ED3D63']
  const inputRef = useRef<HTMLInputElement | null>(null)

  const modes = [
    {
      label: t('drawer_setting.light'),
      value: 'light',
      icon: <LightIcon fontSize='medium' />,
    },
    {
      label: t('drawer_setting.dark'),
      value: 'dark',
      icon: <DarkIcon fontSize='medium' />,
    },
    {
      label: t('drawer_setting.system'),
      value: 'system',
      icon: <SystemIcon fontSize='medium' />,
    },
  ]

  const layouts = [
    {
      label: t('drawer_setting.vertical_layout'),
      value: true,
      svg: VerticalLayout,
    },
    {
      label: t('drawer_setting.collapsed_layout'),
      value: false,
      svg: CollapsedLayout,
    },
  ]

  return (
    <Drawer
      sx={{ zIndex: 1202, position: 'fixed', height: '100%', top: 0, left: 0 }}
      anchor='right'
      open={open}
      onClose={onClose}
    >
      <Paper
        sx={{
          width: 400,
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          borderTopLeftRadius: 8,
          borderBottomLeftRadius: 8,
        }}
      >
        <Toolbar sx={{ justifyContent: 'space-between', px: 3 }}>
          <Stack>
            <Typography variant='h6'>
              {t('drawer_setting.theme_customizer')}
            </Typography>
            <Typography variant='subtitle2' sx={{ color: 'text.secondary' }}>
              {t('drawer_setting.customize_preview')}
            </Typography>
          </Stack>
          <IconButton onClick={onClose}>
            <CloseIcon fontSize='small' sx={{ color: 'text.secondary' }} />
          </IconButton>
        </Toolbar>
        <Divider />
        <SimpleBarScroll>
          <Stack spacing={2} sx={{ p: 3 }}>
            {/* Theming */}
            <Box>
              <Chip
                label={t('drawer_setting.theming')}
                sx={{
                  borderRadius: '4px',
                  lineHeight: 1.53,
                  fontWeight: 500,
                  backgroundColor: 'primary.light',
                  border: 'none',
                }}
                color='primary'
                variant='outlined'
              />
            </Box>
            <Stack spacing={1}>
              <Typography variant='subtitle1' sx={{ color: 'text.secondary' }}>
                {t('drawer_setting.primary_color')}
              </Typography>
              <Stack direction='row' spacing={1}>
                {colors.map((color, idx) => (
                  <Box
                    key={idx}
                    onClick={() => setPrimaryColor(color)}
                    sx={{
                      p: 1,
                      border: `1px solid`,
                      borderColor:
                        color === primaryColor ? primaryColor : 'divider',
                      outline: '1px solid',
                      outlineColor:
                        color === primaryColor ? color : 'transparent',
                      borderRadius: 2,
                      cursor: 'pointer',
                      display: 'flex',
                      justifyContent: 'center',
                      alignItems: 'center',
                      width: 50,
                      height: 50,
                    }}
                  >
                    <Box
                      sx={{
                        backgroundColor: color,
                        width: 30,
                        height: 30,
                        borderRadius: 1.5,
                      }}
                    />
                  </Box>
                ))}
                <Box
                  onClick={() => inputRef.current?.click()}
                  sx={{
                    p: 1,
                    border: '1px solid',
                    borderColor: 'divider',
                    cursor: 'pointer',
                    display: 'flex',
                    borderRadius: 2,
                    justifyContent: 'center',
                    alignItems: 'center',
                    width: 50,
                    height: 50,
                  }}
                >
                  <ColorIcon />
                  <input
                    ref={inputRef}
                    type='color'
                    style={{ opacity: 0, position: 'absolute', zIndex: -1 }}
                    onChange={e => setPrimaryColor(e.target.value)}
                  />
                </Box>
              </Stack>
            </Stack>

            {/* Modes */}
            <Stack spacing={1}>
              <Typography variant='subtitle1' sx={{ color: 'text.secondary' }}>
                {t('drawer_setting.mode')}
              </Typography>
              <Stack direction='row' spacing={2}>
                {modes.map((item, idx) => (
                  <Box
                    key={idx}
                    onClick={() => toggleTheme(item.value as ThemeMode)}
                    sx={{
                      display: 'flex',
                      flexDirection: 'column',
                      alignItems: 'center',
                      width: '100%',
                    }}
                  >
                    <Box
                      sx={{
                        p: 1,
                        border: `1px solid`,
                        borderColor:
                          mode === item.value ? primaryColor : 'divider',
                        borderRadius: 1.5,
                        cursor: 'pointer',
                        display: 'flex',
                        justifyContent: 'center',
                        alignItems: 'center',
                        height: 55,
                        width: '100%',
                      }}
                    >
                      {item.icon}
                    </Box>
                    <Typography
                      variant='subtitle2'
                      sx={{
                        color:
                          mode === item.value
                            ? 'primary.main'
                            : 'text.secondary',
                      }}
                    >
                      {item.label}
                    </Typography>
                  </Box>
                ))}
              </Stack>
            </Stack>

            <Divider />

            {/* Layouts */}
            <Box>
              <Chip
                label={t('drawer_setting.layout')}
                sx={{
                  borderRadius: '4px',
                  lineHeight: 1.53,
                  fontWeight: 500,
                  backgroundColor: 'primary.light',
                  border: 'none',
                }}
                color='primary'
                variant='outlined'
              />
            </Box>
            <Stack spacing={1}>
              <Typography variant='subtitle1' sx={{ color: 'text.secondary' }}>
                {t('drawer_setting.layouts')}
              </Typography>
              <Stack direction='row' spacing={2}>
                {layouts.map((item, idx) => (
                  <Box
                    key={idx}
                    onClick={() => toggleLayout(item.value)}
                    sx={{
                      display: 'flex',
                      flexDirection: 'column',
                      justifyContent: 'start',
                      gap: 1,
                      width: '100%',
                    }}
                  >
                    <Box
                      sx={{
                        p: 1,
                        border: `1px solid`,
                        borderColor:
                          drawerOpen === item.value ? primaryColor : 'divider',
                        outline: '1px solid',
                        outlineColor:
                          drawerOpen === item.value
                            ? primaryColor
                            : 'transparent',
                        borderRadius: 1.5,
                        cursor: 'pointer',
                        display: 'flex',
                        alignItems: 'center',
                      }}
                    >
                      <img src={item.svg} style={{ width: '100%' }} />
                    </Box>
                    <Typography
                      variant='subtitle2'
                      sx={{
                        textAlign: 'center',
                        color:
                          drawerOpen === item.value
                            ? 'primary.main'
                            : 'text.secondary',
                      }}
                    >
                      {item.label}
                    </Typography>
                  </Box>
                ))}
              </Stack>
            </Stack>
          </Stack>
        </SimpleBarScroll>
      </Paper>
    </Drawer>
  )
}
