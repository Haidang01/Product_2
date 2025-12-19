import { useState } from 'react'
import {
  Menu,
  MenuItem,
  Box,
  IconButton,
  ListItemIcon,
  ListItemText,
} from '@mui/material'
import i18next from 'i18next'
import GTranslateOutlinedIcon from '@mui/icons-material/GTranslateOutlined'
import BootstrapTooltip from '../ui/BootstrapTooltip'
import { useTranslation } from 'react-i18next'

const languageOptions = [
  { code: 'vi-VN', label: 'Tiếng Việt', flag: '🇻🇳' },
  { code: 'en-US', label: 'English', flag: '🇺🇸' },
  { code: 'ja-JP', label: '日本語', flag: '🇯🇵' },
]

const LanguageSelector = () => {
  const { t } = useTranslation()
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null)
  const [language, setLanguage] = useState(i18next.language)
  const open = Boolean(anchorEl)

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget)
  }

  const handleMenuClose = () => {
    setAnchorEl(null)
  }

  const handleChangeLanguage = (code: string) => {
    setLanguage(code)
    i18next.changeLanguage(code)
    handleMenuClose()
  }

  return (
    <Box display='flex' alignItems='center'>
      <BootstrapTooltip title={t('header.language')}>
        <IconButton
          sx={{
            borderRadius: 3,
          }}
          onClick={handleMenuOpen}
        >
          <GTranslateOutlinedIcon sx={{ color: '#ffffff' }} fontSize='medium' />
        </IconButton>
      </BootstrapTooltip>
      <Menu anchorEl={anchorEl} open={open} onClose={handleMenuClose}>
        {languageOptions.map(option => (
          <MenuItem
            key={option.code}
            selected={option.code === language}
            onClick={() => handleChangeLanguage(option.code)}
          >
            <ListItemIcon>{option.flag}</ListItemIcon>
            <ListItemText>{option.label}</ListItemText>
          </MenuItem>
        ))}
      </Menu>
    </Box>
  )
}

export default LanguageSelector
