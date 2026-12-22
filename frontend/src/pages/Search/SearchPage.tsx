import React, { useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { PropertyFilters, FiltersState } from '../../features/properties/components/PropertyFilters';
import { PropertyCard } from '../../entities/property';
import { TourCard } from '../../entities/tour';
import { Tabs } from '../../shared/ui/Tabs';
import { Spinner } from '../../shared/ui/Spinner';
import { Button } from '../../shared/ui/Button';
import { useProperties, useTours } from '../../shared/api/apiHooks';
import { motion, AnimatePresence } from 'framer-motion';
import { Compass, Map, Search, SlidersHorizontal } from 'lucide-react';

export const SearchPage: React.FC = () => {
  const { t } = useTranslation();
  const [searchParams, setSearchParams] = useSearchParams();
  const [activeTab, setActiveTab] = useState<string>('properties');
  const [sort, setSort] = useState<string>(searchParams.get('sort') || '');
  const [page, setPage] = useState<number>(Number(searchParams.get('page')) || 1);
  const [filters, setFilters] = useState<Partial<FiltersState>>({
    region: searchParams.get('region') || '',
    type: searchParams.get('type') || '',
    priceMin: searchParams.get('priceMin') || '',
    priceMax: searchParams.get('priceMax') || '',
    amenities: searchParams.get('amenities')?.split(',').filter(Boolean) || [],
    checkIn: searchParams.get('checkIn') || '',
    checkOut: searchParams.get('checkOut') || '',
    guests: searchParams.get('guests') || '',
  });

  const { data: propData, isLoading: propLoading } = useProperties({
    ...filters,
    sort,
    page,
    pageSize: 12,
  });

  const { data: tourData, isLoading: tourLoading } = useTours({ page, pageSize: 12 });

  const tabs = [
    { value: 'properties', label: t('search.tab_properties') },
    { value: 'tours', label: t('search.tab_tours') },
  ];

  const properties = propData?.items || [];
  const tours = tourData?.items || [];
  const totalCount = activeTab === 'properties' ? (propData?.totalCount || 0) : (tourData?.totalCount || 0);
  const totalPages = activeTab === 'properties' ? (propData?.totalPages || 1) : (tourData?.totalPages || 1);
  const isLoading = activeTab === 'properties' ? propLoading : tourLoading;

  const handleFiltersChange = (newFilters: Partial<FiltersState>) => {
    setFilters(newFilters);
    setPage(1);

    // Sync with URL params
    const nextParams = new URLSearchParams();
    if (newFilters.region) nextParams.set('region', newFilters.region);
    if (newFilters.type) nextParams.set('type', newFilters.type);
    if (newFilters.priceMin) nextParams.set('priceMin', newFilters.priceMin);
    if (newFilters.priceMax) nextParams.set('priceMax', newFilters.priceMax);
    if (newFilters.amenities?.length) nextParams.set('amenities', newFilters.amenities.join(','));
    if (newFilters.checkIn) nextParams.set('checkIn', newFilters.checkIn);
    if (newFilters.checkOut) nextParams.set('checkOut', newFilters.checkOut);
    if (newFilters.guests) nextParams.set('guests', newFilters.guests);
    if (sort) nextParams.set('sort', sort);
    nextParams.set('page', '1');
    setSearchParams(nextParams);
  };

  const handleSortChange = (newSort: string) => {
    setSort(newSort);
    setPage(1);
    const nextParams = new URLSearchParams(searchParams);
    if (newSort) nextParams.set('sort', newSort);
    else nextParams.delete('sort');
    nextParams.set('page', '1');
    setSearchParams(nextParams);
  };

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-7xl px-6 py-10">

          {/* Header Row */}
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 mb-10 w-full">
            <div>
              <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2">
                <Search className="text-primary-600" size={24} />
                Поиск по Таджикистану
              </h1>
              <p className="text-sm text-gray-500 font-semibold mt-1">Найдено {totalCount} вариантов отдыха</p>
            </div>

            <div className="w-full md:w-80">
              <Tabs tabs={tabs} activeTab={activeTab} onChange={setActiveTab} />
            </div>
          </div>

          <div className="flex flex-col md:flex-row gap-8">
            {/* Sidebar filters */}
            <aside className="w-full md:w-64 flex-shrink-0">
              <div className="sticky top-24 rounded-3xl border border-gray-150 bg-white/70 backdrop-blur-md p-6 shadow-premium">
                <div className="flex items-center gap-2 border-b border-gray-100 pb-3.5 mb-5">
                  <SlidersHorizontal size={14} className="text-gray-400" />
                  <h2 className="font-bold text-gray-800 tracking-tight">{t('search.filters')}</h2>
                </div>
                <PropertyFilters filters={filters} onChange={handleFiltersChange} />
              </div>
            </aside>

            {/* Main Content */}
            <div className="flex-1 min-w-0">
              {/* Toolbar */}
              <div className="mb-6 flex flex-wrap items-center justify-between gap-3 border-b border-gray-100 pb-4">
                <p className="text-sm font-bold text-gray-400">Показаны доступные предложения</p>
                <div className="flex items-center gap-2">
                  <label className="text-xs font-bold text-gray-400 uppercase tracking-wider">{t('common.sort_by')}:</label>
                  <select
                    value={sort}
                    onChange={(e) => handleSortChange(e.target.value)}
                    className="rounded-xl border border-gray-200 bg-white/50 px-3.5 py-2 text-xs font-bold text-gray-700 focus:outline-none focus:ring-2 focus:ring-primary-500/10 cursor-pointer"
                  >
                    <option value="" className="font-bold">{t('search.sort_popular')}</option>
                    <option value="priceAsc" className="font-bold">{t('search.sort_price_asc')}</option>
                    <option value="priceDesc" className="font-bold">{t('search.sort_price_desc')}</option>
                    <option value="rating" className="font-bold">{t('search.sort_rating')}</option>
                  </select>
                </div>
              </div>

              {isLoading ? (
                <div className="flex flex-col items-center justify-center py-24 gap-3">
                  <Spinner size="lg" />
                  <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем список...</span>
                </div>
              ) : (
                <AnimatePresence mode="wait">
                  <motion.div
                    initial={{ opacity: 0, y: 15 }}
                    animate={{ opacity: 1, y: 0 }}
                    exit={{ opacity: 0, y: -15 }}
                    transition={{ duration: 0.35 }}
                    key={activeTab}
                  >
                    {activeTab === 'properties' && (
                      properties.length > 0 ? (
                        <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
                          {properties.map((p) => <PropertyCard key={p.id} property={p} />)}
                        </div>
                      ) : (
                        <div className="flex flex-col items-center justify-center py-20 text-center bg-white rounded-[32px] border border-gray-150 shadow-premium p-8">
                          <span className="text-5xl mb-4">🔍</span>
                          <h3 className="text-lg font-bold text-gray-800">{t('search.no_results')}</h3>
                          <p className="text-sm font-semibold text-gray-400 mt-1.5">{t('search.no_results_desc')}</p>
                          <Button variant="outline" className="mt-6 rounded-xl" onClick={() => handleFiltersChange({})}>
                            {t('search.reset_filters')}
                          </Button>
                        </div>
                      )
                    )}

                    {activeTab === 'tours' && (
                      tours.length > 0 ? (
                        <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
                          {tours.map((t_) => <TourCard key={t_.id} tour={t_} />)}
                        </div>
                      ) : (
                        <div className="flex flex-col items-center justify-center py-20 text-center bg-white rounded-[32px] border border-gray-150 shadow-premium p-8">
                          <span className="text-5xl mb-4">🗺️</span>
                          <p className="text-gray-500">{t('search.no_results')}</p>
                        </div>
                      )
                    )}

                    {/* Pagination */}
                    {totalPages > 1 && (
                      <div className="mt-12 flex justify-center items-center gap-2 border-t border-gray-100 pt-6">
                        <Button
                          variant="outline"
                          size="sm"
                          disabled={page <= 1}
                          onClick={() => setPage((p) => p - 1)}
                          className="rounded-xl"
                        >
                          ← {t('common.back')}
                        </Button>
                        {[...Array(totalPages)].map((_, i) => (
                          <button
                            key={i}
                            onClick={() => setPage(i + 1)}
                            className={`rounded-xl px-4 py-2 text-xs font-bold transition-all cursor-pointer ${
                              page === i + 1
                                ? 'bg-primary-600 text-white shadow-sm shadow-primary-500/10'
                                : 'border border-gray-200 bg-white/50 text-gray-600 hover:bg-gray-100'
                            }`}
                          >
                            {i + 1}
                          </button>
                        ))}
                        <Button
                          variant="outline"
                          size="sm"
                          disabled={page >= totalPages}
                          onClick={() => setPage((p) => p - 1)}
                          className="rounded-xl"
                        >
                          {t('common.next')} →
                        </Button>
                      </div>
                    )}
                  </motion.div>
                </AnimatePresence>
              )}
            </div>
          </div>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default SearchPage;
