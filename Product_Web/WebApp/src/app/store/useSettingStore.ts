import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { type FontFamily } from '../../shared/lib/theme';

// Định nghĩa kiểu ThemeMode
export type ThemeMode = 'light' | 'dark' | 'system';

// Định nghĩa interface cho trạng thái
export interface SettingState {
  mode: ThemeMode;
  primaryColor: string;
  fontFamily: FontFamily;
  drawerOpen: boolean;
  layout: 'vertical' | 'collapsed';
  language: string;
  compactMode: boolean;
  toggleTheme: (mode: ThemeMode) => void;
  toggleLayout: (open: boolean) => void;
  setPrimaryColor: (color: string) => void;
  setFontFamily: (font: FontFamily) => void;
  setLanguage: (language: string) => void;
  setCompactMode: (compact: boolean) => void;
}

const useSettingStore = create(
  persist<SettingState>(
    (set) => ({
      mode: 'light',
      primaryColor: '#17917a',
      fontFamily: 'Roboto',
      drawerOpen: true,
      layout: 'vertical',
      language: 'vi-VN',
      compactMode: false,
      toggleTheme: (mode: ThemeMode) => set({ mode }),
      toggleLayout: (open: boolean) => set({ drawerOpen: open }),
      setPrimaryColor: (color: string) => set({ primaryColor: color }),
      setFontFamily: (font: FontFamily) => set({ fontFamily: font }),
      setLanguage: (language: string) => set({ language }),
      setCompactMode: (compact: boolean) => set({ compactMode: compact }),
    }),
    {
      name: 'settings',
    },
  ),
);

export default useSettingStore;
