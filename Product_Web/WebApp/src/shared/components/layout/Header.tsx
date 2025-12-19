import AppBar from '@mui/material/AppBar'
import Toolbar from '@mui/material/Toolbar'
import IconButton from '@mui/material/IconButton'
import MenuIcon from '@mui/icons-material/Menu'
import MenuOpenOutlinedIcon from '@mui/icons-material/MenuOpenOutlined'
import FullscreenIcon from '@mui/icons-material/Fullscreen'
import { Stack } from '@mui/material'
import SettingsOutlinedIcon from '@mui/icons-material/SettingsOutlined'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import SettingDrawer from '../business/SettingDrawer'
import UserMenu from './UserMenu'
import { LanguageSelector } from '../business'
import { BootstrapTooltip } from '../ui'
interface HeaderProps {
  toggleDrawer: () => void
  mainContentWidth: string
  transitionDuration?: string
  drawerOpen?: boolean
  toggleFullscreen?: () => void
}

export const Header = ({
  drawerOpen,
  toggleDrawer,
  mainContentWidth,
  transitionDuration,
  toggleFullscreen,
}: HeaderProps): JSX.Element => {
  const { t } = useTranslation()
  const [openSetting, setOpenSetting] = useState(false)
  const handleOpenSetting = () => {
    setOpenSetting(true)
  }
  const handleCloseSetting = () => {
    setOpenSetting(false)
  }

  return (
    <AppBar
      position='fixed'
      sx={{
        zIndex: 1201,
        width: mainContentWidth,
        transition: `width ${transitionDuration} ease, margin-left ${transitionDuration} ease`,
      }}
    >
      <Toolbar sx={{ justifyContent: 'space-between' }}>
        {/* Bên trái */}
        <Stack sx={{ display: 'flex', alignItems: 'center' }}>
          <BootstrapTooltip title={t('header.collapse_menu')}>
            <IconButton
              sx={{ borderRadius: 3 }}
              onClick={toggleDrawer}
              color='inherit'
              aria-label='menu'
            >
              {drawerOpen ? <MenuOpenOutlinedIcon /> : <MenuIcon />}
            </IconButton>
          </BootstrapTooltip>
        </Stack>

        {/* Bên phải */}
        <Stack direction={'row'} spacing={2}>
          <LanguageSelector />
          <BootstrapTooltip title={t('header.fullscreen')}>
            <IconButton
              sx={{
                borderRadius: 3,
                width: 36,
                height: 36,
                // backgroundColor: (theme) => theme.palette.primary.light,
              }}
              color='inherit'
              aria-label='fullscreen'
              onClick={toggleFullscreen}
            >
              <FullscreenIcon
                sx={{
                  fontSize: 18,
                }}
              />
            </IconButton>
          </BootstrapTooltip>
          <BootstrapTooltip title={t('header.toggle_settings_drawer')}>
            <IconButton
              sx={{
                borderRadius: 3,
                width: 36,
                height: 36,
              }}
              onClick={handleOpenSetting}
              color='inherit'
              aria-label='setting'
            >
              <SettingsOutlinedIcon
                sx={{
                  fontSize: 18,
                }}
              />
            </IconButton>
          </BootstrapTooltip>
          <UserMenu />
        </Stack>
      </Toolbar>
      <SettingDrawer open={openSetting} onClose={handleCloseSetting} />
    </AppBar>
  )
}
