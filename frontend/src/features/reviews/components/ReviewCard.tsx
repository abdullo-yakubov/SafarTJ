import React from 'react';
import { useTranslation } from 'react-i18next';
import { StarRating } from '../../../shared/ui/StarRating';
import { formatDate } from '../../../shared/lib/utils/formatDate';
import { Review } from '../../../shared/api/types';

interface ReviewCardProps {
  review: Review;
}

export const ReviewCard: React.FC<ReviewCardProps> = ({ review }) => {
  const { t, i18n } = useTranslation();
  const author = review.author || {};

  return (
    <div className="border-b border-gray-100 py-6 last:border-0 flex flex-col gap-4">
      <div className="flex items-start gap-3 w-full">
        <img
          src={author.avatarUrl || `https://picsum.photos/seed/${author.firstName}/40/40`}
          alt={author.firstName}
          className="h-10 w-10 rounded-full object-cover border border-gray-150 shadow-sm"
        />
        <div className="flex-1 min-w-0">
          <p className="font-bold text-gray-900 leading-tight">{author.firstName} {author.lastName}</p>
          <p className="text-xs font-semibold text-gray-400 mt-1">{author.country} · {formatDate(review.createdAt, i18n.language)}</p>
        </div>
        <StarRating rating={review.ratingOverall} className="ml-auto" />
      </div>

      <div className="grid grid-cols-2 gap-3 text-sm sm:grid-cols-4 bg-gray-50/50 p-3 rounded-2xl border border-gray-150/40">
        {[
          ['ratingCleanliness', t('property.rating_cleanliness')],
          ['ratingLocation', t('property.rating_location')],
          ['ratingAccuracy', t('property.rating_accuracy')],
          ['ratingHospitality', t('property.rating_hospitality')],
        ].map(([key, label]) => {
          const val = (review as any)[key] || 0;
          return (
            <div key={key} className="flex flex-col gap-1">
              <span className="text-[10px] font-bold text-gray-400 uppercase tracking-wider">{label}</span>
              <div className="flex items-center gap-1.5 mt-0.5">
                <div className="h-1.5 flex-1 rounded-full bg-gray-200/70 overflow-hidden">
                  <div className="h-full rounded-full bg-primary-500" style={{ width: `${val * 20}%` }} />
                </div>
                <span className="text-xs font-bold text-gray-700">{val}</span>
              </div>
            </div>
          );
        })}
      </div>

      {review.text && <p className="text-sm font-semibold text-gray-600 leading-relaxed">{review.text}</p>}
    </div>
  );
};

export default ReviewCard;
