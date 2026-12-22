export type LangString = {
  ru?: string | null;
  en?: string | null;
  tj?: string | null;
};

export interface Photo {
  id: string;
  url: string;
  isCover: boolean;
  sortOrder: number;
}

export interface Amenity {
  id: number;
  code: string;
  icon?: string | null;
  nameRu?: string | null;
  nameEn?: string | null;
  nameTj?: string | null;
}

export interface GeoPoint {
  lat: number;
  lng: number;
}

export interface Property {
  id: string;
  partnerId: string;
  type: 'GuestHouse' | 'Hostel' | 'Yurt' | 'Hotel';
  title: LangString;
  description: LangString;
  regionId?: number | null;
  location?: GeoPoint | null;
  addressText?: string | null;
  pricePerNight: number;
  currency: string;
  capacity: number;
  minNights: number;
  cancellationPolicy: string;
  status: 'Draft' | 'Published' | 'Archived';
  ratingAvg: number;
  reviewsCount: number;
  photos: Photo[];
  amenities: Amenity[];
  coverPhotoUrl?: string | null;
  regionName?: string | null;
  createdAt: string;
}

export interface Tour {
  id: string;
  title: LangString;
  description: LangString;
  durationDays: number;
  pricePerPerson: number;
  minGroupSize: number;
  maxGroupSize: number;
  status: string;
  ratingAvg: number;
  reviewsCount: number;
  coverPhotoUrl?: string | null;
  includes?: string | null;
  excludes?: string | null;
}

export interface RoutePoint {
  lat: number;
  lng: number;
}

export interface Route {
  id: string;
  name: string;
  description: string;
  difficulty: 'Easy' | 'Medium' | 'Hard';
  estimatedDays: number;
  status: 'Open' | 'Caution' | 'Closed';
  coverPhotoUrl?: string | null;
  points: RoutePoint[];
}

export interface Location {
  id: string;
  name: string;
  type: 'GasStation' | 'BorderPost' | 'Medical' | 'Viewpoint' | 'Attraction';
  lat: number;
  lng: number;
  description?: string | null;
  verified: boolean;
}

export interface Author {
  firstName: string;
  lastName?: string | null;
  countryCode?: string | null;
  avatarUrl?: string | null;
}

export interface Review {
  id: string;
  bookingId: string;
  author: Author;
  ratingCleanliness: number;
  ratingLocation: number;
  ratingAccuracy: number;
  ratingHospitality: number;
  ratingOverall: number;
  text: string;
  createdAt: string;
  status: string;
}

// Matches backend LoginUserDto
export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName?: string | null;
  avatarUrl?: string | null;
  roles: string[];
}

// Matches backend UserProfileDto (from /users/me)
export interface UserProfile {
  id: string;
  email: string;
  phone?: string | null;
  firstName: string;
  lastName?: string | null;
  avatarUrl?: string | null;
  countryCode?: string | null;
  preferredLanguage: string;
  status: string;
  emailConfirmed: boolean;
  phoneConfirmed: boolean;
  roles: string[];
  createdAt: string;
}

// Matches backend BookingDto exactly
export interface Booking {
  id: string;
  bookingType: 'Property' | 'Tour';
  propertyId?: string | null;
  tourDepartureId?: string | null;
  touristId: string;
  checkIn?: string | null;   // DateOnly serialised as 'YYYY-MM-DD'
  checkOut?: string | null;
  guestsCount: number;
  totalPrice: number;
  currency: string;
  status: 'Pending' | 'Confirmed' | 'Completed' | 'Cancelled';
  holdExpiresAt?: string | null;
  guestComment?: string | null;
  createdAt: string;
}

export interface GbaoPermitApplication {
  id: string;
  userId: string;
  passportNumber: string;
  citizenship: string;
  plannedEntryDate: string;
  regionsRequested: string[];
  passportPhotoUrl: string;
  visaPhotoUrl?: string | null;
  status: 'Submitted' | 'Processing' | 'Approved' | 'Rejected';
  statusNotes?: string | null;
  createdAt: string;
}

export interface Favorite {
  id: string;
  propertyId?: string | null;
  tourId?: string | null;
  createdAt: string;
}

// ─────────────────────────────────────────────────────────────────────────────
// Auth request / response types
// ─────────────────────────────────────────────────────────────────────────────

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterTouristRequest {
  email: string;
  password: string;
  firstName: string;
  lastName?: string;
  preferredLanguage?: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshTokenExpiresAt: string;
  user: User;
}

export interface RefreshResponse {
  accessToken: string;
}

// ─────────────────────────────────────────────────────────────────────────────
// API pagination wrapper — matches backend PagedResult<T>
// ─────────────────────────────────────────────────────────────────────────────

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
