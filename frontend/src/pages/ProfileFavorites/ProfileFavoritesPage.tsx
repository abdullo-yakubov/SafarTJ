import React from 'react';
import { Navigate, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { Spinner } from '../../shared/ui/Spinner';
import { PropertyCard } from '../../entities/property';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useUserFavorites, useRemoveFavorite } from '../../shared/api/apiHooks';
import { Button } from '../../shared/ui/Button';
import { toast } from '../../shared/ui/Toast';
import { Heart, Search } from 'lucide-react';
import { motion, AnimatePresence } from 'framer-motion';

export const ProfileFavoritesPage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();
  const { data: favorites = [], isLoading } = useUserFavorites();
  const { mutateAsync: removeFavorite } = useRemoveFavorite();

  if (!isAuthenticated) return <Navigate to="/login" replace />;

  const handleRemove = async (id: string) => {
    try {
      await removeFavorite(id);
      toast.success('Удалено из избранного');
    } catch (err) {
      toast.error('Не удалось удалить из избранного');
    }
  };

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-7xl px-6 py-12 flex flex-col">

          <div className="mb-8 flex items-center justify-between border-b border-gray-100 pb-4">
            <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight flex items-center gap-2.5">
              <Heart className="text-rose-500 fill-rose-500" size={24} />
              {t('profile.my_favorites')}
            </h1>
          </div>

          {isLoading ? (
            <div className="flex flex-col items-center justify-center py-20 gap-3">
              <Spinner size="lg" />
              <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Загружаем избранное...</span>
            </div>
          ) : favorites.length === 0 ? (
            <div className="flex flex-col items-center py-20 text-center bg-white rounded-[32px] border border-gray-150 p-8 shadow-premium max-w-md mx-auto w-full">
              <span className="text-5xl mb-4">❤️</span>
              <p className="text-sm font-bold text-gray-700">{t('profile.no_favorites')}</p>
              <Link to="/search" className="mt-6 w-full">
                <Button className="w-full rounded-2xl h-11 font-bold flex items-center justify-center gap-1.5">
                  <Search size={14} />
                  {t('nav.search')}
                </Button>
              </Link>
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
              <AnimatePresence>
                {favorites.map((fav) => (
                  <motion.div
                    key={fav.id}
                    layout
                    initial={{ opacity: 0, scale: 0.95 }}
                    animate={{ opacity: 1, scale: 1 }}
                    exit={{ opacity: 0, scale: 0.95 }}
                    className="relative"
                  >
                    {fav.property && (
                      <PropertyCard
                        property={fav.property}
                        isFavorite={true}
                        onFavoriteToggle={() => handleRemove(fav.property!.id)}
                      />
                    )}
                  </motion.div>
                ))}
              </AnimatePresence>
            </div>
          )}

        </div>
      </main>
      <Footer />
    </div>
  );
};

export default ProfileFavoritesPage;
