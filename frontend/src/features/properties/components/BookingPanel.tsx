import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { DateRangePicker } from '../../../shared/ui/DateRangePicker';
import { GuestCounter } from '../../../shared/ui/GuestCounter';
import { Button } from '../../../shared/ui/Button';
import { formatPriceShort } from '../../../shared/lib/utils/formatPrice';
import { diffDays } from '../../../shared/lib/utils/formatDate';
import { Property } from '../../../shared/api/types';
import { CalendarDays } from 'lucide-react';

interface BookingPanelProps {
  property: Property;
}

export const BookingPanel: React.FC<BookingPanelProps> = ({ property }) => {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [checkIn, setCheckIn] = useState('');
  const [checkOut, setCheckOut] = useState('');
  const [guests, setGuests] = useState(1);

  const nights = checkIn && checkOut ? diffDays(checkIn, checkOut) : 0;
  const priceBase = property?.pricePerNight || 0;
  const subtotal = nights * priceBase;
  const serviceFee = Math.round(subtotal * 0.1);
  const total = subtotal + serviceFee;

  const handleBook = () => {
    const params = new URLSearchParams({ checkIn, checkOut, guests: String(guests) });
    navigate(`/booking/${property.id}?${params.toString()}`);
  };

  return (
    <div className="rounded-[28px] border border-gray-150 bg-white/70 backdrop-blur-md p-6 shadow-premium">
      <div className="mb-5 border-b border-gray-100 pb-4">
        <span className="text-2xl font-black text-gray-900">{formatPriceShort(priceBase)}</span>
        <span className="text-sm font-bold text-gray-400"> / {t('property.per_night')}</span>
      </div>

      <div className="mb-5 flex flex-col gap-4">
        <DateRangePicker
          checkIn={checkIn}
          checkOut={checkOut}
          onCheckInChange={setCheckIn}
          onCheckOutChange={setCheckOut}
          labelIn={t('property.checkin')}
          labelOut={t('property.checkout')}
        />
        <GuestCounter value={guests} onChange={setGuests} max={property?.capacity || 20} label={t('property.guests')} />
      </div>

      {nights > 0 ? (
        <div className="mb-5 flex flex-col gap-3 border-t border-gray-100 pt-4 text-sm font-semibold">
          <div className="flex justify-between text-gray-500">
            <span>{formatPriceShort(priceBase)} × {nights} ночей</span>
            <span className="text-gray-800">{formatPriceShort(subtotal)}</span>
          </div>
          <div className="flex justify-between text-gray-400">
            <span>{t('property.service_fee')} (10%)</span>
            <span className="text-gray-800">{formatPriceShort(serviceFee)}</span>
          </div>
          <div className="flex justify-between border-t border-gray-100 pt-3 font-extrabold text-base">
            <span className="text-gray-800">{t('property.total')}</span>
            <span className="text-primary-600">{formatPriceShort(total)}</span>
          </div>
        </div>
      ) : (
        <div className="mb-5 flex flex-col items-center justify-center py-4 bg-gray-50/50 rounded-2xl border border-dashed border-gray-250/30 gap-1.5">
          <CalendarDays size={18} className="text-gray-400" />
          <span className="text-xs font-semibold text-gray-400">Укажите даты заезда и выезда</span>
        </div>
      )}

      <Button
        className="w-full h-12 rounded-2xl font-bold"
        disabled={!checkIn || !checkOut || nights <= 0}
        onClick={handleBook}
      >
        Забронировать
      </Button>
    </div>
  );
};

export default BookingPanel;
