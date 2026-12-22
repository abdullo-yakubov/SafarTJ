import React, { useState } from 'react';
import { Link, Navigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Spinner } from '../../shared/ui/Spinner';
import { Badge } from '../../shared/ui/Badge';
import { Tabs } from '../../shared/ui/Tabs';
import { Button } from '../../shared/ui/Button';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useUserBookings, useCancelBooking } from '../../shared/api/apiHooks';
import { toast } from '../../shared/ui/Toast';
import { Calendar, Trash2, ArrowLeft, Plus } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

const STATUS_GROUPS: Record<string, string[]> = {
  upcoming: ['Pending', 'AwaitingPayment', 'Confirmed'],
  past: ['CompletedTrip'],
  cancelled: ['Cancelled', 'Expired', 'Refunded'],
};

export const ProfileBookingsPage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();
  const [tab, setTab] = useState('upcoming');

  const { data, isLoading } = useUserBookings();
  const { mutateAsync: cancelBooking, isPending: cancelling } = useCancelBooking();

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  const allBookings = data?.items || [];
  const filtered = allBookings.filter((b) => STATUS_GROUPS[tab]?.includes(b.status));

  const handleCancel = async (id: string) => {
    if (!window.confirm('Вы действительно хотите отменить бронирование?')) return;
    try {
      await cancelBooking(id);
      toast.success('Бронирование отменено');
    } catch (err) {
      toast.error('Не удалось отменить бронирование');
    }
  };

  const tabs = [
    { value: 'upcoming', label: t('profile.upcoming') },
    { value: 'past', label: t('profile.past') },
    { value: 'cancelled', label: t('profile.cancelled') },
  ];

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-3xl px-6 py-12 flex flex-col">

          <div className="mb-8 flex items-center justify-between border-b border-gray-100 pb-4">
            <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2.5">
              <Calendar className="text-primary-600" size={24} />
              {t('profile.my_bookings')}
            </h1>
            <Link to="/search">
              <Button size="sm" className="rounded-full flex items-center gap-1">
                <Plus size={14} /> Забронировать
              </Button>
            </Link>
          </div>

          <Tabs tabs={tabs} activeTab={tab} onChange={setTab} className="mb-8" />

          {isLoading ? (
            <div className="flex flex-col items-center justify-center py-20 gap-3">
              <Spinner size="lg" />
              <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем список...</span>
            </div>
          ) : filtered.length === 0 ? (
            <div className="flex flex-col items-center py-20 text-center bg-white rounded-[32px] border border-gray-150 p-8 shadow-premium">
              <span className="text-5xl mb-4">📋</span>
              <p className="text-sm font-bold text-gray-700">{t('profile.no_bookings')}</p>
              <Link to="/search" className="mt-6">
                <Button className="rounded-2xl px-6 font-bold">{t('nav.search')}</Button>
              </Link>
            </div>
          ) : (
            <div className="space-y-4">
              <AnimatePresence mode="popLayout">
                {filtered.map((booking) => (
                  <motion.div
                    key={booking.id}
                    layout
                    initial={{ opacity: 0, scale: 0.98 }}
                    animate={{ opacity: 1, scale: 1 }}
                    exit={{ opacity: 0, scale: 0.98 }}
                    transition={{ duration: 0.25 }}
                    className="rounded-[24px] border border-gray-150 bg-white p-5 shadow-premium flex flex-col sm:flex-row items-start sm:items-center gap-4"
                  >
                    <div className="flex-1 min-w-0">
                      <div className="flex items-start justify-between gap-3">
                        <div>
                          <p className="font-extrabold text-gray-800 text-base leading-snug tracking-tight">
                            {booking.property?.title?.ru || booking.tour?.title?.ru || 'Бронирование'}
                          </p>
                          {(booking.checkInDate || booking.startDate) && (
                            <p className="text-xs font-semibold text-gray-450 mt-1">
                              {new Date(booking.checkInDate || booking.startDate!).toLocaleDateString('ru')} – {new Date(booking.checkOutDate || booking.endDate!).toLocaleDateString('ru')}
                            </p>
                          )}
                          <p className="text-sm font-black text-primary-600 mt-2">
                            {booking.totalPrice?.toLocaleString()} TJS
                          </p>
                        </div>
                        <Badge status={booking.status} label={booking.status} className="shadow-sm" />
                      </div>

                      {tab === 'upcoming' && ['Pending', 'Confirmed'].includes(booking.status) && (
                        <div className="mt-4 flex gap-2 border-t border-gray-50 pt-4 w-full">
                          <Button
                            variant="outline"
                            size="sm"
                            disabled={cancelling}
                            onClick={() => handleCancel(booking.id)}
                            className="rounded-xl border-rose-200/50 text-rose-600 hover:bg-rose-50/50 hover:border-rose-300 gap-1.5 font-bold h-9"
                          >
                            <Trash2 size={13} />
                            Отменить
                          </Button>
                        </div>
                      )}
                    </div>
                  </motion.div>
                ))}
              </AnimatePresence>
            </div>
          )}

        </div>
      </main>
      <Footer />
    </div>
  );
};

export default ProfileBookingsPage;
