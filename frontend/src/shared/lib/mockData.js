export const MOCK_PROPERTIES = [
  { id: '1', title: 'Памирский гостевой дом', region: 'Хорог', type: 'GuestHouse', pricePerNight: 120, currency: 'TJS', rating: 4.8, reviewCount: 23, amenities: ['wifi', 'breakfast', 'parking'], capacity: 4 },
  { id: '2', title: 'Юрточный лагерь Мургаб', region: 'Мургаб', type: 'YurtCamp', pricePerNight: 80, currency: 'TJS', rating: 4.6, reviewCount: 17, amenities: ['breakfast', 'hotwater'], capacity: 6 },
  { id: '3', title: 'Фанские горы Хостел', region: 'Пенджикент', type: 'Hostel', pricePerNight: 50, currency: 'TJS', rating: 4.3, reviewCount: 41, amenities: ['wifi', 'kitchen'], capacity: 8 },
  { id: '4', title: 'Душанбе Сити Отель', region: 'Душанбе', type: 'Hotel', pricePerNight: 350, currency: 'TJS', rating: 4.7, reviewCount: 89, amenities: ['wifi', 'parking', 'breakfast', 'ac'], capacity: 2 },
  { id: '5', title: 'Ваханский гостевой дом', region: 'Ишкашим', type: 'GuestHouse', pricePerNight: 100, currency: 'TJS', rating: 4.9, reviewCount: 12, amenities: ['breakfast', 'hotwater'], capacity: 3 },
  { id: '6', title: 'Искандеркуль База', region: 'Айни', type: 'GuestHouse', pricePerNight: 90, currency: 'TJS', rating: 4.5, reviewCount: 28, amenities: ['wifi', 'kitchen', 'parking'], capacity: 10 },
  { id: '7', title: 'Согд Палас', region: 'Худжанд', type: 'Hotel', pricePerNight: 280, currency: 'TJS', rating: 4.4, reviewCount: 56, amenities: ['wifi', 'parking', 'ac', 'pool'], capacity: 2 },
  { id: '8', title: 'Ромит Кемпинг', region: 'Душанбе', type: 'YurtCamp', pricePerNight: 60, currency: 'TJS', rating: 4.2, reviewCount: 9, amenities: ['kitchen'], capacity: 15 },
];

export const REGIONS = ['Все регионы', 'Душанбе', 'Хорог', 'Мургаб', 'Ишкашим', 'Пенджикент', 'Худжанд', 'Айни'];

export const MOCK_REGIONS = [
  { id: '1', name: 'Душанбе', emoji: '🏙️', count: 42 },
  { id: '2', name: 'Хорог', emoji: '🏔️', count: 28 },
  { id: '3', name: 'Мургаб', emoji: '🌄', count: 15 },
  { id: '4', name: 'Фанские горы', emoji: '⛰️', count: 19 },
  { id: '5', name: 'Ваханская долина', emoji: '🌿', count: 8 },
  { id: '6', name: 'Пенджикент', emoji: '🏛️', count: 23 },
];

export const PROPERTY_TYPES = [
  { value: 'GuestHouse', label: 'Гостевой дом' },
  { value: 'Hostel', label: 'Хостел' },
  { value: 'Hotel', label: 'Отель' },
  { value: 'YurtCamp', label: 'Юрточный лагерь' },
];

export const AMENITIES = [
  { value: 'wifi', label: 'Wi-Fi', icon: '📶' },
  { value: 'breakfast', label: 'Завтрак включён', icon: '🍳' },
  { value: 'parking', label: 'Парковка', icon: '🚗' },
  { value: 'hotwater', label: 'Горячая вода', icon: '🚿' },
  { value: 'kitchen', label: 'Кухня', icon: '🍴' },
  { value: 'ac', label: 'Кондиционер', icon: '❄️' },
  { value: 'pool', label: 'Бассейн', icon: '🏊' },
];
