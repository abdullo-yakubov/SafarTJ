import React from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { SearchBar } from '../../widgets/SearchBar/SearchBar';
import { PropertyCard } from '../../entities/property';
import { TourCard } from '../../entities/tour';
import { Badge } from '../../shared/ui/Badge';
import { useProperties, useRoutes } from '../../shared/api/apiHooks';
import { motion } from 'framer-motion';
import { Compass, Users, Map, Star, Shield, ArrowRight, Activity, Calendar } from 'lucide-react';

const DESTINATIONS = [
  { name: 'Душанбе', emoji: '🏙️', count: 42, region: '1' },
  { name: 'ГБАО', emoji: '🏔️', count: 28, region: '2' },
  { name: 'Памирский тракт', emoji: '🛣️', count: 15, region: '2' },
  { name: 'Фанские горы', emoji: '⛰️', count: 19, region: '3' },
  { name: 'Ваханская долина', emoji: '🌿', count: 8, region: '2' },
];

const REVIEWS = [
  { name: 'Anna Müller', country: '🇩🇪 Германия', text: 'SafarTJ помог мне найти идеальный гостевой дом на Памире за 5 минут. Невероятный сервис!', avatar: 'https://picsum.photos/seed/ann/48/48' },
  { name: 'Liu Wei', country: '🇨🇳 Китай', text: 'Лучшая платформа для путешествий по Таджикистану. Офлайн-карты спасли меня в горах.', avatar: 'https://picsum.photos/seed/wei/48/48' },
  { name: 'Carlos García', country: '🇪🇸 Испания', text: 'Смог спланировать весь маршрут по Фанским горам через SafarTJ. Рекомендую всем путешественникам!', avatar: 'https://picsum.photos/seed/car/48/48' },
];

