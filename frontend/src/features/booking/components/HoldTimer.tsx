import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { Clock } from 'lucide-react';
import { motion } from 'framer-motion';

interface HoldTimerProps {
  holdExpiresAt: string;
}

export const HoldTimer: React.FC<HoldTimerProps> = ({ holdExpiresAt }) => {
  const { t } = useTranslation();
  const [remaining, setRemaining] = useState(0);

  useEffect(() => {
    if (!holdExpiresAt) return;
    const calc = () => Math.max(0, Math.floor((new Date(holdExpiresAt).getTime() - Date.now()) / 1000));
    setRemaining(calc());
    const interval = setInterval(() => setRemaining(calc()), 1000);
    return () => clearInterval(interval);
  }, [holdExpiresAt]);

  if (!holdExpiresAt || remaining <= 0) return null;

  const minutes = Math.floor(remaining / 60);
  const seconds = remaining % 60;
  const isWarning = remaining < 120;

  return (
    <motion.div
      initial={{ opacity: 0, y: -10 }}
      animate={{ opacity: 1, y: 0 }}
      className={`flex items-center gap-2 rounded-2xl px-4 py-3 text-sm font-bold border ${
        isWarning
          ? 'bg-rose-50 border-rose-100 text-rose-700'
          : 'bg-amber-50 border-amber-100 text-amber-700'
      }`}
    >
      <Clock size={16} className={isWarning ? 'animate-pulse' : ''} />
      <span>
        {t('booking.hold_timer')} {String(minutes).padStart(2, '0')}:{String(seconds).padStart(2, '0')}
      </span>
      {isWarning && <span className="text-xs font-semibold pl-1">({t('booking.hold_warning')})</span>}
    </motion.div>
  );
};

export default HoldTimer;
