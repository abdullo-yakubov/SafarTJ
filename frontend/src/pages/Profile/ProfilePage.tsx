import React, { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Navigate, Link } from 'react-router-dom';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Spinner } from '../../shared/ui/Spinner';
import { Input } from '../../shared/ui/Input';
import { Button } from '../../shared/ui/Button';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useUpdateProfile } from '../../shared/api/apiHooks';
import { toast } from '../../shared/ui/Toast';
import { motion } from 'framer-motion';
import { User, Settings, Shield, Mail, Phone, Calendar } from 'lucide-react';

export const ProfilePage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated, user } = useAuth();
  const [editing, setEditing] = useState(false);

  const [form, setForm] = useState({
    firstName: user?.firstName || '',
    lastName: user?.lastName || '',
    preferredLanguage: user?.preferredLanguage || 'ru',
  });

  const { mutateAsync: updateProfile, isPending: updating } = useUpdateProfile();

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  const displayUser = user || { firstName: '', lastName: '', email: '', preferredLanguage: 'ru', countryCode: '' };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await updateProfile({
        firstName: form.firstName,
        lastName: form.lastName,
        preferredLanguage: form.preferredLanguage,
      });
      toast.success('Профиль успешно обновлен!');
      setEditing(false);
    } catch (err) {
      toast.error('Ошибка при обновлении профиля');
    }
  };

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-2xl px-6 py-14">
          <div className="mb-8 flex items-center justify-between border-b border-gray-100 pb-4">
            <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2.5">
              <User className="text-primary-600" size={24} />
              {t('profile.title')}
            </h1>
            <div className="flex gap-2">
              <Link to="/profile/bookings" className="text-xs font-bold text-gray-400 hover:text-primary-600 transition-colors uppercase tracking-wider">Бронирования</Link>
              <span className="text-gray-200">•</span>
              <Link to="/profile/favorites" className="text-xs font-bold text-gray-400 hover:text-primary-600 transition-colors uppercase tracking-wider">Избранное</Link>
            </div>
          </div>

          <motion.div
            initial={{ opacity: 0, y: 15 }}
            animate={{ opacity: 1, y: 0 }}
            className="rounded-[32px] border border-gray-150 bg-white p-6 md:p-8 shadow-premium"
          >
            {/* Avatar + name */}
            <div className="flex items-center gap-4 mb-8">
              <div className="flex h-16 w-16 items-center justify-center rounded-full bg-gradient-to-tr from-primary-600 to-primary-400 text-2xl font-bold text-white shadow-sm shadow-primary-500/10">
                {displayUser.firstName?.[0] || displayUser.email?.[0]?.toUpperCase() || 'U'}
              </div>
              <div>
                <p className="text-lg font-black text-gray-900 leading-tight">
                  {displayUser.firstName || 'Пользователь'} {displayUser.lastName}
                </p>
                <p className="text-sm font-semibold text-gray-400 mt-1 flex items-center gap-1">
                  <Mail size={12} />
                  {displayUser.email}
                </p>
              </div>
            </div>

            {!editing ? (
              <div className="space-y-4 font-semibold">
                <div className="flex justify-between items-center text-sm py-2 border-b border-gray-50">
                  <span className="text-gray-450">{t('auth.first_name')}</span>
                  <span className="text-gray-800">{displayUser.firstName || '—'}</span>
                </div>
                <div className="flex justify-between items-center text-sm py-2 border-b border-gray-50">
                  <span className="text-gray-450">{t('auth.last_name')}</span>
                  <span className="text-gray-800">{displayUser.lastName || '—'}</span>
                </div>
                <div className="flex justify-between items-center text-sm py-2 border-b border-gray-50">
                  <span className="text-gray-450">{t('auth.email')}</span>
                  <span className="text-gray-800">{displayUser.email || '—'}</span>
                </div>
                <div className="flex justify-between items-center text-sm py-2 border-b border-gray-50">
                  <span className="text-gray-450">{t('auth.phone')}</span>
                  <span className="text-gray-800">{displayUser.phone || '—'}</span>
                </div>
                <div className="flex justify-between items-center text-sm py-2 border-b border-gray-50">
                  <span className="text-gray-450">{t('auth.preferred_language')}</span>
                  <span className="text-gray-800 uppercase bg-gray-100/50 px-2 py-0.5 rounded-md text-xs">{displayUser.preferredLanguage || 'ru'}</span>
                </div>

                <Button
                  onClick={() => {
                    setForm({
                      firstName: displayUser.firstName || '',
                      lastName: displayUser.lastName || '',
                      preferredLanguage: displayUser.preferredLanguage || 'ru',
                    });
                    setEditing(true);
                  }}
                  className="mt-6 w-full h-12 rounded-2xl font-bold"
                >
                  {t('profile.edit_profile')}
                </Button>
              </div>
            ) : (
              <form onSubmit={handleSave} className="space-y-4">
                <div className="flex gap-4">
                  <Input
                    label={t('auth.first_name')}
                    value={form.firstName}
                    onChange={(e) => setForm((f) => ({ ...f, firstName: e.target.value }))}
                  />
                  <Input
                    label={t('auth.last_name')}
                    value={form.lastName}
                    onChange={(e) => setForm((f) => ({ ...f, lastName: e.target.value }))}
                  />
                </div>

                <div className="flex flex-col gap-1.5">
                  <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{t('auth.preferred_language')}</label>
                  <select
                    value={form.preferredLanguage}
                    onChange={(e) => setForm((f) => ({ ...f, preferredLanguage: e.target.value }))}
                    className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all text-gray-700 cursor-pointer"
                  >
                    <option value="ru">Русский</option>
                    <option value="en">English</option>
                    <option value="tj">Тоҷикӣ</option>
                  </select>
                </div>

                <div className="flex gap-3 pt-4">
                  <Button type="submit" isLoading={updating} className="flex-1 h-12 rounded-2xl font-bold">
                    {t('common.save')}
                  </Button>
                  <Button type="button" variant="outline" onClick={() => setEditing(false)} className="flex-1 h-12 rounded-2xl font-bold">
                    {t('common.cancel')}
                  </Button>
                </div>
              </form>
            )}
          </motion.div>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default ProfilePage;
