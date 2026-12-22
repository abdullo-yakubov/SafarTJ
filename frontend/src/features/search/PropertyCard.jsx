import { Link } from 'react-router-dom';
import { AMENITIES, PROPERTY_TYPES } from '../../shared/lib/mockData';

const TYPE_GRADIENTS = {
  GuestHouse: 'linear-gradient(135deg, #2D6A4F 0%, #52B788 100%)',
  Hotel: 'linear-gradient(135deg, #1d4ed8 0%, #60a5fa 100%)',
  Hostel: 'linear-gradient(135deg, #7c3aed 0%, #c084fc 100%)',
  YurtCamp: 'linear-gradient(135deg, #c2410c 0%, #fb923c 100%)',
};

const TYPE_BADGE_COLORS = {
  GuestHouse: { bg: '#d1fae5', text: '#065f46' },
  Hotel: { bg: '#dbeafe', text: '#1e40af' },
  Hostel: { bg: '#ede9fe', text: '#5b21b6' },
  YurtCamp: { bg: '#ffedd5', text: '#9a3412' },
};

const amenityMap = Object.fromEntries(AMENITIES.map((a) => [a.value, a]));

export default function PropertyCard({ property, viewMode = 'list' }) {
  const typeLabel = PROPERTY_TYPES.find((t) => t.value === property.type)?.label || property.type;
  const badgeColor = TYPE_BADGE_COLORS[property.type] || { bg: '#f3f4f6', text: '#374151' };
  const gradient = TYPE_GRADIENTS[property.type] || TYPE_GRADIENTS.Hotel;
  const shownAmenities = property.amenities?.slice(0, 4) || [];

  if (viewMode === 'grid') {
    return (
      <article className="group rounded-xl border border-gray-200 bg-white shadow-sm hover:shadow-md transition-shadow overflow-hidden flex flex-col">
        {/* Image area */}
        <div
          className="relative h-44 flex-shrink-0 flex items-center justify-center"
          style={{ background: gradient }}
        >
          <span className="text-white text-4xl opacity-60">
            {property.type === 'YurtCamp' ? '⛺' : property.type === 'Hostel' ? '🏠' : property.type === 'Hotel' ? '🏨' : '🏡'}
          </span>
          <span
            className="absolute top-2 left-2 text-xs font-medium px-2 py-0.5 rounded-full"
            style={{ backgroundColor: badgeColor.bg, color: badgeColor.text }}
          >
            {typeLabel}
          </span>
        </div>

        {/* Info */}
        <div className="p-3 flex flex-col flex-1">
          <h3 className="font-semibold text-gray-900 text-sm leading-snug line-clamp-2 mb-1">
            {property.title}
          </h3>
          <p className="text-xs text-gray-500 mb-2">📍 {property.region}</p>

          {shownAmenities.length > 0 && (
            <div className="flex flex-wrap gap-1 mb-2">
              {shownAmenities.map((key) => (
                <span key={key} className="text-xs bg-gray-100 rounded px-1.5 py-0.5" title={amenityMap[key]?.label}>
                  {amenityMap[key]?.icon || key}
                </span>
              ))}
            </div>
          )}

          <div className="mt-auto flex items-center justify-between pt-2 border-t border-gray-100">
            <span className="text-xs text-gray-600">
              ⭐ {property.rating} · {property.reviewCount} отз.
            </span>
            <span className="text-sm font-bold" style={{ color: '#2D6A4F' }}>
              {property.pricePerNight} TJS
            </span>
          </div>

          <Link
            to={`/properties/${property.id}`}
            className="mt-2 block text-center text-xs font-medium text-white rounded-lg py-1.5 transition-opacity hover:opacity-90"
            style={{ backgroundColor: '#2D6A4F' }}
          >
            Смотреть
          </Link>
        </div>
      </article>
    );
  }

  // List (horizontal) view — default
  return (
    <article className="group rounded-xl border border-gray-200 bg-white shadow-sm hover:shadow-md transition-shadow overflow-hidden flex">
      {/* Left: image placeholder */}
      <div
        className="relative flex-shrink-0 w-48 sm:w-52 flex items-center justify-center"
        style={{ background: gradient, minHeight: '140px' }}
      >
        <span className="text-white text-5xl opacity-60">
          {property.type === 'YurtCamp' ? '⛺' : property.type === 'Hostel' ? '🏠' : property.type === 'Hotel' ? '🏨' : '🏡'}
        </span>
        <span
          className="absolute top-2 left-2 text-xs font-medium px-2 py-0.5 rounded-full"
          style={{ backgroundColor: badgeColor.bg, color: badgeColor.text }}
        >
          {typeLabel}
        </span>
      </div>

      {/* Right: info */}
      <div className="flex flex-col flex-1 p-3 sm:p-4 min-w-0">
        <div className="flex-1">
          <h3 className="font-semibold text-gray-900 text-base leading-snug mb-0.5 group-hover:text-[#2D6A4F] transition-colors">
            {property.title}
          </h3>
          <p className="text-sm text-gray-500 mb-2">📍 {property.region}</p>

          {shownAmenities.length > 0 && (
            <div className="flex flex-wrap gap-1.5 mb-3">
              {shownAmenities.map((key) => (
                <span
                  key={key}
                  className="inline-flex items-center gap-1 text-xs bg-gray-100 rounded-full px-2 py-0.5 text-gray-600"
                  title={amenityMap[key]?.label}
                >
                  <span>{amenityMap[key]?.icon}</span>
                  <span className="hidden sm:inline">{amenityMap[key]?.label}</span>
                </span>
              ))}
            </div>
          )}
        </div>

        {/* Bottom row */}
        <div className="flex items-center justify-between gap-2 flex-wrap pt-2 border-t border-gray-100">
          <span className="text-sm text-gray-600">
            ⭐ <strong>{property.rating}</strong>
            <span className="text-gray-400 ml-1">· {property.reviewCount} отзывов</span>
          </span>

          <div className="flex items-center gap-3">
            <div className="text-right">
              <span className="text-lg font-bold" style={{ color: '#2D6A4F' }}>
                {property.pricePerNight}
              </span>
              <span className="text-sm text-gray-500"> TJS/ночь</span>
            </div>
            <Link
              to={`/properties/${property.id}`}
              className="text-sm font-medium text-white rounded-lg px-3 py-1.5 transition-opacity hover:opacity-90 whitespace-nowrap"
              style={{ backgroundColor: '#2D6A4F' }}
            >
              Смотреть
            </Link>
          </div>
        </div>
      </div>
    </article>
  );
}
