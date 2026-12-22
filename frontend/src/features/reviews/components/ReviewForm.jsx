import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import Button from '../../../shared/ui/Button';
import { useCreateReviewMutation } from '../reviewsApi';

export default function ReviewForm({ bookingId, onSuccess }) {
  const { t } = useTranslation();
  const [createReview, { isLoading }] = useCreateReviewMutation();
  const [ratings, setRatings] = useState({ ratingCleanliness: 5, ratingLocation: 5, ratingAccuracy: 5, ratingHospitality: 5 });
  const [text, setText] = useState('');

  const criteria = [
    ['ratingCleanliness', t('property.rating_cleanliness')],
    ['ratingLocation', t('property.rating_location')],
    ['ratingAccuracy', t('property.rating_accuracy')],
    ['ratingHospitality', t('property.rating_hospitality')],
  ];

  const handleSubmit = async (e) => {
    e.preventDefault();
    await createReview({ bookingId, ...ratings, text }).unwrap();
    onSuccess?.();
  };

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4">
      {criteria.map(([key, label]) => (
        <div key={key} className="flex flex-col gap-1">
          <label className="text-sm font-medium text-gray-700">{label}: {ratings[key]}/5</label>
          <input
            type="range"
            min={1}
            max={5}
            value={ratings[key]}
            onChange={(e) => setRatings((r) => ({ ...r, [key]: Number(e.target.value) }))}
            className="accent-primary-600"
          />
        </div>
      ))}
      <div className="flex flex-col gap-1">
        <label className="text-sm font-medium text-gray-700">Текст отзыва</label>
        <textarea
          value={text}
          onChange={(e) => setText(e.target.value)}
          rows={4}
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm resize-none focus:outline-none focus:ring-2 focus:ring-primary-500"
          placeholder="Расскажите о вашем опыте..."
        />
      </div>
      {/* TODO: not implemented — see README */}
      <p className="text-xs text-gray-400 italic">Загрузка фото к отзыву — TODO: не реализовано, см. README</p>
      <Button type="submit" loading={isLoading}>Отправить отзыв</Button>
    </form>
  );
}
