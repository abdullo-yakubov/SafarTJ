import React from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { StarRating } from '../../../shared/ui/StarRating';
import { Badge } from '../../../shared/ui/Badge';
import { formatPriceShort } from '../../../shared/lib/utils/formatPrice';
import { Property } from '../../../shared/api/types';
import { Heart } from 'lucide-react';
import { motion } from 'framer-motion';

const regionNames: Record<number, string> = { 1: 'Душанбе', 2: 'ГБАО', 3: 'Согдийская', 4: 'Хатлон', 5: 'РРП' };

interface PropertyCardProps {
  property: Property;
  onFavoriteToggle?: (id: string, isFav: boolean) => void;
  isFavorite?: boolean;
}

export const PropertyCard: React.FC<PropertyCardProps> = ({
  property,
  onFavoriteToggle,
  isFavorite = false,
}) => {
  const { i18n, t } = useTranslation();
  const lang = i18n.language || 'ru';

  const title = property.title?.[lang as 'ru' | 'en' | 'tj'] || property.title?.ru || property.title?.en || 'Без названия';
  const coverPhoto = property.photos?.find((p) => p.isCover)?.url || property.photos?.[0]?.url || 'https://picsum.photos/seed/default/400/300';
  const region = regionNames[property.regionId] || '';

  return (
    <motion.article
      initial={{ opacity: 0, y: 15 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, margin: '-50px' }}
      transition={{ duration: 0.4 }}
      className="group flex flex-col rounded-[24px] p-3 glass-card hover:bg-white/90"
    >
      <div className="relative aspect-[4/3] rounded-[20px] overflow-hidden bg-gray-50 border border-gray-100/50">
        <Link to={`/properties/${property.id}`} className="block w-full h-full">
          <img
            src={coverPhoto}
            alt={title}
            className="h-full w-full object-cover group-hover:scale-[1.03] transition-transform duration-500 ease-out"
            loading="lazy"
          />
        </Link>
        <Badge status={property.type} label={t(`property.type_${property.type}`)} className="absolute left-3 top-3 shadow-sm bg-white/90 backdrop-blur-md" />

        {onFavoriteToggle && (
          <motion.button
            whileTap={{ scale: 0.9 }}
            onClick={(e) => {
              e.preventDefault();
              onFavoriteToggle(property.id, isFavorite);
            }}
            className="absolute right-3 top-3 h-8 w-8 rounded-full flex items-center justify-center bg-white/90 backdrop-blur-md shadow-sm border border-gray-100 hover:bg-white transition-colors cursor-pointer"
            aria-label={isFavorite ? t('property.remove_favorite') : t('property.add_favorite')}
          >
            <Heart size={15} className={isFavorite ? 'fill-rose-500 stroke-rose-500' : 'text-gray-550'} />
          </motion.button>
        )}
      </div>

      <div className="p-3 pt-4 flex-1 flex flex-col gap-2">
        <div className="flex-1 min-w-0">
          <Link to={`/properties/${property.id}`} className="hover:text-primary-600 transition-colors">
            <h3 className="font-bold text-gray-900 leading-snug tracking-tight text-base group-hover:text-primary-600 transition-colors">{title}</h3>
          </Link>
          <p className="text-xs font-semibold text-gray-400 mt-1 flex items-center gap-1.5">{region}</p>
        </div>

        <div className="flex items-center justify-between border-t border-gray-100/50 pt-3 mt-1 w-full">
          <StarRating rating={property.ratingAvg} count={property.reviewsCount} />
          <div className="flex flex-col items-end">
            <span className="text-sm font-bold text-primary-600">
              {formatPriceShort(property.pricePerNight)}
            </span>
            <span className="text-[10px] font-bold text-gray-400 uppercase tracking-wider">
              / {t('property.per_night')}
            </span>
          </div>
        </div>
      </div>
    </motion.article>
  );
};

export default PropertyCard;
