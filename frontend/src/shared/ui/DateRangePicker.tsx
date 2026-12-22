import React from 'react';
import { todayISO } from '../lib/utils/formatDate';

interface DateRangePickerProps {
  checkIn: string;
  checkOut: string;
  onCheckInChange: (val: string) => void;
  onCheckOutChange: (val: string) => void;
  labelIn?: string;
  labelOut?: string;
  className?: string;
}

export const DateRangePicker: React.FC<DateRangePickerProps> = ({
  checkIn,
  checkOut,
  onCheckInChange,
  onCheckOutChange,
  labelIn = 'Заезд',
  labelOut = 'Выезд',
  className = '',
}) => {
  const today = todayISO();

  return (
    <div className={`flex gap-3 ${className}`}>
      <div className="flex flex-1 flex-col gap-1.5">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{labelIn}</label>
        <input
          type="date"
          value={checkIn || ''}
          min={today}
          onChange={(e) => onCheckInChange(e.target.value)}
          className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-2.5 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all font-medium text-gray-700"
        />
      </div>
      <div className="flex flex-1 flex-col gap-1.5">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{labelOut}</label>
        <input
          type="date"
          value={checkOut || ''}
          min={checkIn || today}
          onChange={(e) => onCheckOutChange(e.target.value)}
          className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-2.5 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all font-medium text-gray-700"
        />
      </div>
    </div>
  );
};

export default DateRangePicker;
