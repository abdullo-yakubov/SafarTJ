import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { WifiOff } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

export const OfflineBanner: React.FC = () => {
  const { t } = useTranslation();
  const [isOffline, setIsOffline] = useState(!navigator.onLine);

  useEffect(() => {
    const goOffline = () => setIsOffline(true);
    const goOnline = () => setIsOffline(false);
    window.addEventListener('offline', goOffline);
    window.addEventListener('online', goOnline);
    return () => {
      window.removeEventListener('offline', goOffline);
      window.removeEventListener('online', goOnline);
    };
  }, []);

  return (
    <AnimatePresence>
      {isOffline && (
        <motion.div
          initial={{ opacity: 0, y: -40 }}
          animate={{ opacity: 1, y: 0 }}
          exit={{ opacity: 0, y: -40 }}
          role="alert"
          className="sticky top-[68px] z-50 flex items-center justify-center gap-2 bg-amber-500 px-4 py-2.5 text-xs font-bold text-white uppercase tracking-wider shadow-md w-full"
        >
          <WifiOff size={14} className="animate-pulse" />
          <span>Отсутствует подключение к сети. Переходим в офлайн-режим.</span>
        </motion.div>
      )}
    </AnimatePresence>
  );
};

export default OfflineBanner;
