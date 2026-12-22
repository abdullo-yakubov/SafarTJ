import React from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { StarRating } from '../../../shared/ui/StarRating';
import { formatPriceShort } from '../../../shared/lib/utils/formatPrice';
import { Tour } from '../../../shared/api/types';
import { Users } from 'lucide-react';
import { motion } from 'framer-motion';

interface TourCardProps {
  tour: Tour;
}

export const TourCard: React.FC<TourCardProps> = ({ tour }) => {
  const { i18n, t } = useTranslation();
  const lang = i18n.language || 'ru';

  const title = tour.title?.[lang as 'ru' | 'en' | 'tj'] || tour.title?.ru || tour.title?.en || 'Тур';
  const cover = tour.coverPhotoUrl || 'https://picsum.photos/seed/tour/400/300';

  return (
    <motion.article
      initial={{ opacity: 0, y: 15 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, margin: '-50px' }}
      transition={{ duration: 0.4 }}
      className="group flex flex-col rounded-[24px] p-3 glass-card hover:bg-white/90"
    >
      <div className="relative aspect-[4/3] rounded-[20px] overflow-hidden bg-gray-50 border border-gray-100/50">
        <Link to={`/tours/${tour.id}`} className="block w-full h-full">
          <img
            src={cover}
            alt={title}
            className="h-full w-full object-cover group-hover:scale-[1.03] transition-transform duration-500 ease-out"
            loading="lazy"
          />
        </Link>
        <span className="absolute left-3 top-3 rounded-full bg-white/95 backdrop-blur-md px-3 py-1 text-xs font-bold text-gray-700 shadow-sm border border-gray-100">
          {tour.durationDays} {t('common.days')}
        </span>
      </div>

      <div className="p-3 pt-4 flex-1 flex flex-col gap-2">
        <div className="flex-1 min-w-0">
          <Link to={`/tours/${tour.id}`} className="hover:text-primary-600 transition-colors">
            <h3 className="font-bold text-gray-900 leading-snug tracking-tight text-base group-hover:text-primary-600 transition-colors line-clamp-2">{title}</h3>
          </Link>
          <div className="flex items-center gap-4 text-xs font-semibold text-gray-400 mt-2">
            <span className="flex items-center gap-1">
              <Users size={12} />
              {tour.minGroupSize}–{tour.maxGroupSize} чел.
            </span>
          </div>
        </div>

        <div className="flex items-center justify-between border-t border-gray-100/50 pt-3 mt-1 w-full">
          <StarRating rating={tour.ratingAvg} />
          <div className="flex flex-col items-end">
            <span className="text-sm font-bold text-primary-600">
              {formatPriceShort(tour.pricePerPerson)}
            </span>
            <span className="text-[10px] font-bold text-gray-400 uppercase tracking-wider">
              / {t('common.per_person')}
            </span>
          </div>
        </div>
      </div>
    </motion.article>
  );
};

export default TourCard;
