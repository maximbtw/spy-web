import {createI18n} from 'vue-i18n'

import en from '../locales/en'
import ru from '../locales/ru'

const STORAGE_KEY = 'locale'

function detectLocale(): 'en' | 'ru' {
  const saved = localStorage.getItem(STORAGE_KEY) as 'en' | 'ru' | null
  if (saved === 'en' || saved === 'ru') return saved
  try {
    const langs: string[] = ([] as string[])
      .concat((navigator as any)?.languages ?? [])
      .concat((navigator as any)?.language ?? [])
      .filter(Boolean)
      .map((l) => String(l).toLowerCase())

    if (langs.some((l) => l.startsWith('ru'))) return 'ru'
  } catch {
  }
  return 'en'
}

export const i18n = createI18n({
  legacy: false,
  globalInjection: true,
  locale: detectLocale(),
  fallbackLocale: 'en',
  messages: {
    en,
    ru,
  },
})

export function setLocale(locale: 'en' | 'ru') {
  i18n.global.locale.value = locale
  localStorage.setItem(STORAGE_KEY, locale)
}

export default i18n
