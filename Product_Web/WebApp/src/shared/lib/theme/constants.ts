// ==============================|| THEME CONSTANTS ||============================== //

// Default theme colors
export const DEFAULT_COLORS = {
  primary: '#17917a', // Updated to match WebApp primary color
  secondary: '#f50057',
  success: '#4caf50',
  warning: '#ff9800',
  error: '#f44336',
  info: '#2196f3',
} as const;

// Available primary colors for theme customization
export const PRIMARY_COLORS = [
  '#1976d2', // Blue
  '#9c27b0', // Purple
  '#f44336', // Red
  '#ff9800', // Orange
  '#4caf50', // Green
  '#00bcd4', // Cyan
  '#795548', // Brown
  '#607d8b', // Blue Grey
  '#e91e63', // Pink
  '#3f51b5', // Indigo
] as const;

// Font families
export const FONT_FAMILIES = [
  'Roboto',
  'Inter',
  'Poppins',
  'Open Sans',
  'Lato',
  'Montserrat',
] as const;

// Breakpoints
export const BREAKPOINTS = {
  xs: 0,
  sm: 768,
  md: 1024,
  lg: 1266,
  xl: 1440,
} as const;

// Layout constants
export const LAYOUT = {
  SIDEBAR_WIDTH: 280,
  SIDEBAR_WIDTH_COLLAPSED: 60,
  HEADER_HEIGHT: 60,
  FOOTER_HEIGHT: 48,
} as const;

// Animation durations
export const TRANSITIONS = {
  duration: {
    shortest: 150,
    shorter: 200,
    short: 250,
    standard: 300,
    complex: 375,
    enteringScreen: 225,
    leavingScreen: 195,
  },
  easing: {
    easeInOut: 'cubic-bezier(0.4, 0, 0.2, 1)',
    easeOut: 'cubic-bezier(0.0, 0, 0.2, 1)',
    easeIn: 'cubic-bezier(0.4, 0, 1, 1)',
    sharp: 'cubic-bezier(0.4, 0, 0.6, 1)',
  },
} as const;

// Z-index values
export const Z_INDEX = {
  mobileStepper: 1000,
  fab: 1050,
  speedDial: 1050,
  appBar: 1100,
  drawer: 1200,
  modal: 1300,
  snackbar: 1400,
  tooltip: 1500,
} as const;

export type PrimaryColor = typeof PRIMARY_COLORS[number];
export type FontFamily = typeof FONT_FAMILIES[number];
export type ThemeMode = 'light' | 'dark' | 'system';
