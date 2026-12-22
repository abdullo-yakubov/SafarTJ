import React from 'react';
import { Minus, Plus } from 'lucide-react';

interface GuestCounterProps {
  value: number;
  onChange: (val: number) => void;
  min?: number;
  max?: number;
  label?: string;
}

export const GuestCounter: React.FC<GuestCounterProps> = ({
  value = 1,
  onChange,
  min = 1,
  max = 20,
  label = 'Гости',
}) => {
  return (
    <div className="flex flex-col gap-1.5 w-full">
      <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{label}</label>
      <div className="flex items-center justify-between rounded-2xl border border-gray-200 bg-gray-50/30 px-4 py-2.5">
        <button
          type="button"
          onClick={() => onChange(Math.max(min, value - 1))}
          disabled={value <= min}
          className="flex h-6 w-6 items-center justify-center rounded-full border border-gray-200 text-gray-500 hover:bg-gray-100 hover:text-gray-800 disabled:opacity-30 disabled:hover:bg-transparent transition-all cursor-pointer"
          aria-label="Уменьшить"
        >
          <Minus size={12} strokeWidth={2.5} />
        </button>
        <span className="text-sm font-bold text-gray-800 min-w-[2ch] text-center" aria-live="polite">
          {value}
        </span>
        <button
          type="button"
          onClick={() => onChange(Math.min(max, value + 1))}
          disabled={value >= max}
          className="flex h-6 w-6 items-center justify-center rounded-full border border-gray-200 text-gray-500 hover:bg-gray-100 hover:text-gray-800 disabled:opacity-30 disabled:hover:bg-transparent transition-all cursor-pointer"
          aria-label="Увеличить"
        >
          <Plus size={12} strokeWidth={2.5} />
        </button>
      </div>
    </div>
  );
};

export default GuestCounter;
