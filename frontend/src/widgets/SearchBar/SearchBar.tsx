import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { DateRangePicker } from '../../shared/ui/DateRangePicker';
import { GuestCounter } from '../../shared/ui/GuestCounter';
import { Button } from '../../shared/ui/Button';
import { Search, MapPin } from 'lucide-react';

const REGIONS = [
  { value: '1', label: 'Душанбе' },
  { value: '2', label: 'ГБАО' },
  { value: '3', label: 'Согдийская область' },
  { value: '4', label: 'Хатлон' },
  { value: '5', label: 'РРП' },
];

interface SearchBarProps {
  className?: string;
}

export const SearchBar: React.FC<SearchBarProps> = ({ className = '' }) => {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [region, setRegion] = useState('');
  const [checkIn, setCheckIn] = useState('');
  const [checkOut, setCheckOut] = useState('');
  const [guests, setGuests] = useState(1);

  const handleSearch = () => {
    const params = new URLSearchParams();
    if (region) params.set('region', region);
    if (checkIn) params.set('checkIn', checkIn);
    if (checkOut) params.set('checkOut', checkOut);
    params.set('guests', String(guests));
    navigate(`/search?${params.toString()}`);
  };

  return (
    <div className={`rounded-[28px] bg-white/70 backdrop-blur-md p-6 shadow-premium border border-white/50 w-full ${className}`}>
      <div className="flex flex-col gap-4 lg:flex-row lg:items-end">
        {/* Region selection */}
        <div className="flex-1 flex flex-col gap-1.5">
          <label className="text-xs font-bold text-gray-500 uppercase tracking-wider flex items-center gap-1.5">
            <MapPin size={12} className="text-gray-400" />
            {t('home.search_placeholder_region')}
          </label>
          <div className="relative">
            <select
              value={region}
              onChange={(e) => setRegion(e.target.value)}
              className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-2.5 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all font-semibold text-gray-700 appearance-none cursor-pointer"
            >
              <option value="" className="font-semibold text-gray-500">{t('home.search_placeholder_region')}</option>
              {REGIONS.map((r) => (
                <option key={r.value} value={r.value} className="font-semibold text-gray-700">{r.label}</option>
              ))}
            </select>
            <div className="pointer-events-none absolute inset-y-0 right-0 flex items-center px-4 text-gray-400">
              <svg className="fill-current h-4 w-4" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20">
                <path d="M9.293 12.95l.707.707L15.657 8l-1.414-1.414L10 10.828 5.757 6.586 4.343 8z" />
              </svg>
            </div>
          </div>
        </div>

        {/* Check in / Check out dates */}
        <div className="flex-[2]">
          <DateRangePicker
            checkIn={checkIn}
            checkOut={checkOut}
            onCheckInChange={setCheckIn}
            onCheckOutChange={setCheckOut}
            labelIn={t('property.checkin')}
            labelOut={t('property.checkout')}
          />
        </div>

        {/* Guest counter */}
        <div className="w-full lg:w-44">
          <GuestCounter value={guests} onChange={setGuests} label={t('home.search_placeholder_guests')} />
        </div>

        {/* Action Button */}
        <Button onClick={handleSearch} size="lg" className="w-full lg:w-auto h-[46px] rounded-2xl flex items-center justify-center gap-2">
          <Search size={16} strokeWidth={2.5} />
          <span>{t('home.search_button')}</span>
        </Button>
      </div>
    </div>
  );
};

export default SearchBar;
