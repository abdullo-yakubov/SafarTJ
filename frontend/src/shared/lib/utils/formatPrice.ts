const STATIC_RATES: Record<string, number> = { TJS: 1, USD: 0.092, EUR: 0.085 };

export function formatPrice(amount: number, currency = 'TJS', displayCurrency = 'TJS'): string {
  const rate = (STATIC_RATES[displayCurrency] || 1) / (STATIC_RATES[currency] || 1);
  const converted = amount * rate;

  const symbols: Record<string, string> = { TJS: 'сом.', USD: '$', EUR: '€' };
  const symbol = symbols[displayCurrency] || displayCurrency;

  if (displayCurrency === 'TJS') {
    return `${Math.round(converted).toLocaleString('ru-RU')} ${symbol}`;
  }
  return `${symbol}${converted.toFixed(2)}`;
}

export function formatPriceShort(amount: number, currency = 'TJS'): string {
  // Let's format price short nicely
  return `${Math.round(amount).toLocaleString('ru-RU')} сом.`;
}
