import React, { useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { PropertyGallery } from '../../features/properties/components/PropertyGallery';
import { BookingPanel } from '../../features/properties/components/BookingPanel';
import { PropertyCard } from '../../entities/property';
import { ReviewCard } from '../../features/reviews/components/ReviewCard';
import { MapView } from '../../features/map/components/MapView';
import { StarRating } from '../../shared/ui/StarRating';
import { Badge } from '../../shared/ui/Badge';
import { Spinner } from '../../shared/ui/Spinner';
import { useProperty, useProperties, usePropertyReviews } from '../../shared/api/apiHooks';
import { ArrowLeft, MapPin, Sparkles } from 'lucide-react';

const regionNames: Record<number, string> = { 1: 'Душанбе', 2: 'ГБАО', 3: 'Согдийская', 4: 'Хатлон', 5: 'РРП' };

export const PropertyDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { t, i18n } = useTranslation();
  const lang = i18n.language || 'ru';
  const [expanded, setExpanded] = useState(false);

  const { data: property, isLoading, error } = useProperty(id || '');
  const { data: reviewsData } = usePropertyReviews(id || '');
  const { data: similarData } = useProperties({ pageSize: 4, page: 1 });

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем детали...</span>
      </div>
    </div>
  );

  if (error || !property) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-4 text-center p-6">
        <span className="text-5xl">🏔️</span>
        <h2 className="text-xl font-bold text-gray-800">Объект размещения не найден</h2>
        <p className="text-sm font-semibold text-gray-450">Запрашиваемый вами объект размещения отсутствует или удален.</p>
        <Link to="/search" className="inline-flex items-center gap-2 text-sm font-bold text-primary-600 hover:text-primary-700">
          <ArrowLeft size={16} /> Назад к списку
        </Link>
      </div>
    </div>
  );

  const title = property.title?.[lang as 'ru' | 'en' | 'tj'] || property.title?.ru || '';
  const description = property.description?.[lang as 'ru' | 'en' | 'tj'] || property.description?.ru || '';
  const reviews = reviewsData?.items || [];
  const similar = (similarData?.items || []).filter((p) => p.id !== id).slice(0, 4);
  const marker = property.geom ? [{ lat: property.geom.coordinates[1], lng: property.geom.coordinates[0], label: title }] : [];

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1 pb-24 lg:pb-12">
        <div className="mx-auto max-w-7xl px-6 py-8">

          {/* Breadcrumbs */}
          <nav className="mb-6 flex items-center gap-2 text-xs font-bold text-gray-400 uppercase tracking-wider" aria-label="breadcrumb">
            <Link to="/" className="hover:text-primary-600 transition-colors">Главная</Link>
            <span>/</span>
            <Link to="/search" className="hover:text-primary-600 transition-colors">{regionNames[property.regionId]}</Link>
            <span>/</span>
            <span className="text-gray-800 font-bold truncate max-w-[200px]">{title}</span>
          </nav>

          <PropertyGallery photos={property.photos || []} />

          <div className="mt-8 flex flex-col gap-8 lg:flex-row lg:items-start">
            {/* Left Content Column */}
            <div className="flex-1 min-w-0 flex flex-col gap-6">

              {/* Header Info */}
              <div className="border-b border-gray-100 pb-6">
                <div className="flex items-center gap-2 mb-2">
                  <Badge status={property.type} label={t(`property.type_${property.type}`)} className="bg-primary-50/50" />
                  <span className="text-xs font-bold text-gray-400 uppercase tracking-wider flex items-center gap-1">
                    <MapPin size={12} />
                    {regionNames[property.regionId]}
                  </span>
                </div>
                <h1 className="text-2xl md:text-3xl font-black text-gray-900 leading-tight tracking-tight">{title}</h1>
                <StarRating rating={property.ratingAvg} count={property.reviewsCount} className="mt-2.5" />
              </div>

              {/* Description */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-3 flex items-center gap-1.5">
                  <Sparkles size={16} className="text-primary-500" />
                  {t('property.description')}
                </h2>
                <p className={`text-sm font-medium text-gray-600 leading-relaxed ${!expanded ? 'line-clamp-4' : ''}`}>{description}</p>
                {description.length > 200 && (
                  <button onClick={() => setExpanded(!expanded)} className="mt-3 text-xs font-bold text-primary-600 hover:text-primary-700 cursor-pointer">
                    {expanded ? t('property.show_less') : t('property.show_more')}
                  </button>
                )}
              </div>

              {/* Amenities */}
              {property.amenities && property.amenities.length > 0 && (
                <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                  <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-4">{t('property.amenities')}</h2>
                  <div className="flex flex-wrap gap-2.5">
                    {property.amenities.map((a) => (
                      <span key={a.code} className="inline-flex items-center gap-1.5 rounded-full bg-gray-50 border border-gray-150 px-4 py-2 text-xs font-bold text-gray-600 shadow-inner">
                        ✓ {a.nameRu || a.code}
                      </span>
                    ))}
                  </div>
                </div>
              )}

              {/* Map/Location */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-2">{t('property.location')}</h2>
                <p className="text-sm font-semibold text-gray-400 mb-4">{property.addressText}</p>
                <div className="h-64 rounded-2xl overflow-hidden shadow-inner border border-gray-150">
                  <MapView markers={marker} center={marker[0] ? [marker[0].lng, marker[0].lat] : [68.78, 38.56]} zoom={12} />
                </div>
              </div>

              {/* Reviews */}
              <div className="bg-white rounded-[24px] border border-gray-150 p-6 shadow-premium" id="reviews">
                <h2 className="text-base font-extrabold text-gray-900 tracking-tight mb-5">
                  {t('property.reviews')} ({property.reviewsCount})
                </h2>
                {reviews.length > 0 ? (
                  <div className="flex flex-col gap-4">
                    {/* Average ratings */}
                    <div className="grid grid-cols-2 gap-4 rounded-2xl bg-gray-50 p-5 sm:grid-cols-4 border border-gray-150/40">
                      {[
                        ['ratingCleanliness', t('property.rating_cleanliness')],
                        ['ratingLocation', t('property.rating_location')],
                        ['ratingAccuracy', t('property.rating_accuracy')],
                        ['ratingHospitality', t('property.rating_hospitality')],
                      ].map(([key, label]) => {
                        const avg = reviews.reduce((s, r) => s + ((r as any)[key] || 0), 0) / reviews.length;
                        return (
                          <div key={key} className="flex flex-col gap-1.5">
                            <span className="text-[10px] font-bold text-gray-400 uppercase tracking-wider">{label}</span>
                            <div className="flex items-center gap-2">
                              <div className="h-1.5 flex-1 rounded-full bg-gray-200 overflow-hidden">
                                <div className="h-full rounded-full bg-primary-500" style={{ width: `${avg * 20}%` }} />
                              </div>
                              <span className="text-xs font-bold text-gray-700">{avg.toFixed(1)}</span>
                            </div>
                          </div>
                        );
                      })}
                    </div>
                    <div className="divide-y divide-gray-100">
                      {reviews.map((r) => <ReviewCard key={r.id} review={r} />)}
                    </div>
                  </div>
                ) : (
                  <p className="text-sm font-semibold text-gray-400 italic py-4">{t('property.no_reviews')}</p>
                )}
              </div>
            </div>

            {/* Right: Booking Panel Sidebar */}
            <div className="w-full lg:w-80 flex-shrink-0">
              <div className="hidden lg:block sticky top-24">
                <BookingPanel property={property} />
              </div>
            </div>
          </div>

          {/* Mobile Booking Bar */}
          <div className="fixed bottom-0 left-0 right-0 z-30 border-t border-gray-200/50 bg-white/90 backdrop-blur-md p-4 shadow-xl flex items-center justify-between lg:hidden">
            <div>
              <span className="text-lg font-black text-gray-900">{property.pricePerNight} сом.</span>
              <span className="text-xs font-bold text-gray-400"> / ночь</span>
            </div>
            <Link to={`/booking/${property.id}`} className="inline-flex items-center justify-center bg-primary-600 hover:bg-primary-700 text-white rounded-full px-6 py-3 text-sm font-bold shadow-sm shadow-primary-500/10 transition-all duration-300">
              {t('property.book_now')}
            </Link>
          </div>

          {/* Similar Properties */}
          {similar.length > 0 && (
            <section className="mt-14 border-t border-gray-100 pt-10">
              <h2 className="mb-6 text-xl font-extrabold text-gray-900 tracking-tight">{t('property.similar')}</h2>
              <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
                {similar.map((p) => <PropertyCard key={p.id} property={p} />)}
              </div>
            </section>
          )}
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default PropertyDetailPage;
