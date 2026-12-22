import React, { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Button } from '../../../shared/ui/Button';
import { Filter, X } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

const TYPES = ['GuestHouse', 'Hostel', 'Yurt', 'Hotel'];
const AMENITIES = [
  { code: 'wifi', label: 'Wi-Fi' },
  { code: 'hot_water', label: 'Горячая вода' },
  { code: 'parking', label: 'Парковка' },
  { code: 'meals', label: 'Питание' },
  { code: 'heating', label: 'Отопление' },
];

export interface FiltersState {
  region: string;
  type: string;
  priceMin: string;
  priceMax: string;
  amenities: string[];
  checkIn: string;
  checkOut: string;
  guests: string;
}

interface PropertyFiltersProps {
  filters: Partial<FiltersState>;
  onChange: (filters: Partial<FiltersState>) => void;
}

export const PropertyFilters: React.FC<PropertyFiltersProps> = ({ filters, onChange }) => {
  const { t } = useTranslation();
  const [isDrawerOpen, setDrawerOpen] = useState(false);

  const handleType = (type: string) => {
    const current = filters.type === type ? '' : type;
    onChange({ ...filters, type: current });
  };

  const handleAmenity = (code: string) => {
    const current = filters.amenities || [];
    const next = current.includes(code) ? current.filter((a) => a !== code) : [...current, code];
    onChange({ ...filters, amenities: next });
  };

  const content = (
    <div className="flex flex-col gap-6">
      {/* Types */}
      <div>
        <h3 className="mb-3 text-xs font-bold text-gray-400 uppercase tracking-widest">{t('search.type_filter')}</h3>
        <div className="flex flex-col gap-2.5">
          {TYPES.map((type) => (
            <label key={type} className="flex cursor-pointer items-center gap-2.5 group">
              <input
                type="checkbox"
                checked={filters.type === type}
                onChange={() => handleType(type)}
                className="h-4 w-4 rounded-sm border-gray-300 text-primary-600 focus:ring-primary-500 cursor-pointer"
              />
              <span className="text-sm font-semibold text-gray-650 group-hover:text-gray-900 transition-colors">{t(`property.type_${type}`)}</span>
            </label>
          ))}
        </div>
      </div>

      {/* Price Limit */}
      <div>
        <h3 className="mb-3 text-xs font-bold text-gray-400 uppercase tracking-widest">{t('search.price_filter')}</h3>
        <div className="flex items-center gap-2">
          <input
            type="number"
            placeholder="Мин"
            value={filters.priceMin || ''}
            onChange={(e) => onChange({ ...filters, priceMin: e.target.value })}
            className="w-full rounded-xl border border-gray-250 bg-gray-50/20 px-3 py-2 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all font-semibold text-gray-700"
          />
          <span className="text-gray-300">—</span>
          <input
            type="number"
            placeholder="Макс"
            value={filters.priceMax || ''}
            onChange={(e) => onChange({ ...filters, priceMax: e.target.value })}
            className="w-full rounded-xl border border-gray-250 bg-gray-50/20 px-3 py-2 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all font-semibold text-gray-700"
          />
        </div>
      </div>

      {/* Amenities */}
      <div>
        <h3 className="mb-3 text-xs font-bold text-gray-400 uppercase tracking-widest">{t('search.amenities_filter')}</h3>
        <div className="flex flex-col gap-2.5">
          {AMENITIES.map((a) => (
            <label key={a.code} className="flex cursor-pointer items-center gap-2.5 group">
              <input
                type="checkbox"
                checked={(filters.amenities || []).includes(a.code)}
                onChange={() => handleAmenity(a.code)}
                className="h-4 w-4 rounded-sm border-gray-300 text-primary-600 focus:ring-primary-500 cursor-pointer"
              />
              <span className="text-sm font-semibold text-gray-650 group-hover:text-gray-900 transition-colors">{a.label}</span>
            </label>
          ))}
        </div>
      </div>

      {/* Clear Filters */}
      <div className="flex gap-2 pt-2">
        <Button variant="outline" size="sm" onClick={() => onChange({})} className="flex-1 rounded-xl">
          Сбросить
        </Button>
        <Button size="sm" onClick={() => setDrawerOpen(false)} className="flex-1 md:hidden rounded-xl">
          Применить
        </Button>
      </div>
    </div>
  );

  return (
    <>
      {/* Mobile toggle */}
      <div className="md:hidden">
        <Button variant="outline" size="sm" onClick={() => setDrawerOpen(true)} className="flex items-center gap-2 rounded-xl">
          <Filter size={14} />
          <span>{t('search.show_filters')}</span>
        </Button>
        <AnimatePresence>
          {isDrawerOpen && (
            <div className="fixed inset-0 z-50 bg-black/35 backdrop-blur-sm" onClick={() => setDrawerOpen(false)}>
              <motion.div
                initial={{ y: '100%' }}
                animate={{ y: 0 }}
                exit={{ y: '100%' }}
                transition={{ type: 'spring', damping: 25, stiffness: 250 }}
                className="absolute bottom-0 left-0 right-0 max-h-[85vh] overflow-y-auto rounded-t-[32px] bg-white p-6 shadow-xl"
                onClick={(e) => e.stopPropagation()}
              >
                <div className="mb-5 flex items-center justify-between border-b border-gray-100 pb-3">
                  <h2 className="text-lg font-bold text-gray-800">{t('search.filters')}</h2>
                  <button onClick={() => setDrawerOpen(false)} className="p-1 rounded-full hover:bg-gray-50 text-gray-400">
                    <X size={18} />
                  </button>
                </div>
                {content}
              </motion.div>
            </div>
          )}
        </AnimatePresence>
      </div>

      {/* Desktop sidebar */}
      <div className="hidden md:block">{content}</div>
    </>
  );
};

export default PropertyFilters;
