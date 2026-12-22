export function formatDate(dateStr: string | undefined, lang = 'ru'): string {
  if (!dateStr) return '';
  const localeMap: Record<string, string> = { ru: 'ru-RU', en: 'en-US', tj: 'ru-RU' };
  const locale = localeMap[lang] || 'ru-RU';
  return new Date(dateStr).toLocaleDateString(locale, { day: 'numeric', month: 'long', year: 'numeric' });
}

export function formatDateShort(dateStr: string | undefined, lang = 'ru'): string {
  if (!dateStr) return '';
  const localeMap: Record<string, string> = { ru: 'ru-RU', en: 'en-US', tj: 'ru-RU' };
  const locale = localeMap[lang] || 'ru-RU';
  return new Date(dateStr).toLocaleDateString(locale, { day: 'numeric', month: 'short' });
}

export function toISODate(date: Date | string | undefined): string {
  if (!date) return '';
  const d = new Date(date);
  return d.toISOString().split('T')[0];
}

export function diffDays(dateFrom: string | undefined, dateTo: string | undefined): number {
  if (!dateFrom || !dateTo) return 0;
  const d1 = new Date(dateFrom).getTime();
  const d2 = new Date(dateTo).getTime();
  return Math.round((d2 - d1) / (1000 * 60 * 60 * 24));
}

export function todayISO(): string {
  return toISODate(new Date());
}
