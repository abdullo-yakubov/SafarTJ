import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import ru from '../../locales/ru.json';
import en from '../../locales/en.json';
import tj from '../../locales/tj.json';

i18n.use(initReactI18next).init({
  resources: {
    ru: { translation: ru },
    en: { translation: en },
    tj: { translation: tj },
  },
  lng: localStorage.getItem('safartj_lang') || 'ru',
  fallbackLng: 'en',
  interpolation: { escapeValue: false },
});

export default i18n;
