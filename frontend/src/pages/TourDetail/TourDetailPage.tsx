import React, { useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { StarRating } from '../../shared/ui/StarRating';
import { Badge } from '../../shared/ui/Badge';
import { Spinner } from '../../shared/ui/Spinner';
import { Button } from '../../shared/ui/Button';
import { useTour } from '../../shared/api/apiHooks';
import { formatPriceShort } from '../../shared/lib/utils/formatPrice';
import { formatDate } from '../../shared/lib/utils/formatDate';
import { ArrowLeft, Clock, Users, ArrowRight, ShieldCheck, ChevronDown } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

export const TourDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { t, i18n } = useTranslation();
  const lang = i18n.language || 'ru';
  const [openDay, setOpenDay] = useState<number | null>(null);

  const { data: tour, isLoading, error } = useTour(id || '');

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем тур...</span>
      </div>
    </div>
  );

  if (error || !tour) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-4 text-center p-6">
        <span className="text-5xl">🧭</span>
        <h2 className="text-xl font-bold text-gray-800">Тур не найден</h2>
        <p className="text-sm font-semibold text-gray-450">Выбранное вами путешествие отсутствует или удалено.</p>
        <Link to="/search" className="inline-flex items-center gap-2 text-sm font-bold text-primary-600 hover:text-primary-700">
          <ArrowLeft size={16} /> Назад к списку
        </Link>
      </div>
    </div>
  );

  const title = tour.title?.[lang as 'ru' | 'en' | 'tj'] || tour.title?.ru || '';
  const description = tour.description?.[lang as 'ru' | 'en' | 'tj'] || tour.description?.ru || '';

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1 pb-24 lg:pb-12">
        <div className="mx-auto max-w-4xl px-6 py-8">

          <nav className="mb-6 flex items-center gap-2 text-xs font-bold text-gray-400 uppercase tracking-wider">
            <Link to="/" className="hover:text-primary-600 transition-colors">Главная</Link>
            <span>/</span>
            <Link to="/search" className="hover:text-primary-600 transition-colors">Туры</Link>
            <span>/</span>
            <span className="text-gray-800 font-bold truncate max-w-[200px]">{title}</span>
          </nav>

          <div className="relative mb-8 h-64 overflow-hidden rounded-[32px] shadow-premium">
            <img src={tour.coverPhotoUrl || 'https://picsum.photos/seed/tour/800/400'} alt={title} className="h-full w-full object-cover" />
          </div>

          <div className="flex flex-col gap-8 lg:flex-row lg:items-start">
            <div className="flex-1 flex flex-col gap-6">

              {/* Tour Header */}
              <div className="border-b border-gray-150 pb-6">
                <h1 className="text-2xl md:text-3xl font-black text-gray-900 leading-tight tracking-tight">{title}</h1>
                <div className="mt-4 flex flex-wrap items-center gap-3">
                  <StarRating rating={tour.ratingAvg} />
                  <Badge status={tour.status} label={tour.status} />
                  <span className="text-xs font-bold text-gray-400 uppercase tracking-wider flex items-center gap-1">
                    <Clock size={12} />
                    {tour.durationDays} {t('common.days')}
                  </span>
                  <span className="text-xs font-bold text-gray-400 uppercase tracking-wider flex items-center gap-1">
                    <Users size={12} />
                    Группа: {tour.minGroupSize}–{tour.maxGroupSize} чел.
                  </span>
                </div>
              </div>

              {/* Description */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <p className="text-sm font-medium text-gray-650 leading-relaxed">{description}</p>
              </div>

              {/* Included / Excluded list */}
              {(tour.includes || tour.excludes) && (
                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                  {tour.includes && (
                    <div className="rounded-[24px] bg-emerald-50/40 border border-emerald-150/30 p-5">
                      <h3 className="mb-2 text-xs font-black text-emerald-800 uppercase tracking-widest">Включено в стоимость</h3>
                      <p className="text-xs font-semibold text-emerald-700 leading-relaxed">{tour.includes}</p>
                    </div>
                  )}
                  {tour.excludes && (
                    <div className="rounded-[24px] bg-rose-50/40 border border-rose-150/30 p-5">
                      <h3 className="mb-2 text-xs font-black text-rose-800 uppercase tracking-widest">Не включено в стоимость</h3>
                      <p className="text-xs font-semibold text-rose-700 leading-relaxed">{tour.excludes}</p>
                    </div>
                  )}
                </div>
              )}

              {/* Itinerary Accordions */}
              {tour.itineraryDays && tour.itineraryDays.length > 0 && (
                <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                  <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-4">Программа тура по дням</h2>
                  <div className="flex flex-col gap-2.5">
                    {tour.itineraryDays.map((day: any) => {
                      const isOpen = openDay === day.dayNumber;
                      return (
                        <div key={day.dayNumber} className="rounded-2xl border border-gray-150 overflow-hidden transition-all bg-gray-50/20">
                          <button
                            className="flex w-full items-center justify-between px-4 py-3.5 text-left hover:bg-gray-50/40 cursor-pointer"
                            onClick={() => setOpenDay(isOpen ? null : day.dayNumber)}
                          >
                            <span className="font-extrabold text-xs text-gray-800 uppercase tracking-wider">День {day.dayNumber}: {day.title}</span>
                            <ChevronDown size={14} className={`text-gray-400 transition-transform duration-300 ${isOpen ? 'rotate-180' : ''}`} />
                          </button>
                          <AnimatePresence initial={false}>
                            {isOpen && (
                              <motion.div
                                initial={{ height: 0 }}
                                animate={{ height: 'auto' }}
                                exit={{ height: 0 }}
                                className="overflow-hidden border-t border-gray-100"
                              >
                                <div className="p-4 bg-white">
                                  <p className="text-xs font-medium text-gray-600 leading-relaxed">{day.description}</p>
                                </div>
                              </motion.div>
                            )}
                          </AnimatePresence>
                        </div>
                      );
                    })}
                  </div>
                </div>
              )}

              {/* Departures Dates table */}
              {tour.departures && tour.departures.length > 0 && (
                <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                  <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-4">Доступные даты выездов</h2>
                  <div className="overflow-x-auto">
                    <table className="w-full text-xs font-bold text-gray-700">
                      <thead>
                        <tr className="border-b border-gray-100 text-left text-gray-400 uppercase tracking-widest text-[9px]">
                          <th className="pb-3 pr-4">Дата выезда</th>
                          <th className="pb-3 pr-4">Всего мест</th>
                          <th className="pb-3">Осталось мест</th>
                        </tr>
                      </thead>
                      <tbody>
                        {tour.departures.map((dep: any) => (
                          <tr key={dep.id} className="border-b border-gray-50 last:border-0">
                            <td className="py-3.5 pr-4 text-gray-800">{formatDate(dep.startDate, i18n.language)}</td>
                            <td className="py-3.5 pr-4 text-gray-500">{dep.seatsTotal}</td>
                            <td className="py-3.5">
                              <span className={dep.seatsTotal - dep.seatsBooked <= 2 ? 'text-rose-600 font-extrabold' : 'text-emerald-600 font-extrabold'}>
                                {dep.seatsTotal - dep.seatsBooked}
                              </span>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              )}

            </div>

            {/* Right Booking Panel */}
            <div className="w-full lg:w-64 flex-shrink-0">
              <div className="sticky top-24 rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium flex flex-col gap-3.5 text-center">
                <div>
                  <p className="text-2xl font-black text-gray-900 leading-tight">{formatPriceShort(tour.pricePerPerson)}</p>
                  <p className="text-[10px] font-bold text-gray-400 uppercase tracking-widest mt-1">{t('common.per_person')}</p>
                </div>

                <Button className="w-full h-11 rounded-xl font-bold flex items-center justify-center gap-1">
                  <span>Забронировать тур</span>
                  <ArrowRight size={14} />
                </Button>

                <div className="flex items-center justify-center gap-1.5 text-[10px] font-bold text-gray-400 uppercase tracking-wider mt-1.5 border-t border-gray-100 pt-3">
                  <ShieldCheck size={14} className="text-emerald-500" />
                  <span>Бесплатная отмена за 48ч</span>
                </div>
              </div>
            </div>
          </div>

        </div>
      </main>
      <Footer />
    </div>
  );
};

export default TourDetailPage;
