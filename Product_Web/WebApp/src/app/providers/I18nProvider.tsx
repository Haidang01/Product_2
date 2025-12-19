import { ReactNode, useEffect } from 'react';
import { I18nextProvider } from 'react-i18next';
import i18next from '../../shared/lib/i18n';
import useSettingStore from '../store/useSettingStore';

interface I18nProviderProps {
  children: ReactNode;
}

export function I18nProvider({ children }: I18nProviderProps) {
  const { language } = useSettingStore();

  useEffect(() => {
    // Sync i18n language with store
    if (language && i18next.language !== language) {
      i18next.changeLanguage(language);
    }
  }, [language]);

  return <I18nextProvider i18n={i18next}>{children}</I18nextProvider>;
}
