import React, { useEffect, useState } from 'react';
import { Navigate, useNavigate, useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Input } from '../../shared/ui/Input';
import { Button } from '../../shared/ui/Button';
import { Spinner } from '../../shared/ui/Spinner';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useProperty, useUpdateProperty } from '../../shared/api/apiHooks';
import { ArrowLeft, Save } from 'lucide-react';
import { motion } from 'framer-motion';

const AMENITY_OPTIONS = [
  { id: 1, code: 'wifi', label: 'Wi-Fi' },
  { id: 2, code: 'hot_water', label: 'Горячая вода' },
  { id: 3, code: 'parking', label: 'Парковка' },
  { id: 4, code: 'meals', label: 'Питание включено' },
  { id: 5, code: 'heating', label: 'Отопление' },
];

export const PartnerEditListingPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();
  const navigate = useNavigate();

  const { data: property, isLoading } = useProperty(id || '');
  const { mutateAsync: updateProperty, isPending: isSaving } = useUpdateProperty();
  const [error, setError] = useState('');

  const [form, setForm] = useState<{
    titleRu: string;
    titleEn: string;
    titleTj: string;
    descRu: string;
    descEn: string;
    descTj: string;
    pricePerNight: string;
    currency: string;
    capacity: number;
    minNights: number;
    cancellationPolicy: string;
    amenityIds: number[];
  } | null>(null);

  useEffect(() => {
    if (property) {
      setForm({
        titleRu: property.title?.ru || '',
        titleEn: property.title?.en || '',
        titleTj: property.title?.tj || '',
        descRu: property.description?.ru || '',
        descEn: property.description?.en || '',
        descTj: property.description?.tj || '',
        pricePerNight: String(property.pricePerNight || ''),
        currency: property.currency || 'TJS',
        capacity: property.capacity || 2,
        minNights: property.minNights || 1,
        cancellationPolicy: property.cancellationPolicy || 'Moderate',
        amenityIds: property.amenities?.map((a) => a.id) || [],
      });
    }
  }, [property]);

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <span className="text-xs font-bold text-gray-400 uppercase tracking-wider animate-pulse">Загружаем данные...</span>
      </div>
    </div>
  );

  if (!form) return null;

  const toggleAmenity = (amenityId: number) => {
    setForm((f) => {
      if (!f) return null;
      return {
        ...f,
        amenityIds: f.amenityIds.includes(amenityId)
          ? f.amenityIds.filter((a) => a !== amenityId)
          : [...f.amenityIds, amenityId],
      };
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    try {
      await updateProperty({
        id: id || '',
        title: { ru: form.titleRu, en: form.titleEn, tj: form.titleTj },
        description: { ru: form.descRu, en: form.descEn, tj: form.descTj },
        pricePerNight: Number(form.pricePerNight),
        currency: form.currency,
        capacity: Number(form.capacity),
        minNights: Number(form.minNights),
        cancellationPolicy: form.cancellationPolicy,
      });
      navigate('/partner/dashboard');
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'Ошибка при сохранении');
    }
  };

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-2xl px-6 py-12">

          <div className="mb-8 flex items-center justify-between border-b border-gray-100 pb-4">
            <div>
              <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2.5">
                Редактировать объявление
              </h1>
              <p className="mt-1.5 text-xs font-bold text-gray-400 uppercase tracking-wider">Изменение данных объекта</p>
            </div>
            <Link to="/partner/dashboard" className="text-xs font-bold text-gray-400 hover:text-gray-650 transition-colors uppercase tracking-wider flex items-center gap-1">
              <ArrowLeft size={14} /> Назад
            </Link>
          </div>

          <form onSubmit={handleSubmit} className="space-y-6">

            {/* Titles */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Название</h2>
              <Input
                label="Название (RU)"
                value={form.titleRu}
                onChange={(e) => setForm((f) => f && ({ ...f, titleRu: e.target.value }))}
              />
              <Input
                label="Name (EN)"
                value={form.titleEn}
                onChange={(e) => setForm((f) => f && ({ ...f, titleEn: e.target.value }))}
              />
            </div>

            {/* Descriptions */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Описание</h2>
              <div className="flex flex-col gap-1.5">
                <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">Описание (RU)</label>
                <textarea
                  value={form.descRu}
                  onChange={(e) => setForm((f) => f && ({ ...f, descRu: e.target.value }))}
                  rows={3}
                  className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 resize-none text-gray-755 transition-all"
                />
              </div>
            </div>

            {/* Pricing / Capacity */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Цены и Вместимость</h2>
              <div className="grid grid-cols-2 gap-4">
                <Input
                  label="Цена за ночь"
                  type="number"
                  value={form.pricePerNight}
                  onChange={(e) => setForm((f) => f && ({ ...f, pricePerNight: e.target.value }))}
                />
                <Input
                  label="Вместимость"
                  type="number"
                  value={form.capacity}
                  onChange={(e) => setForm((f) => f && ({ ...f, capacity: Number(e.target.value) }))}
                />
              </div>
            </div>

            {/* Amenities */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium">
              <h2 className="mb-4 text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Удобства</h2>
              <div className="flex flex-wrap gap-2">
                {AMENITY_OPTIONS.map((a) => {
                  const isChecked = form.amenityIds.includes(a.id);
                  return (
                    <button
                      key={a.id}
                      type="button"
                      onClick={() => toggleAmenity(a.id)}
                      className={`rounded-full border px-4 py-2 text-xs font-bold transition-all cursor-pointer ${
                        isChecked
                          ? 'border-primary-500 bg-primary-50/50 text-primary-700'
                          : 'border-gray-200 text-gray-600 hover:bg-gray-50/50'
                      }`}
                    >
                      {a.label}
                    </button>
                  );
                })}
              </div>
            </div>

            {error && (
              <div className="rounded-2xl bg-rose-50 border border-rose-250/30 p-4 text-xs font-bold text-rose-700">
                {error}
              </div>
            )}

            <div className="flex gap-4">
              <Button
                type="submit"
                isLoading={isSaving}
                className="flex-1 h-12 rounded-2xl font-bold flex items-center justify-center gap-1.5"
              >
                <Save size={16} />
                Сохранить изменения
              </Button>
              <Link to="/partner/dashboard" className="flex-1">
                <Button type="button" variant="outline" className="w-full h-12 rounded-2xl font-bold">
                  {t('common.cancel')}
                </Button>
              </Link>
            </div>
          </form>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default PartnerEditListingPage;
