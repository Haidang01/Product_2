import { Components, Theme } from '@mui/material/styles'

// ==============================|| COMPONENT OVERRIDES ||============================== //

export default function createComponents(theme: Theme): Components {
  return {
    // Paper Component
    MuiPaper: {
      styleOverrides: {
        root: {
          '--Paper-overlay': 'none !important',
          backgroundImage: 'none',
        },
        rounded: {
          borderRadius: 6,
        },
      },
    },

    // Card Component
    MuiCard: {
      styleOverrides: {
        root: {
          borderRadius: 8,
          boxShadow:
            theme.palette.mode === 'light'
              ? '0 2px 8px rgba(0,0,0,0.1)'
              : '0 2px 8px rgba(0,0,0,0.3)',
          border: `1px solid ${theme.palette.divider}`,
        },
      },
    },

    // InputBase Component
    MuiInputBase: {
      styleOverrides: {
        root: {
          '&.Mui-disabled': {
            backgroundColor: theme.palette.action.disabledBackground,
            color: theme.palette.action.disabled,
          },
        },
      },
    },

    // Select Component
    MuiSelect: {
      styleOverrides: {
        root: {
          borderRadius: 6,
          '& .MuiSelect-select': {
            padding: '10px 14px',
            fontSize: '14px',
            lineHeight: 1.5,
          },
        },
        icon: {
          color: theme.palette.grey[600],
          fontSize: '20px',
        },
        iconOpen: {
          color: theme.palette.primary.main,
        },
      },
    },

    // TextField Component
    MuiTextField: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-root': {
            borderRadius: 4,
            '& fieldset': {
              borderColor: theme.palette.divider,
            },
            '&:hover fieldset': {
              borderColor: theme.palette.primary.main,
            },
            '&.Mui-focused fieldset': {
              borderColor: theme.palette.primary.main,
              borderWidth: 2,
            },
          },
        },
      },
    },

    // Chip Component
    MuiChip: {
      styleOverrides: {
        root: {
          borderRadius: 6,
          fontWeight: 500,
        },
      },
    },

    // Dialog Component
    MuiDialog: {
      styleOverrides: {
        paper: {
          borderRadius: 16,
          boxShadow:
            theme.palette.mode === 'light'
              ? '0 8px 32px rgba(0,0,0,0.12)'
              : '0 8px 32px rgba(0,0,0,0.4)',
        },
      },
    },

    // Drawer Component
    MuiDrawer: {
      styleOverrides: {
        paper: {
          borderRadius: 0,
          border: 'none',
        },
      },
    },

    // AppBar Component
    MuiAppBar: {
      styleOverrides: {
        root: {
          boxShadow: 'none',
          borderBottom: `1px solid ${theme.palette.divider}`,
          backgroundColor: theme.palette.background.paper,
          color: theme.palette.text.primary,
        },
      },
    },

    // Toolbar Component
    MuiToolbar: {
      styleOverrides: {
        root: {
          minHeight: '60px !important',
          paddingTop: 8,
          paddingBottom: 8,
        },
      },
    },

    // List Components
    MuiListItemButton: {
      styleOverrides: {
        root: {
          borderRadius: 8,
          margin: '2px 8px',
          '&.Mui-selected': {
            backgroundColor: theme.palette.primary.main,
            color: theme.palette.primary.contrastText,
            '&:hover': {
              backgroundColor: theme.palette.primary.dark,
            },
            '& .MuiListItemIcon-root': {
              color: theme.palette.primary.contrastText,
            },
          },
          '&:hover': {
            backgroundColor: theme.palette.action.hover,
          },
        },
      },
    },

    // Table Components
    MuiTableHead: {
      styleOverrides: {
        root: {
          backgroundColor:
            theme.palette.mode === 'light'
              ? theme.palette.grey[50]
              : theme.palette.grey[900],
          '& .MuiTableCell-head': {
            fontWeight: 600,
            fontSize: '0.875rem',
            color: theme.palette.text.primary,
          },
        },
      },
    },

    MuiTableCell: {
      styleOverrides: {
        root: {
          borderBottom: `1px solid ${theme.palette.divider}`,
          padding: '12px 16px',
        },
      },
    },

    // Tab Components
    MuiTab: {
      styleOverrides: {
        root: {
          textTransform: 'none',
          fontWeight: 500,
          fontSize: '0.875rem',
          minHeight: 48,
        },
      },
    },

    // Menu Components
    MuiMenu: {
      styleOverrides: {
        paper: {
          borderRadius: 8,
          boxShadow:
            theme.palette.mode === 'light'
              ? '0 4px 16px rgba(0,0,0,0.1)'
              : '0 4px 16px rgba(0,0,0,0.3)',
          border: `1px solid ${theme.palette.divider}`,
        },
      },
    },

    MuiMenuItem: {
      styleOverrides: {
        root: {
          borderRadius: 4,
          margin: '2px 4px',
          '&:hover': {
            backgroundColor: theme.palette.action.hover,
          },
          '&.Mui-selected': {
            backgroundColor: theme.palette.primary.main,
            color: theme.palette.primary.contrastText,
            '&:hover': {
              backgroundColor: theme.palette.primary.dark,
            },
          },
        },
      },
    },

    // Button Component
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

    // Autocomplete Component
    MuiAutocomplete: {
      styleOverrides: {
        listbox: {
          '& .MuiAutocomplete-option.Mui-focused': {
            backgroundColor: theme.palette.primary.light, // Màu nền khi focus
            color: theme.palette.primary.main,
          },
        }, // Màu chữ khi focus
        root: {
          borderRadius: 2,
          '&.MuiAutocomplete-sizeSmall': {
            fontSize: '8px', // Font size cho size="small"
          },
          '&.MuiAutocomplete-sizeMedium': {
            fontSize: '14px', // Font size cho size="medium"
          },
        },
        popupIndicator: {
          color: theme.palette.grey[600],
        },
      },
    },
  }
}
