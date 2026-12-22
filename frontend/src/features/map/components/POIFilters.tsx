import React from 'react';
import { useTranslation } from 'react-i18next';

const POI_TYPES = ['Attraction', 'GasStation', 'Toilet', 'BorderPost', 'Medical', 'CellSignal', 'Viewpoint'];

interface POIFiltersProps {
  activeTypes: string[];
  onChange: (types: string[]) => void;
}

export const POIFilters: React.FC<POIFiltersProps> = ({ activeTypes, onChange }) => {
  const { t } = useTranslation();

  const toggle = (type: string) => {
    if (activeTypes.includes(type)) {
      onChange(activeTypes.filter((t) => t !== type));
    } else {
      onChange([...activeTypes, type]);
    }
  };

  return (
    <div>
      <h3 className="mb-3 text-xs font-bold text-gray-400 uppercase tracking-widest">{t('map.layers')}</h3>
      <div className="flex flex-col gap-2.5">
        {POI_TYPES.map((type) => {
          const isChecked = activeTypes.includes(type);
          return (
            <label key={type} className="flex cursor-pointer items-center gap-2.5 group">
              <input
                type="checkbox"
                checked={isChecked}
                onChange={() => toggle(type)}
                className="h-4 w-4 rounded-sm border-gray-300 text-primary-600 focus:ring-primary-500 cursor-pointer"
              />
              <span className="text-xs font-bold text-gray-600 group-hover:text-gray-900 transition-colors">
                {t(`map.poi_${type}`)}
              </span>
            </label>
          );
        })}
      </div>
    </div>
  );
};

export default POIFilters;
