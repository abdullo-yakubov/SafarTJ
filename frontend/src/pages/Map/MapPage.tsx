import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { MapView } from '../../features/map/components/MapView';
import { POIFilters } from '../../features/map/components/POIFilters';
import { Badge } from '../../shared/ui/Badge';
import { Button } from '../../shared/ui/Button';
import { useRoutes } from '../../shared/api/apiHooks';
import { Menu, X, Download } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

export const MapPage: React.FC = () => {
  const { t } = useTranslation();
  const [panelOpen, setPanelOpen] = useState(true);
  const [activePoiTypes, setActivePoiTypes] = useState<string[]>(['Attraction', 'GasStation', 'Medical', 'BorderPost']);

  const { data: routesData } = useRoutes();
  const routes = routesData?.items || [];

  const markers = routes.flatMap((r) =>
    r.points?.map((p: any, i: number) => ({
      lat: p.lat,
      lng: p.lng,
      label: i === 0 ? r.name : '',
      description: r.description,
    })) || []
  );

  const statusColors: Record<string, string> = { Open: '🟢', Caution: '🟡', Closed: '🔴' };

  return (
    <div className="flex h-screen flex-col bg-[#FAFAF8] overflow-hidden">
      <Header />
      <div className="relative flex flex-1 overflow-hidden">

        {/* Left Side Panel */}
        <AnimatePresence>
          {panelOpen && (
            <motion.div
              initial={{ x: -280 }}
              animate={{ x: 0 }}
              exit={{ x: -280 }}
              transition={{ type: 'spring', damping: 25, stiffness: 220 }}
              className="absolute left-0 top-0 z-30 h-full w-72 bg-white/95 backdrop-blur-md border-r border-gray-150 shadow-xl overflow-y-auto"
            >
              <div className="p-5 flex flex-col h-full justify-between">
                <div>
                  <div className="mb-6 flex items-center justify-between border-b border-gray-100 pb-3">
                    <h2 className="font-black text-gray-900 tracking-tight">{t('map.routes')}</h2>
                    <button onClick={() => setPanelOpen(false)} className="p-1 rounded-full hover:bg-gray-100 text-gray-400">
                      <X size={16} />
                    </button>
                  </div>

                  <div className="flex flex-col gap-3 max-h-[350px] overflow-y-auto pr-1">
                    {routes.map((route) => (
                      <Link
                        key={route.id}
                        to={`/routes/${route.id}`}
                        className="flex items-start gap-2.5 rounded-2xl border border-gray-150 bg-white p-3.5 hover:border-primary-200/50 hover:shadow-premium transition-all duration-300 group"
                      >
                        <span className="text-sm mt-0.5">{statusColors[route.status] || '⚪'}</span>
                        <div className="flex-1 min-w-0">
                          <p className="font-extrabold text-sm text-gray-800 truncate group-hover:text-primary-650 transition-colors">{route.name}</p>
                          <div className="flex items-center gap-2 mt-2">
                            <Badge status={route.difficulty} label={t(`route.difficulty_${route.difficulty}`)} className="shadow-xs text-[9px] px-2" />
                            <span className="text-[10px] font-bold text-gray-400">{route.estimatedDays} {t('common.days')}</span>
                          </div>
                        </div>
                      </Link>
                    ))}
                  </div>

                  <div className="border-t border-gray-100 pt-5 mt-5">
                    <POIFilters activeTypes={activePoiTypes} onChange={setActivePoiTypes} />
                  </div>
                </div>

                <div className="pt-4 border-t border-gray-100 mt-5">
                  <Button
                    variant="outline"
                    className="w-full rounded-2xl font-bold flex items-center justify-center gap-1.5 h-11 text-xs"
                    onClick={() => alert('Загрузка офлайн-карт будет добавлена в следующем обновлении')}
                  >
                    <Download size={14} />
                    {t('map.download_offline')}
                  </Button>
                </div>
              </div>
            </motion.div>
          )}
        </AnimatePresence>

        {/* Map View */}
        <div className="flex-1 h-full w-full relative z-10">
          <MapView markers={markers} className="h-full w-full rounded-none" />

          {!panelOpen && (
            <motion.button
              initial={{ scale: 0.9, opacity: 0 }}
              animate={{ scale: 1, opacity: 1 }}
              onClick={() => setPanelOpen(true)}
              className="absolute left-4 top-4 z-20 flex items-center gap-2 rounded-2xl border border-gray-150 bg-white/90 backdrop-blur-md px-4 py-3 text-xs font-bold text-gray-800 shadow-premium hover:bg-white transition-all cursor-pointer"
            >
              <Menu size={14} />
              <span>{t('map.routes')}</span>
            </motion.button>
          )}
        </div>

      </div>
    </div>
  );
};

export default MapPage;
