import React from 'react';
import { Star } from 'lucide-react';

interface StarRatingProps {
  rating?: number;
  count?: number;
  size?: 'sm' | 'md';
  className?: string;
}

export const StarRating: React.FC<StarRatingProps> = ({
  rating = 0,
  count,
  size = 'sm',
  className = '',
}) => {
  const sizeCls = size === 'sm' ? 14 : 18;

  return (
    <div className={`flex items-center gap-1.5 ${className}`} aria-label={`${rating} stars`}>
      <div className="flex items-center">
        {[1, 2, 3, 4, 5].map((star) => (
          <Star
            key={star}
            size={sizeCls}
            className={`${star <= Math.round(rating) ? 'text-amber-400 fill-amber-400' : 'text-gray-200 fill-gray-200'}`}
          />
        ))}
      </div>
      <span className="text-sm font-bold text-gray-800">{Number(rating).toFixed(1)}</span>
      {count !== undefined && <span className="text-xs font-semibold text-gray-400">({count})</span>}
    </div>
  );
};

export default StarRating;
