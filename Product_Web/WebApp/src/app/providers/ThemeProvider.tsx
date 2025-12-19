import { ReactNode } from 'react'
import {
  ThemeProvider as MuiThemeProvider,
  CssBaseline,
  StyledEngineProvider,
  createTheme,
  Direction,
  Theme,
  ThemeOptions,
} from '@mui/material'
import useSettingStore from '../store/useSettingStore'
// import {
//   useAppTheme,
//   DEFAULT_COLORS,
//   type FontFamily,
// } from '../../shared/lib/theme'
import PaletteTheme from '@/shared/lib/theme/palette copy'
import Typography from '@/shared/lib/theme/typography copy'

interface ThemeProviderProps {
  children: ReactNode
}

export function ThemeProvider({ children }: ThemeProviderProps) {
  // const { mode, primaryColor, fontFamily } = useSettingStore()

  // // Create theme with current settings
  // const theme = useAppTheme({
  //   mode: mode || 'light',
  //   primaryColor: primaryColor || DEFAULT_COLORS.primary,
  //   fontFamily: (fontFamily as FontFamily) || 'Roboto',
  //   direction: 'ltr',
  // })
  // State cho các tùy chỉnh
  const { primaryColor, mode } = useSettingStore()
  const [fontFamily] = useState<string>('Roboto')
  const [toolbarHeight] = useState<number>(60)

  // Tạo theme với các giá trị đã chọn
  const themePalette = useMemo(() => {
    const systemMode = window.matchMedia('(prefers-color-scheme: dark)').matches
      ? 'dark'
      : 'light'
    const selectedMode = mode === 'system' ? systemMode : mode
    return PaletteTheme(selectedMode, primaryColor)
  }, [primaryColor, mode])
  const themeTypography = Typography(fontFamily)

  const themeOptions = useMemo((): ThemeOptions => {
    return {
      breakpoints: {
        values: {
          xs: 0,
          sm: 768,
          md: 1024,
          lg: 1266,
          xl: 1440,
        },
      },
      direction: 'ltr' as Direction,
      mixins: {
        toolbar: {
          minHeight: toolbarHeight,
          paddingTop: 8,
          paddingBottom: 8,
        },
      },
      palette: themePalette,
      typography: themeTypography,
      components: {
        MuiPaper: {
          styleOverrides: {
            root: {
              '--Paper-overlay': 'none !important',
            },
          },
        },
        MuiInputBase: {
          styleOverrides: {
            root: {
              '&.Mui-disabled': {
                backgroundColor: themePalette.action.disabledBackground,
                color: themePalette.action.disabled,
              },
            },
          },
        },
        MuiButton: {
          styleOverrides: {
            root: {
              textTransform: 'none',
              borderRadius: '2px',
              fontWeight: 500,
            },
            startIcon: {
              marginRight: '4px',
              marginTop: '-2px',
            },
            sizeSmall: {
              fontSize: '0.85rem',
              padding: '4px 12px',
              minHeight: '2rem',
              paddingInline: '0.8rem',
              '& .MuiButton-startIcon>*:nth-of-type(1)': {
                fontSize: '1.2rem',
              },
            },
            sizeMedium: {
              fontSize: '0.875rem',
              padding: '6px 16px',
              minHeight: '2.25rem',
              paddingInline: '1rem',
              '& .MuiButton-startIcon': {
                fontSize: '1.25rem',
              },
            },
            sizeLarge: {
              fontSize: '1rem',
              paddingInline: '1.5rem',
              padding: '8px 24px',
              '& .MuiButton-startIcon': {
                fontSize: '1.5rem',
              },
            },
          },
        },
        MuiAutocomplete: {
          styleOverrides: {
            listbox: {
              '& .MuiAutocomplete-option.Mui-focused': {
                backgroundColor: themePalette.primary.light, // Màu nền khi focus
                color: themePalette.primary.main,
              },
            }, // Màu chữ khi focus
            root: {
              '&.MuiAutocomplete-sizeSmall': {
                fontSize: '8px', // Font size cho size="small"
              },
              '&.MuiAutocomplete-sizeMedium': {
                fontSize: '14px', // Font size cho size="medium"
              },
            },
            popupIndicator: {
              color: themePalette.grey[600],
            },
          },
        },
        MuiSelect: {
          styleOverrides: {
            icon: {
              color: themePalette.grey[600],
            },
          },
        },
      },
    }
  }, [themePalette, themeTypography, toolbarHeight])

  const themes: Theme = createTheme(themeOptions as ThemeOptions)
  return (
    <StyledEngineProvider injectFirst>
      <MuiThemeProvider theme={themes}>
        <CssBaseline enableColorScheme />
        {children}
      </MuiThemeProvider>
    </StyledEngineProvider>
  )
}
