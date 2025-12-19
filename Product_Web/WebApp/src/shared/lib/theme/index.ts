import { createTheme, Direction } from '@mui/material/styles'
import { useMemo } from 'react'
import createPalette from './palette'
import createTypography from './typography'
import createComponents from './components'
import {
  BREAKPOINTS,
  TRANSITIONS,
  DEFAULT_COLORS,
  type PrimaryColor,
  type FontFamily,
  type ThemeMode,
} from './constants'

// ==============================|| THEME CONFIGURATION ||============================== //

interface ThemeConfig {
  mode: ThemeMode
  primaryColor: string
  fontFamily: FontFamily
  direction: Direction
}

// Create theme function
export function createAppTheme(config: ThemeConfig) {
  const { mode, primaryColor, fontFamily, direction } = config

  // Determine actual mode (handle system preference)
  const actualMode =
    mode === 'system'
      ? window.matchMedia('(prefers-color-scheme: dark)').matches
        ? 'dark'
        : 'light'
      : mode

  // Create base theme first
  const baseTheme = createTheme({
    direction,
    breakpoints: {
      values: BREAKPOINTS,
    },
    palette: createPalette(actualMode, primaryColor),
    typography: createTypography(fontFamily),
    shape: {
      borderRadius: 8,
    },
    spacing: 8,
    transitions: {
      duration: TRANSITIONS.duration,
      easing: TRANSITIONS.easing,
    },
    zIndex: {
      appBar: 1200,
      drawer: 1100,
    },
  })

  // Create final theme with component overrides
  const theme = createTheme({
    ...baseTheme,
    components: createComponents(baseTheme),
  })

  return theme
}

// Hook for creating theme with memoization and system theme support
export function useAppTheme(config: ThemeConfig) {
  // Get system theme preference
  const systemTheme = useMemo(() => {
    if (typeof window === 'undefined') return 'light'
    return window.matchMedia('(prefers-color-scheme: dark)').matches
      ? 'dark'
      : 'light'
  }, [])

  // Determine actual mode
  const actualMode = config.mode === 'system' ? systemTheme : config.mode

  return useMemo(() => {
    const themeConfig = {
      ...config,
      mode: actualMode,
    }
    return createAppTheme(themeConfig)
  }, [actualMode, config.primaryColor, config.fontFamily, config.direction])
}

// Default theme configurations
export const defaultLightTheme = createAppTheme({
  mode: 'light',
  primaryColor: DEFAULT_COLORS.primary,
  fontFamily: 'Roboto',
  direction: 'ltr',
})

export const defaultDarkTheme = createAppTheme({
  mode: 'dark',
  primaryColor: DEFAULT_COLORS.primary,
  fontFamily: 'Roboto',
  direction: 'ltr',
})

// Legacy exports for backward compatibility
export const lightTheme = defaultLightTheme
export const darkTheme = defaultDarkTheme

// Re-export types and constants
export type { ThemeMode, PrimaryColor, FontFamily }
export {
  PRIMARY_COLORS,
  FONT_FAMILIES,
  DEFAULT_COLORS,
  BREAKPOINTS,
} from './constants'
export { default as createPalette } from './palette'
export { default as createTypography } from './typography'
export { default as createComponents } from './components'

// Theme utilities
export const themeUtils = {
  /**
   * Get contrast text color based on background
   */
  getContrastText: (backgroundColor: string): string => {
    // Simple contrast calculation
    const hex = backgroundColor.replace('#', '')
    const r = parseInt(hex.substr(0, 2), 16)
    const g = parseInt(hex.substr(2, 2), 16)
    const b = parseInt(hex.substr(4, 2), 16)
    const brightness = (r * 299 + g * 587 + b * 114) / 1000
    return brightness > 128 ? '#000000' : '#ffffff'
  },

  /**
   * Convert hex to rgba
   */
  hexToRgba: (hex: string, alpha: number = 1): string => {
    const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex)
    if (!result || !result[1] || !result[2] || !result[3]) return hex

    const r = parseInt(result[1], 16)
    const g = parseInt(result[2], 16)
    const b = parseInt(result[3], 16)

    return `rgba(${r}, ${g}, ${b}, ${alpha})`
  },

  /**
   * Darken a color
   */
  darken: (hex: string, factor: number = 0.2): string => {
    const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex)
    if (!result || !result[1] || !result[2] || !result[3]) return hex

    const r = Math.floor(parseInt(result[1], 16) * (1 - factor))
    const g = Math.floor(parseInt(result[2], 16) * (1 - factor))
    const b = Math.floor(parseInt(result[3], 16) * (1 - factor))

    return `#${r.toString(16).padStart(2, '0')}${g.toString(16).padStart(2, '0')}${b.toString(16).padStart(2, '0')}`
  },

  /**
   * Lighten a color
   */
  lighten: (hex: string, factor: number = 0.2): string => {
    const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex)
    if (!result || !result[1] || !result[2] || !result[3]) return hex

    const r = Math.min(255, Math.floor(parseInt(result[1], 16) * (1 + factor)))
    const g = Math.min(255, Math.floor(parseInt(result[2], 16) * (1 + factor)))
    const b = Math.min(255, Math.floor(parseInt(result[3], 16) * (1 + factor)))

    return `#${r.toString(16).padStart(2, '0')}${g.toString(16).padStart(2, '0')}${b.toString(16).padStart(2, '0')}`
  },
}
