import { useTranslation } from 'react-i18next';
import useSettingStore from '../../app/store/useSettingStore';

export interface Language {
  code: string;
  name: string;
  flag: string;
}

export const SUPPORTED_LANGUAGES: Language[] = [
  {
    code: 'vi-VN',
    name: 'Tiếng Việt',
    flag: '🇻🇳',
  },
  {
    code: 'en-US',
    name: 'English',
    flag: '🇺🇸',
  },
  {
    code: 'ja-JP',
    name: '日本語',
    flag: '🇯🇵',
  },
];

export function useLanguage() {
  const { i18n } = useTranslation();
  const { language, setLanguage } = useSettingStore();

  const changeLanguage = async (languageCode: string) => {
    try {
      await i18n.changeLanguage(languageCode);
      setLanguage(languageCode);
    } catch (error) {
      console.error('Error changing language:', error);
      throw error;
    }
  };

  const getCurrentLanguage = () => {
    return SUPPORTED_LANGUAGES.find(lang => lang.code === language) || SUPPORTED_LANGUAGES[0];
  };

  return {
    language,
    supportedLanguages: SUPPORTED_LANGUAGES,
    currentLanguage: getCurrentLanguage(),
    changeLanguage,
  };
}

export default useLanguage;
