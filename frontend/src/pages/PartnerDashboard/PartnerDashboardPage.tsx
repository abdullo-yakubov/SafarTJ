import React from 'react';
import { Link, Navigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Spinner } from '../../shared/ui/Spinner';
import { Badge } from '../../shared/ui/Badge';
import { Button } from '../../shared/ui/Button';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useProperties, useUserBookings } from '../../shared/api/apiHooks';
import { AreaChart, Home, DollarSign, CalendarRange, Plus, Edit2, ExternalLink } from 'lucide-react';
import { motion } from 'framer-motion';

export const PartnerDashboardPage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();

  const { data: propData, isLoading: propLoading } = useProperties({ pageSize: 50 });
  const { data: bookingData, isLoading: bookingLoading } = useUserBookings();

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  const properties = propData?.items || [];
  const bookings = bookingData?.items || [];
  const totalRevenue = bookings
    .filter((b) => b.status === 'Confirmed' || b.status === 'CompletedTrip')
    .reduce((sum, b) => sum + (b.totalPrice || 0), 0);

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-7xl px-6 py-12 flex flex-col">

          <div className="mb-8 flex items-center justify-between border-b border-gray-100 pb-4">
            <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2.5">
              <AreaChart className="text-primary-600" size={24} />
              {t('partner.dashboard_title')}
            </h1>
            <Link to="/partner/listings/new">
              <Button size="sm" className="rounded-full flex items-center gap-1">
                <Plus size={14} /> {t('partner.create_listing')}
              </Button>
            </Link>
          </div>

          {/* KPI Cards */}
          <div className="mb-8 grid grid-cols-1 gap-5 sm:grid-cols-3">
            {[
              { label: t('partner.total_bookings'), val: bookings.length, icon: <CalendarRange className="text-emerald-600" /> },
              { label: t('partner.total_revenue'), val: `${totalRevenue.toLocaleString()} TJS`, icon: <DollarSign className="text-primary-600" /> },
              { label: t('partner.my_listings'), val: properties.length, icon: <Home className="text-blue-600" /> },
            ].map((kpi, i) => (
              <motion.div
                key={i}
                initial={{ opacity: 0, y: 15 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ delay: i * 0.1 }}
                className="rounded-3xl border border-gray-150 bg-white p-6 shadow-premium flex items-center justify-between"
              >
                <div>
                  <p className="text-xs font-bold text-gray-400 uppercase tracking-wider">{kpi.label}</p>
                  <p className="mt-2 text-3xl font-black text-gray-950 leading-none">{kpi.val}</p>
                </div>
                <div className="h-12 w-12 rounded-2xl bg-gray-50 flex items-center justify-center border border-gray-100">
                  {kpi.icon}
                </div>
              </motion.div>
            ))}
          </div>

          {/* Listings List */}
          <div className="rounded-[32px] border border-gray-150 bg-white shadow-premium overflow-hidden">
            <div className="flex items-center justify-between border-b border-gray-100 px-6 py-5">
              <h2 className="font-extrabold text-gray-900 tracking-tight">{t('partner.my_listings')}</h2>
              <Link to="/partner/listings/new" className="text-xs font-bold text-primary-600 hover:text-primary-700 uppercase tracking-wider">
                Добавить новый
              </Link>
            </div>

            {propLoading ? (
              <div className="flex flex-col items-center justify-center py-16 gap-3">
                <Spinner />
                <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем список...</span>
              </div>
            ) : properties.length === 0 ? (
              <div className="flex flex-col items-center py-16 text-center">
                <span className="text-5xl mb-4">🏠</span>
                <p className="text-sm font-semibold text-gray-400 mb-6">У вас пока нет объявлений</p>
                <Link to="/partner/listings/new">
                  <Button className="rounded-2xl font-bold">{t('partner.create_listing')}</Button>
                </Link>
              </div>
            ) : (
              <div className="divide-y divide-gray-100">
                {properties.map((prop) => {
                  const title = prop.title?.ru || prop.title?.en || 'Без названия';
                  const cover = prop.photos?.find((p) => p.isCover)?.url || prop.photos?.[0]?.url;
                  return (
                    <div key={prop.id} className="flex items-center gap-4 px-6 py-4 hover:bg-gray-50/50 transition-colors">
                      {cover ? (
                        <img src={cover} alt={title} className="h-14 w-20 rounded-xl object-cover flex-shrink-0 border border-gray-150" />
                      ) : (
                        <div className="flex h-14 w-20 flex-shrink-0 items-center justify-center rounded-xl bg-gray-50 border border-gray-150 text-gray-400 text-lg">🏠</div>
                      )}
                      <div className="flex-1 min-w-0">
                        <p className="font-extrabold text-gray-800 text-sm truncate">{title}</p>
                        <p className="text-xs font-bold text-gray-400 mt-1">
                          {prop.pricePerNight?.toLocaleString()} TJS / ночь
                        </p>
                      </div>
                      <Badge status={prop.status} label={prop.status} className="shadow-xs" />
                      <div className="flex items-center gap-2 flex-shrink-0 ml-4">
                        <Link
                          to={`/partner/listings/${prop.id}/edit`}
                          className="rounded-xl border border-gray-200 bg-white hover:bg-gray-50/60 p-2 text-gray-650 transition-colors flex items-center justify-center"
                          title={t('partner.edit_listing')}
                        >
                          <Edit2 size={13} />
                        </Link>
                        <Link
                          to={`/properties/${prop.id}`}
                          className="rounded-xl border border-gray-200 bg-white hover:bg-gray-50/60 p-2 text-gray-650 transition-colors flex items-center justify-center"
                          title="Посмотреть на сайте"
                        >
                          <ExternalLink size={13} />
                        </Link>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </div>

          {/* Recent Bookings */}
          {bookings.length > 0 && (
            <div className="mt-8 rounded-[32px] border border-gray-150 bg-white shadow-premium overflow-hidden">
              <div className="border-b border-gray-100 px-6 py-5">
                <h2 className="font-extrabold text-gray-900 tracking-tight">Последние бронирования</h2>
              </div>
              <div className="divide-y divide-gray-100">
                {bookings.slice(0, 5).map((booking) => (
                  <div key={booking.id} className="flex items-center justify-between px-6 py-4">
                    <div>
                      <p className="text-sm font-extrabold text-gray-800 leading-tight">
                        {booking.property?.title?.ru || booking.tour?.title?.ru || 'Бронирование'}
                      </p>
                      {(booking.checkInDate || booking.startDate) && (
                        <p className="text-xs font-semibold text-gray-450 mt-1">
                          {new Date(booking.checkInDate || booking.startDate!).toLocaleDateString('ru')} – {new Date(booking.checkOutDate || booking.endDate!).toLocaleDateString('ru')}
                        </p>
                      )}
                    </div>
                    <div className="flex items-center gap-4">
                      <span className="text-sm font-black text-gray-950">
                        {booking.totalPrice?.toLocaleString()} TJS
                      </span>
                      <Badge status={booking.status} label={booking.status} className="shadow-xs" />
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

        </div>
      </main>
      <Footer />
    </div>
  );
};

export default PartnerDashboardPage;
