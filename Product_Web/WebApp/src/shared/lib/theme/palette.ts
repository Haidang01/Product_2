import { PaletteMode, Palette } from '@mui/material/styles'

export const hexToRgbaWithAlpha = (hex: string, alpha = 0.08) => {
  // Loại bỏ dấu '#'
  const cleanHex = hex.replace('#', '')
  // Chuyển các phần của hex sang RGB
  const r = parseInt(cleanHex.substring(0, 2), 16)
  const g = parseInt(cleanHex.substring(2, 4), 16)
  const b = parseInt(cleanHex.substring(4, 6), 16)
  // Trả về giá trị rgba với alpha
  return `rgba(${r}, ${g}, ${b}, ${alpha})`
}

export const hexToRgbDark = (hex: string, darkenFactor = 1.1) => {
  // Loại bỏ dấu '#'
  const cleanHex = hex.replace('#', '')
  // Chuyển các phần của hex sang RGB
  let r = parseInt(cleanHex.substring(0, 2), 16)
  let g = parseInt(cleanHex.substring(2, 4), 16)
  let b = parseInt(cleanHex.substring(4, 6), 16)

  // Làm đậm màu (tăng giá trị RGB)
  r = Math.min(255, r * darkenFactor)
  g = Math.min(255, g * darkenFactor)
  b = Math.min(255, b * darkenFactor)

  // Trả về giá trị rgb
  return `rgb(${r}, ${g}, ${b})`
}

// ==============================|| PALETTE THEME ||============================== //

export default function createPalette(
  mode: PaletteMode,
  primaryColor: string
): Omit<Palette, 'augmentColor'> {
  const colors = {
    primary: {
      light: hexToRgbaWithAlpha(primaryColor), // More visible light variant
      main: primaryColor,
      dark: hexToRgbDark(primaryColor), // Slightly lighter dark variant
      contrastText: '#fff',
    },
    common: {
      black: '#000',
      white: '#fff',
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
      A100: '#f5f5f5',
      A200: '#eeeeee',
      A400: '#bdbdbd',
      A700: '#616161',
    },
    getContrastText: (background: string) =>
      background === colors.grey[50] ? colors.grey[800] : colors.common.white,
  }

  if (mode === 'light') {
    return {
      ...colors,
      mode: 'light',
      text: {
        primary: 'rgba(0, 0, 0, 0.87)',
        secondary: 'rgba(0, 0, 0, 0.6)',
        disabled: 'rgba(0, 0, 0, 0.38)',
      },
      background: {
        paper: '#ffffff',
        default: '#fff',
      },
      action: {
        active: 'rgba(0, 0, 0, 0.54)',
        hover: 'rgba(0, 0, 0, 0.04)',
        selected: 'rgba(0, 0, 0, 0.08)',
        disabled: 'rgba(0, 0, 0, 0.26)',
        disabledBackground: 'rgba(0, 0, 0, 0.12)',
        focus: 'rgba(0, 0, 0, 0.12)',
      },
      divider: 'rgba(0, 0, 0, 0.12)',
    } as Omit<Palette, 'augmentColor'>
  }

  // Dark mode
  return {
    ...colors,
    mode: 'dark',
    text: {
      primary: '#ffffff',
      secondary: 'rgba(255, 255, 255, 0.7)',
      disabled: 'rgba(255, 255, 255, 0.5)',
    },
    background: {
      paper: '#1e1e1e',
      default: '#121212',
    },
    action: {
      active: '#ffffff',
      hover: 'rgba(255, 255, 255, 0.08)',
      selected: 'rgba(255, 255, 255, 0.16)',
      disabled: 'rgba(255, 255, 255, 0.3)',
      disabledBackground: 'rgba(255, 255, 255, 0.12)',
      focus: 'rgba(255, 255, 255, 0.12)',
    },
    divider: 'rgba(255, 255, 255, 0.12)',
  } as Omit<Palette, 'augmentColor'>
}
