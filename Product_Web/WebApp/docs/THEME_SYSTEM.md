# Theme System Documentation

## Overview

WebReact sử dụng hệ thống theme tối ưu được chuyển từ WebApp với nhiều cải tiến và tính năng mới.

## Cấu trúc Theme

```
src/shared/lib/theme/
├── index.ts          # Main theme configuration
├── palette.ts        # Color palette definitions
├── typography.ts     # Typography settings
├── components.ts     # Component style overrides
└── constants.ts      # Theme constants and types
```

## Tính năng chính

### 1. Multi-mode Support
- **Light Mode**: Giao diện sáng
- **Dark Mode**: Giao diện tối
- **System Mode**: Tự động theo system preference

### 2. Customizable Primary Colors
```typescript
const PRIMARY_COLORS = [
  '#1976d2', // Blue (default)
  '#9c27b0', // Purple
  '#f44336', // Red
  '#ff9800', // Orange
  '#4caf50', // Green
  '#00bcd4', // Cyan
  '#795548', // Brown
  '#607d8b', // Blue Grey
  '#e91e63', // Pink
  '#3f51b5', // Indigo
];
```

### 3. Font Family Options
```typescript
const FONT_FAMILIES = [
  'Roboto',     // Default
  'Inter',
  'Poppins',
  'Open Sans',
  'Lato',
  'Montserrat',
];
```

### 4. Responsive Design
- Breakpoints tối ưu cho mobile-first
- Typography responsive
- Component spacing adaptive

## Usage

### Basic Usage

```tsx
import { ThemeProvider } from './app/providers/ThemeProvider';

function App() {
  return (
    <ThemeProvider>
      <YourApp />
    </ThemeProvider>
  );
}
```

### Theme Customization

```tsx
import { useSettingStore } from './app/store';

function MyComponent() {
  const { 
    mode, 
    setMode, 
    primaryColor, 
    setPrimaryColor,
    fontFamily,
    setFontFamily 
  } = useSettingStore();

  return (
    <div>
      <button onClick={() => setMode('dark')}>
        Switch to Dark Mode
      </button>
      <button onClick={() => setPrimaryColor('#f44336')}>
        Use Red Theme
      </button>
    </div>
  );
}
```

### Theme Customizer Component

```tsx
import { ThemeCustomizer } from './shared/components/theme';

function Layout() {
  return (
    <div>
      <YourContent />
      <ThemeCustomizer /> {/* Floating settings button */}
    </div>
  );
}
```

### Using Theme in Components

```tsx
import { useTheme } from '@mui/material/styles';

function MyComponent() {
  const theme = useTheme();
  
  return (
    <div style={{
      backgroundColor: theme.palette.primary.main,
      color: theme.palette.primary.contrastText,
      padding: theme.spacing(2),
      borderRadius: theme.shape.borderRadius,
    }}>
      Themed Component
    </div>
  );
}
```

### Custom Theme Hook

```tsx
import { useAppTheme } from './shared/lib/theme';

function CustomThemeProvider() {
  const theme = useAppTheme({
    mode: 'dark',
    primaryColor: '#9c27b0',
    fontFamily: 'Inter',
    direction: 'ltr',
  });

  return (
    <ThemeProvider theme={theme}>
      <YourApp />
    </ThemeProvider>
  );
}
```

## Advanced Features

### 1. System Theme Detection
Theme tự động detect system preference và update khi user thay đổi system theme.

### 2. Accessibility Support
- High contrast mode detection
- Reduced motion preference
- Color contrast optimization
- Focus indicators

### 3. Performance Optimization
- Memoized theme creation
- Efficient re-renders
- Lazy component loading

### 4. Theme Utilities
```tsx
import { themeUtils } from './shared/lib/theme';

// Get contrast text color
const textColor = themeUtils.getContrastText('#1976d2');

// Convert hex to rgba
const rgba = themeUtils.hexToRgba('#1976d2', 0.5);

// Darken/lighten colors
const darker = themeUtils.darken('#1976d2', 0.2);
const lighter = themeUtils.lighten('#1976d2', 0.2);
```

## Component Overrides

Theme system bao gồm style overrides cho tất cả MUI components:

- **Buttons**: Consistent sizing, no text transform
- **Cards**: Modern shadows và borders
- **Tables**: Enhanced headers và spacing
- **Forms**: Improved focus states
- **Navigation**: Active states và hover effects

## Migration từ WebApp

### Changes Made:
1. ✅ Modular theme structure
2. ✅ Enhanced TypeScript support
3. ✅ System theme detection
4. ✅ Theme customizer component
5. ✅ Performance optimizations
6. ✅ Accessibility improvements
7. ✅ Better component overrides

### Breaking Changes:
- Theme import path changed: `./themes` → `./shared/lib/theme`
- New store structure với `primaryColor` và `fontFamily`
- Enhanced ThemeProvider với StyledEngineProvider

## Best Practices

1. **Use Theme Hook**: Luôn sử dụng `useTheme()` để access theme values
2. **Consistent Spacing**: Sử dụng `theme.spacing()` cho consistent spacing
3. **Color Usage**: Sử dụng palette colors thay vì hardcode colors
4. **Responsive Design**: Sử dụng theme breakpoints cho responsive design
5. **Performance**: Memoize theme-dependent calculations

## Troubleshooting

### Common Issues:

1. **Theme not updating**: Ensure ThemeProvider wraps your app
2. **Colors not applying**: Check if component uses theme palette
3. **TypeScript errors**: Import types from theme module
4. **Performance issues**: Use memoization for theme-dependent calculations

### Debug Mode:
```tsx
// Add to development environment
console.log('Current theme:', theme);
console.log('Theme mode:', theme.palette.mode);
console.log('Primary color:', theme.palette.primary.main);
```

## Future Enhancements

- [ ] Theme presets (Material, Ant Design, etc.)
- [ ] Custom CSS variables support
- [ ] Theme animation transitions
- [ ] Advanced color palette generator
- [ ] Theme export/import functionality
