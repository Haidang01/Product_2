import i18next from 'i18next';
import { initReactI18next } from 'react-i18next';
import LanguageDetector from 'i18next-browser-languagedetector';

// Import translation files
import enCommon from './locales/en/common.json';
import viCommon from './locales/vi/common.json';
import jaCommon from './locales/ja/common.json';

import enSidebar from './locales/en/sidebar.json';
import viSidebar from './locales/vi/sidebar.json';
import jaSidebar from './locales/ja/sidebar.json';

export const defaultNS = 'common';

const RESOURCES = {
    'en-US': {
        common: enCommon,
        sidebar: enSidebar,
    },
    'vi-VN': {
        common: viCommon,
        sidebar: viSidebar,
    },
    'ja-JP': {
        common: jaCommon,
        sidebar: jaSidebar,
    },
};

const DETECTION_OPTIONS = {
    order: ["localStorage", "navigator"],
    caches: ["localStorage"],
};

i18next
    .use(LanguageDetector)
    .use(initReactI18next)
    .init({
        lng: localStorage.getItem('i18nextLng') || 'vi-VN',
        debug: import.meta.env.DEV,
        detection: DETECTION_OPTIONS,
        resources: RESOURCES,
        defaultNS,
        fallbackLng: {
            'vi': ['vi-VN'],
            'en': ['en-US'],
            'ja': ['ja-JP'],
            default: ['en-US']
        },
        load: 'currentOnly', // Chỉ tải mã ngôn ngữ đầy đủ
        interpolation: {
            escapeValue: false,  // Tắt escape HTML
        }
    });

export { i18next };
export default i18next;