export const HomePage: React.FC = () => {
  const { t } = useTranslation();
  const { data: propertiesData, isLoading: propLoading } = useProperties({ page: 1, pageSize: 6, sort: 'rating' });
  const { data: routesData } = useRoutes();

  const properties = propertiesData?.items || [];
  const routes = routesData?.items || [];

  const containerVariants = {
    hidden: { opacity: 0 },
    show: {
      opacity: 1,
      transition: { staggerChildren: 0.1 }
    }
  };

  const itemVariants = {
    hidden: { opacity: 0, y: 20 },
    show: { opacity: 1, y: 0, transition: { duration: 0.5, ease: 'easeOut' } }
  };

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />

      {/* Hero Section */}
      <section className="relative overflow-hidden pt-8 pb-20 md:py-28 bg-[radial-gradient(ellipse_at_top,_var(--tw-gradient-stops))] from-primary-50/70 via-white to-white w-full border-b border-gray-100">
        <div className="mx-auto max-w-5xl px-6 text-center flex flex-col items-center">
          <motion.div
            initial={{ opacity: 0, scale: 0.95 }}
            animate={{ opacity: 1, scale: 1 }}
            transition={{ duration: 0.6 }}
            className="inline-flex items-center gap-2 rounded-full bg-primary-100/50 border border-primary-200/30 px-3.5 py-1.5 text-xs font-bold text-primary-700 mb-6 shadow-sm shadow-primary-500/5"
          >
            <Activity size={12} className="animate-pulse" />
            <span>Цифровая платформа туризма в Таджикистане</span>
          </motion.div>

          <motion.h1
            initial={{ opacity: 0, y: 15 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.6, delay: 0.1 }}
            className="text-4xl font-extrabold tracking-tight md:text-6xl text-gray-900 leading-tight"
          >
            Откройте для себя <br />
            <span className="bg-gradient-to-r from-primary-700 to-primary-500 bg-clip-text text-transparent">невероятный Таджикистан</span>
          </motion.h1>

          <motion.p
            initial={{ opacity: 0, y: 15 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.6, delay: 0.2 }}
            className="mt-6 text-lg text-gray-500 max-w-2xl font-medium"
          >
            Бронируйте аутентичное жилье, планируйте горные треки с офлайн-картами и оформляйте GBAO разрешения онлайн в одном интерфейсе.
          </motion.p>

          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.6, delay: 0.3 }}
            className="mt-10 w-full max-w-4xl"
          >
            <SearchBar />
          </motion.div>
        </div>
      </section>

      <main className="flex-1">
        {/* Popular Destinations */}
        <section className="mx-auto max-w-7xl px-6 py-16">
          <motion.h2
            initial={{ opacity: 0, x: -15 }}
            whileInView={{ opacity: 1, x: 0 }}
            viewport={{ once: true }}
            className="mb-8 text-2xl font-bold text-gray-900 tracking-tight"
          >
            {t('home.popular_destinations')}
          </motion.h2>

          <motion.div
            variants={containerVariants}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="flex gap-4 overflow-x-auto pb-4 scrollbar-none"
          >
            {DESTINATIONS.map((dest) => (
              <motion.div key={dest.name} variants={itemVariants}>
                <Link
                  to={`/search?region=${dest.region}`}
                  className="flex min-w-[170px] flex-col items-center rounded-2xl border border-gray-150 bg-white p-5 shadow-premium hover:border-primary-200/50 hover:shadow-lg transition-all duration-300 group"
                >
                  <span className="text-4xl mb-3 group-hover:scale-110 transition-transform duration-300">{dest.emoji}</span>
                  <span className="font-bold text-gray-800 text-center">{dest.name}</span>
                  <span className="text-xs font-semibold text-gray-400 mt-1">{dest.count} {t('home.objects_count')}</span>
                </Link>
              </motion.div>
            ))}
          </motion.div>
        </section>

        {/* Top Properties */}
        <section className="bg-gray-50/50 border-y border-gray-100 py-16">
          <div className="mx-auto max-w-7xl px-6">
            <div className="mb-10 flex items-end justify-between">
              <div>
                <span className="text-xs font-bold text-primary-600 uppercase tracking-widest">Проверено SafarTJ</span>
                <h2 className="text-2xl font-bold text-gray-900 tracking-tight mt-1">{t('home.top_properties')}</h2>
              </div>
              <Link to="/search" className="inline-flex items-center gap-1.5 text-sm font-bold text-primary-600 hover:text-primary-700 transition-colors group">
                <span>{t('home.view_all')}</span>
                <ArrowRight size={15} className="group-hover:translate-x-0.5 transition-transform" />
              </Link>
            </div>

            {propLoading ? (
              <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
                {[...Array(6)].map((_, i) => (
                  <div key={i} className="aspect-[4/3] rounded-[24px] bg-gray-200 animate-pulse" />
                ))}
              </div>
            ) : (
              <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
                {properties.map((p) => <PropertyCard key={p.id} property={p} />)}
              </div>
            )}
          </div>
        </section>

        {/* Routes Section */}
        <section className="mx-auto max-w-7xl px-6 py-16">
          <div className="mb-10 flex items-end justify-between">
            <div>
              <span className="text-xs font-bold text-primary-600 uppercase tracking-widest">Офлайн навигация</span>
              <h2 className="text-2xl font-bold text-gray-900 tracking-tight mt-1">{t('home.routes_title')}</h2>
            </div>
            <Link to="/map" className="inline-flex items-center gap-1.5 text-sm font-bold text-primary-600 hover:text-primary-700 transition-colors group">
              <span>Открыть интерактивную карту</span>
              <ArrowRight size={15} className="group-hover:translate-x-0.5 transition-transform" />
            </Link>
          </div>

          <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
            {routes.slice(0, 3).map((route) => (
              <motion.div
                key={route.id}
                initial={{ opacity: 0, y: 20 }}
                whileInView={{ opacity: 1, y: 0 }}
                viewport={{ once: true }}
                transition={{ duration: 0.4 }}
                className="group relative overflow-hidden rounded-[24px] aspect-[4/3] shadow-premium"
              >
                <img src={route.coverPhotoUrl} alt={route.name} className="h-full w-full object-cover group-hover:scale-[1.03] transition-transform duration-500 ease-out" loading="lazy" />
                <div className="absolute inset-0 bg-gradient-to-t from-black/85 via-black/30 to-transparent" />
                <div className="absolute bottom-0 left-0 p-6 text-white w-full">
                  <h3 className="font-bold text-lg tracking-tight leading-snug">{route.name}</h3>
                  <p className="text-xs text-white/70 line-clamp-2 mt-1.5 font-medium leading-relaxed">{route.description}</p>
                  <div className="mt-4 flex items-center gap-3">
                    <Badge status={route.difficulty} label={t(`route.difficulty_${route.difficulty}`)} className="shadow-xs" />
                    <span className="text-xs font-bold text-white/80 flex items-center gap-1">
                      <Calendar size={12} />
                      {route.estimatedDays} {t('common.days')}
                    </span>
                  </div>
                </div>
              </motion.div>
            ))}
          </div>
        </section>

        {/* How It Works */}
        <section className="bg-primary-950 text-white py-20 w-full border-t border-primary-900">
          <div className="mx-auto max-w-7xl px-6 text-center">
            <span className="text-xs font-bold text-primary-400 uppercase tracking-widest">Простой старт</span>
            <h2 className="mb-12 text-3xl font-extrabold tracking-tight text-white mt-2">{t('home.how_it_works')}</h2>

            <div className="grid grid-cols-1 gap-10 md:grid-cols-3">
              {[
                { emoji: '🔍', title: 'Шаг 1. Поиск', desc: 'Найдите подходящее жилье или туристический маршрут в нужном регионе' },
                { emoji: '📅', title: 'Шаг 2. Бронирование', desc: 'Забронируйте даты онлайн и получите моментальное подтверждение от хозяина' },
                { emoji: '✈️', title: 'Шаг 3. Путешествие', desc: 'Скачайте офлайн-карты в приложение и отправляйтесь в незабываемую поездку' },
              ].map((step, i) => (
                <motion.div
                  key={i}
                  initial={{ opacity: 0, y: 15 }}
                  whileInView={{ opacity: 1, y: 0 }}
                  viewport={{ once: true }}
                  transition={{ delay: i * 0.15 }}
                  className="flex flex-col items-center gap-4 bg-white/[0.03] border border-white/[0.05] p-8 rounded-[28px] backdrop-blur-md"
                >
                  <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-primary-900/50 text-3xl shadow-inner border border-primary-800/30">
                    {step.emoji}
                  </div>
                  <h3 className="text-lg font-bold text-white tracking-tight mt-2">{step.title}</h3>
                  <p className="text-sm text-primary-200/80 leading-relaxed font-medium">{step.desc}</p>
                </motion.div>
              ))}
            </div>
          </div>
        </section>

        {/* Reviews Section */}
        <section className="mx-auto max-w-7xl px-6 py-16">
          <h2 className="mb-10 text-2xl font-bold text-gray-900 tracking-tight">{t('home.reviews_title')}</h2>
          <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
            {REVIEWS.map((review, i) => (
              <motion.div
                key={i}
                initial={{ opacity: 0, y: 15 }}
                whileInView={{ opacity: 1, y: 0 }}
                viewport={{ once: true }}
                transition={{ delay: i * 0.1 }}
                className="rounded-[24px] p-6 glass-card hover:bg-white/80"
              >
                <div className="flex items-center gap-1 mb-4">
                  {[...Array(5)].map((_, starIdx) => (
                    <Star key={starIdx} size={14} className="text-amber-400 fill-amber-400" />
                  ))}
                </div>
                <p className="text-sm text-gray-600 leading-relaxed font-medium italic">"{review.text}"</p>
                <div className="mt-6 flex items-center gap-3 border-t border-gray-100/50 pt-4 w-full">
                  <img src={review.avatar} alt={review.name} className="h-10 w-10 rounded-full object-cover border border-gray-150" />
                  <div>
                    <p className="font-bold text-sm text-gray-800 leading-none">{review.name}</p>
                    <p className="text-xs font-semibold text-gray-400 mt-1">{review.country}</p>
                  </div>
                </div>
              </motion.div>
            ))}
          </div>
        </section>
      </main>

      <Footer />
    </div>
  );
};

export default HomePage;
