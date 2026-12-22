import React from 'react';
import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { MapView } from '../../features/map/components/MapView';
import { Badge } from '../../shared/ui/Badge';
import { Button } from '../../shared/ui/Button';
import { Spinner } from '../../shared/ui/Spinner';
import { useRoute } from '../../shared/api/apiHooks';
import { ArrowLeft, Download, MapPin, Compass } from 'lucide-react';
import { motion } from 'framer-motion';

export const RouteDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { t } = useTranslation();
  const { data: route, isLoading, error } = useRoute(id || '');

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем маршрут...</span>
      </div>
    </div>
  );

  if (error || !route) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-4 text-center p-6">
        <span className="text-5xl">🧭</span>
        <h2 className="text-xl font-bold text-gray-800">Маршрут не найден</h2>
        <p className="text-sm font-semibold text-gray-450">Выбранный вами туристический трек отсутствует.</p>
        <Link to="/map" className="inline-flex items-center gap-2 text-sm font-bold text-primary-600 hover:text-primary-700">
          <ArrowLeft size={16} /> Вернуться на карту
        </Link>
      </div>
    </div>
  );

  const statusColors: Record<string, string> = { Open: 'text-green-600', Caution: 'text-amber-600', Closed: 'text-rose-600' };
  const markers = route.points?.map((p: any, i: number) => ({ lat: p.lat, lng: p.lng, label: `Точка ${i + 1}` })) || [];

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-4xl px-6 py-8">

          <nav className="mb-6 flex items-center gap-2 text-xs font-bold text-gray-400 uppercase tracking-wider">
            <Link to="/" className="hover:text-primary-600 transition-colors">Главная</Link>
            <span>/</span>
            <Link to="/map" className="hover:text-primary-600 transition-colors">Карта</Link>
            <span>/</span>
            <span className="text-gray-800 font-bold truncate">{route.name}</span>
          </nav>

          <div className="relative mb-8 h-64 overflow-hidden rounded-[32px] shadow-premium">
            <img src={route.coverPhotoUrl} alt={route.name} className="h-full w-full object-cover" />
            <div className="absolute inset-0 bg-gradient-to-t from-black/85 via-black/30 to-transparent" />
            <div className="absolute bottom-6 left-6 text-white w-full pr-12">
              <h1 className="text-2xl md:text-3xl font-black tracking-tight">{route.name}</h1>
              <div className="mt-3 flex items-center gap-4">
                <Badge status={route.difficulty} label={t(`route.difficulty_${route.difficulty}`)} className="shadow-sm" />
                <span className="text-xs font-bold text-white/80">{route.estimatedDays} {t('common.days')}</span>
                <span className={`text-xs font-bold uppercase tracking-wider ${statusColors[route.status] || 'text-white/80'}`}>
                  {t(`map.pass_${route.status?.toLowerCase()}`)}
                </span>
              </div>
            </div>
          </div>

          <div className="flex flex-col gap-8 lg:flex-row lg:items-start">
            <div className="flex-1 flex flex-col gap-6">

              {/* Description */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-3 flex items-center gap-1.5">
                  <Compass size={16} className="text-primary-500" />
                  Описание трека
                </h2>
                <p className="text-sm font-medium text-gray-650 leading-relaxed">{route.description}</p>
              </div>

              {/* Waypoints */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-4">{t('route.points')}</h2>
                {route.points && route.points.length > 0 ? (
                  <ol className="flex flex-col gap-3 font-semibold text-xs text-gray-500">
                    {route.points.map((p: any, i: number) => (
                      <li key={i} className="flex items-center gap-3 bg-gray-50/50 p-3 rounded-xl border border-gray-100">
                        <span className="flex h-6 w-6 items-center justify-center rounded-lg bg-primary-100 text-xs font-bold text-primary-700">{i + 1}</span>
                        <span className="flex items-center gap-1 font-bold text-gray-700">
                          <MapPin size={12} className="text-gray-400" />
                          {p.lat.toFixed(5)}, {p.lng.toFixed(5)}
                        </span>
                      </li>
                    ))}
                  </ol>
                ) : <p className="text-sm font-semibold text-gray-400 italic">Точки маршрута не указаны</p>}
              </div>

              {/* Interactive map widget */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-4">Интерактивный трек</h2>
                <div className="h-80 rounded-2xl overflow-hidden shadow-inner border border-gray-150">
                  <MapView markers={markers} center={markers[0] ? [markers[0].lng, markers[0].lat] : [70, 38]} zoom={8} />
                </div>
              </div>
            </div>

            {/* Offline download sidebar widget */}
            <div className="w-full lg:w-60 flex-shrink-0">
              <div className="sticky top-24 rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium flex flex-col gap-3">
                <h3 className="text-sm font-extrabold text-gray-800 tracking-tight border-b border-gray-100 pb-3">{t('route.download')}</h3>
                <Button
                  variant="outline"
                  className="w-full rounded-2xl font-bold flex items-center justify-center gap-1.5 h-11 text-xs"
                  onClick={() => alert('Загрузка GPX/KML трека будет доступна в следующей версии')}
                >
                  <Download size={14} />
                  Скачать GPX файл
                </Button>
              </div>
            </div>
          </div>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default RouteDetailPage;
