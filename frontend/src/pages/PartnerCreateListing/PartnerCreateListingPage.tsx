import React, { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Input } from '../../shared/ui/Input';
import { Button } from '../../shared/ui/Button';
import { Spinner } from '../../shared/ui/Spinner';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useCreateProperty } from '../../shared/api/apiHooks';
import { ArrowLeft, Save, Plus } from 'lucide-react';
import { motion } from 'framer-motion';

const AMENITY_OPTIONS = [
  { id: 1, code: 'wifi', label: 'Wi-Fi' },
  { id: 2, code: 'hot_water', label: 'Горячая вода' },
  { id: 3, code: 'parking', label: 'Парковка' },
  { id: 4, code: 'meals', label: 'Питание включено' },
  { id: 5, code: 'heating', label: 'Отопление' },
];

const PROPERTY_TYPES = ['GuestHouse', 'Hostel', 'Yurt', 'Hotel'];
const REGIONS = [
  { id: 1, name: 'Душанбе' },
  { id: 2, name: 'ГБАО' },
  { id: 3, name: 'Согдийская область' },
  { id: 4, name: 'Хатлон' },
  { id: 5, name: 'РРП' },
];
const CANCELLATION_POLICIES = ['Flexible', 'Moderate', 'Strict'];

export const PartnerCreateListingPage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const { mutateAsync: createProperty, isPending: isLoading } = useCreateProperty();
  const [error, setError] = useState('');

  const [form, setForm] = useState({
    type: 'GuestHouse',
    titleRu: '',
    titleEn: '',
    titleTj: '',
    descRu: '',
    descEn: '',
    descTj: '',
    regionId: 1,
    lat: '',
    lng: '',
    addressText: '',
    pricePerNight: '',
    currency: 'TJS',
    capacity: 2,
    minNights: 1,
    cancellationPolicy: 'Moderate',
    amenityIds: [] as number[],
  });

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  const toggleAmenity = (id: number) => {
    setForm((f) => ({
      ...f,
      amenityIds: f.amenityIds.includes(id)
        ? f.amenityIds.filter((a) => a !== id)
        : [...f.amenityIds, id],
    }));
  };

  const handleSubmit = async (e: React.FormEvent, submitForReview = false) => {
    e.preventDefault();
    setError('');
    if (!form.titleRu && !form.titleEn) {
      setError('Введите название хотя бы на одном языке');
      return;
    }
    if (!form.pricePerNight || Number(form.pricePerNight) <= 0) {
      setError('Укажите корректную цену');
      return;
    }
    if (!form.lat || !form.lng) {
      setError('Укажите координаты объекта (широта и долгота)');
      return;
    }

    try {
      await createProperty({
        type: form.type,
        title: { ru: form.titleRu, en: form.titleEn, tj: form.titleTj },
        description: { ru: form.descRu, en: form.descEn, tj: form.descTj },
        regionId: Number(form.regionId),
        lat: Number(form.lat),
        lng: Number(form.lng),
        addressText: form.addressText,
        pricePerNight: Number(form.pricePerNight),
        currency: form.currency,
        capacity: Number(form.capacity),
        minNights: Number(form.minNights),
        cancellationPolicy: form.cancellationPolicy,
        amenityIds: form.amenityIds,
      });
      navigate('/partner/dashboard');
    } catch (err: any) {
      setError(err?.response?.data?.detail || 'Ошибка при создании объявления');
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
                <Plus className="text-primary-600" size={24} />
                Создать объявление
              </h1>
              <p className="mt-1.5 text-xs font-bold text-gray-400 uppercase tracking-wider">Добавление объекта размещения</p>
            </div>
            <Link to="/partner/dashboard" className="text-xs font-bold text-gray-400 hover:text-gray-650 transition-colors uppercase tracking-wider flex items-center gap-1">
              <ArrowLeft size={14} /> Назад
            </Link>
          </div>

          <form onSubmit={(e) => handleSubmit(e, false)} className="space-y-6">

            {/* Property Type */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium">
              <h2 className="mb-4 text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Тип объекта</h2>
              <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
                {PROPERTY_TYPES.map((type) => {
                  const isSelected = form.type === type;
                  return (
                    <button
                      key={type}
                      type="button"
                      onClick={() => setForm((f) => ({ ...f, type }))}
                      className={`rounded-2xl border px-3 py-2.5 text-xs font-bold transition-all cursor-pointer ${
                        isSelected
                          ? 'border-primary-500 bg-primary-50/50 text-primary-700'
                          : 'border-gray-200 text-gray-600 hover:bg-gray-50/50'
                      }`}
                    >
                      {t(`property.type_${type}`)}
                    </button>
                  );
                })}
              </div>
            </div>

            {/* Titles */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Название</h2>
              <Input
                label="Название (RU)"
                value={form.titleRu}
                onChange={(e) => setForm((f) => ({ ...f, titleRu: e.target.value }))}
                placeholder="Гостевой дом у Памира"
              />
              <Input
                label="Name (EN)"
                value={form.titleEn}
                onChange={(e) => setForm((f) => ({ ...f, titleEn: e.target.value }))}
                placeholder="Pamir Guesthouse"
              />
            </div>

            {/* Descriptions */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Описание</h2>
              <div className="flex flex-col gap-1.5">
                <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">Описание (RU)</label>
                <textarea
                  value={form.descRu}
                  onChange={(e) => setForm((f) => ({ ...f, descRu: e.target.value }))}
                  rows={3}
                  className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 resize-none text-gray-750 transition-all"
                />
              </div>
            </div>

            {/* Location */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Адрес и Координаты</h2>
              <div className="flex flex-col gap-1.5">
                <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">Регион</label>
                <select
                  value={form.regionId}
                  onChange={(e) => setForm((f) => ({ ...f, regionId: Number(e.target.value) }))}
                  className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all text-gray-700 cursor-pointer"
                >
                  {REGIONS.map((r) => (
                    <option key={r.id} value={r.id}>{r.name}</option>
                  ))}
                </select>
              </div>
              <Input
                label="Адрес"
                value={form.addressText}
                onChange={(e) => setForm((f) => ({ ...f, addressText: e.target.value }))}
                placeholder="ул. Ленина, 12, Хорог"
              />
              <div className="grid grid-cols-2 gap-4">
                <Input
                  label="Широта (lat)"
                  value={form.lat}
                  onChange={(e) => setForm((f) => ({ ...f, lat: e.target.value }))}
                  placeholder="37.4899"
                />
                <Input
                  label="Долгота (lng)"
                  value={form.lng}
                  onChange={(e) => setForm((f) => ({ ...f, lng: e.target.value }))}
                  placeholder="71.5312"
                />
              </div>
            </div>

            {/* Pricing */}
            <div className="rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium space-y-4">
              <h2 className="text-sm font-extrabold text-gray-800 tracking-tight uppercase tracking-widest text-xs text-gray-400">Цены и Правила</h2>
              <div className="grid grid-cols-2 gap-4">
                <Input
                  label="Цена за ночь"
                  type="number"
                  value={form.pricePerNight}
                  onChange={(e) => setForm((f) => ({ ...f, pricePerNight: e.target.value }))}
                  placeholder="150"
                />
                <div className="flex flex-col gap-1.5">
                  <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">Валюта</label>
                  <select
                    value={form.currency}
                    onChange={(e) => setForm((f) => ({ ...f, currency: e.target.value }))}
                    className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all text-gray-700 cursor-pointer"
                  >
                    <option value="TJS">TJS</option>
                    <option value="USD">USD</option>
                    <option value="EUR">EUR</option>
                  </select>
                </div>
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
                isLoading={isLoading}
                className="flex-1 h-12 rounded-2xl font-bold flex items-center justify-center gap-1.5"
              >
                <Save size={16} />
                Сохранить черновик
              </Button>
              <Button
                type="button"
                variant="outline"
                disabled={isLoading}
                onClick={(e) => handleSubmit(e, true)}
                className="flex-1 h-12 rounded-2xl font-bold"
              >
                Отправить на модерацию
              </Button>
            </div>
          </form>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default PartnerCreateListingPage;
