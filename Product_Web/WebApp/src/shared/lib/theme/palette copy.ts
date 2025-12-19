import type { Palette } from '@mui/material/styles'
import { PaletteMode } from '@mui/material/styles'
import { hexToRgbaWithAlpha, hexToRgbDark } from './palette'

// ==============================|| DEFAULT THEME - PALETTE ||============================== //

export default function PaletteTheme(
  mode: PaletteMode,
  primaryColor: string
): Omit<Palette, 'augmentColor'> {
  const colors = {
    primary: {
      light: hexToRgbaWithAlpha(primaryColor),
      main: primaryColor,
      dark: hexToRgbDark(primaryColor),
      contrastText: '#fff',
    },
    secondary: {
      light: '#ff4081',
      main: '#f50057',
      dark: '#c51162',
      contrastText: '#fff',
    },
    error: {
      light: '#e57373',
      main: '#f44336',
      dark: '#d32f2f',
      contrastText: '#fff',
    },
    warning: {
      light: '#ffb74d',
      main: '#ff9800',
      dark: '#f57c00',
      contrastText: '#fff',
    },
    info: {
      light: '#64b5f6',
      main: '#2196f3',
      dark: '#1976d2',
      contrastText: '#fff',
    },
    success: {
      light: '#81c784',
      main: '#4caf50',
      dark: '#388e3c',
      contrastText: '#fff',
    },
    grey: {
      50: '#fafafa',
      100: '#f5f5f5',
      200: '#eeeeee',
      300: '#e0e0e0',
      400: '#bdbdbd',
      500: '#9e9e9e',
      600: '#757575',
      700: '#616161',
      800: '#424242',
      900: '#212121',
      A100: '#d5d5d5',
      A200: '#aaaaaa',
      A400: '#303030',
      A700: '#616161',
    },
    common: {
      black: '#000',
      white: '#fff',
    },
  }

  // Tạo theme với các thông số màu sắc đã định nghĩa
  return {
    mode,
    common: {
      black: '#000',
      white: '#fff',
    },
    primary: colors.primary,
    secondary: colors.secondary,
    error: colors.error,
    warning: colors.warning,
    info: {
      main: colors.info.main,
      light: colors.info.light,
      dark: colors.info.dark,
      contrastText: colors.info.contrastText,
    },
    success: colors.success,
    grey: colors.grey,
    text: {
      primary:
        mode === 'light' ? 'rgba(0, 0, 0, 0.7)' : 'rgba(255, 255, 255, 0.87)',
      secondary:
        mode === 'light' ? 'rgba(0, 0, 0, 0.6)' : 'rgba(255, 255, 255, 0.6)',
      disabled:
        mode === 'light' ? 'rgba(0, 0, 0, 0.38)' : 'rgba(255, 255, 255, 0.38)',
    },
    action: {
      disabledBackground: mode === 'light' ? '#e9ecef' : '#2e2e2e',
      disabled: mode === 'light' ? '#9e9e9e' : '#6e6e6e',
      activatedOpacity: 0.12,
      hoverOpacity: 0.04,
      selectedOpacity: 0.08,
      active:
        mode === 'light' ? 'rgba(0, 0, 0, 0.54)' : 'rgba(255, 255, 255, 0.54)',
      hover:
        mode === 'light' ? 'rgba(0, 0, 0, 0.04)' : 'rgba(255, 255, 255, 0.04)',
      selected:
        mode === 'light' ? 'rgba(0, 0, 0, 0.08)' : 'rgba(255, 255, 255, 0.08)',
      focus:
        mode === 'light' ? 'rgba(0, 0, 0, 0.12)' : 'rgba(255, 255, 255, 0.12)',
      focusOpacity: 0.12,
      disabledOpacity: 1,
    },
    divider:
      mode === 'light' ? 'rgba(0, 0, 0, 0.12)' : 'rgba(255, 255, 255, 0.12)',
    background: {
      paper: mode === 'light' ? '#fff' : '#2B2C40',
      default: mode === 'light' ? '#fff' : '#2B2C40',
    },
    tonalOffset: 0.2,
    contrastThreshold: 3,
    getContrastText: (background: string) =>
      background === colors.grey[50] ? colors.grey[800] : colors.common.white,
  }
}
