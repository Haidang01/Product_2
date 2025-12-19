// ==============================|| DEFAULT THEME - TYPOGRAPHY ||============================== //

import { Palette } from '@mui/material';
import { TypographyOptions } from '@mui/material/styles/createTypography';

export default function Typography(fontFamily: string): TypographyOptions | ((palette: Palette) => TypographyOptions) {
  return {
    htmlFontSize: 16,
    fontFamily,
    fontWeightLight: 300,
    fontWeightRegular: 400,
    fontWeightMedium: 500,
    fontWeightBold: 600,
    h1: {
      fontWeight: 600,
      fontSize: '2.375rem', // 38px
      lineHeight: 1.21,
      '@media (max-width:600px)': {
        // Mobile-first: giảm kích thước cho h1
        fontSize: '1.875rem', // 30px
      },
    },
    h2: {
      fontWeight: 600,
      fontSize: '1.875rem', // 30px
      lineHeight: 1.27,
      '@media (max-width:600px)': {
        fontSize: '1.625rem', // 26px
      },
    },
    h3: {
      fontWeight: 600,
      fontSize: '1.5rem', // 24px
      lineHeight: 1.33,
      '@media (max-width:600px)': {
        fontSize: '1.375rem', // 22px
      },
    },
    h4: {
      fontWeight: 600,
      fontSize: '1.25rem', // 20px
      lineHeight: 1.4,
      '@media (max-width:600px)': {
        fontSize: '1.125rem', // 18px
      },
    },
    h5: {
      fontWeight: 600,
      fontSize: '1rem', // 16px
      lineHeight: 1.5,
      '@media (max-width:600px)': {
        fontSize: '0.875rem', // 14px
      },
    },
    h6: {
      fontWeight: 400,
      fontSize: '0.875rem', // 14px
      lineHeight: 1.57,
      '@media (max-width:600px)': {
        fontSize: '0.75rem', // 12px
      },
    },
    caption: {
      fontWeight: 400,
      fontSize: '0.75rem', // 12px
      lineHeight: 1.66,
    },
    body1: {
      fontSize: '0.875rem', // 14px
      lineHeight: 1.57,
      '@media (max-width:600px)': {
        fontSize: '0.75rem', // 12px
      },
    },
    body2: {
      fontSize: '0.75rem', // 12px
      lineHeight: 1.66,
    },
    subtitle1: {
      fontSize: '0.875rem', // 14px
      fontWeight: 600,
      lineHeight: 1.57,
    },
    subtitle2: {
      fontSize: '0.75rem', // 12px
      fontWeight: 500,
      lineHeight: 1.66,
    },
    overline: {
      lineHeight: 1.66,
      textTransform: 'uppercase', // Thêm text-transform cho overline
    },
    button: {
      textTransform: 'capitalize',
      fontWeight: 500, // Thêm font-weight cho button
      fontSize: '0.875rem', // 14px
    },
  };
}
