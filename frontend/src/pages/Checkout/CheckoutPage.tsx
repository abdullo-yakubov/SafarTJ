import React from 'react';
import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Spinner } from '../../shared/ui/Spinner';
import { Button } from '../../shared/ui/Button';
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '../../shared/api/apiClient';
import { Booking } from '../../shared/api/types';
import { CheckCircle2, XCircle, Loader2 } from 'lucide-react';
import { motion } from 'framer-motion';

export const CheckoutPage: React.FC = () => {
  const { bookingId } = useParams<{ bookingId: string }>();
  const { t } = useTranslation();

  const { data: booking, isLoading } = useQuery<Booking>({
    queryKey: ['booking', bookingId],
    queryFn: async () => {
      const { data } = await apiClient.get(`/bookings/${bookingId}`);
      return data;
    },
    enabled: !!bookingId,
    refetchInterval: 3000, // Poll every 3 seconds to wait for mock payment processing
  });

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <p className="text-sm font-bold text-gray-400 uppercase tracking-widest animate-pulse">{t('booking.pending_title')}</p>
      </div>
    </div>
  );

  const isConfirmed = booking?.status === 'Confirmed';
  const isFailed = booking?.status === 'Failed' || booking?.status === 'Expired';

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex flex-1 items-center justify-center px-6 py-16 w-full">
        <motion.div
          initial={{ opacity: 0, scale: 0.95, y: 15 }}
          animate={{ opacity: 1, scale: 1, y: 0 }}
          transition={{ type: 'spring', damping: 25, stiffness: 350 }}
          className="w-full max-w-md rounded-[32px] border border-gray-150 bg-white p-8 text-center shadow-premium flex flex-col items-center"
        >
          {isConfirmed ? (
            <>
              <motion.div
                initial={{ scale: 0.5, opacity: 0 }}
                animate={{ scale: 1, opacity: 1 }}
                className="text-emerald-500 mb-5"
              >
                <CheckCircle2 size={64} strokeWidth={1.5} />
              </motion.div>
              <h1 className="text-2xl font-black text-gray-900 leading-tight">{t('booking.success_title')}</h1>
              <p className="mt-3 text-sm font-semibold text-gray-500 leading-relaxed">{t('booking.success_desc')}</p>
              <div className="mt-4 rounded-xl bg-gray-50 px-3.5 py-1.5 text-xs font-bold text-gray-400 border border-gray-150/40">
                Бронирование ID: {booking?.id}
              </div>
            </>
          ) : isFailed ? (
            <>
              <motion.div
                initial={{ scale: 0.5, opacity: 0 }}
                animate={{ scale: 1, opacity: 1 }}
                className="text-rose-500 mb-5"
              >
                <XCircle size={64} strokeWidth={1.5} />
              </motion.div>
              <h1 className="text-2xl font-black text-gray-900 leading-tight">{t('booking.failed_title')}</h1>
              <p className="mt-3 text-sm font-semibold text-gray-500 leading-relaxed">{t('booking.failed_desc')}</p>
            </>
          ) : (
            <>
              <Loader2 className="mx-auto mb-5 text-primary-600 animate-spin" size={64} strokeWidth={1.5} />
              <h1 className="text-2xl font-black text-gray-900 leading-tight">{t('booking.pending_title')}</h1>
              <p className="mt-3 text-sm font-semibold text-gray-500 leading-relaxed">
                Пожалуйста, не закрывайте вкладку. Ожидаем подтверждения от платежной системы...
              </p>
              <div className="mt-4 rounded-xl bg-amber-50 text-amber-700 px-3.5 py-1.5 text-xs font-bold border border-amber-250/30">
                Статус: {booking?.status}
              </div>
            </>
          )}

          <div className="mt-8 flex flex-col gap-3 w-full">
            <Link to="/profile/bookings" className="w-full">
              <Button className="w-full h-12 rounded-2xl font-bold">{t('nav.bookings')}</Button>
            </Link>
            <Link to="/" className="w-full">
              <Button variant="outline" className="w-full h-12 rounded-2xl font-bold">{t('booking.back_to_home')}</Button>
            </Link>
          </div>
        </motion.div>
      </main>
      <Footer />
    </div>
  );
};

export default CheckoutPage;
