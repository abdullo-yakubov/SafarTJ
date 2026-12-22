import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from './apiClient';
import { Property, Tour, Route, Location, Review, User, Booking, GbaoPermitApplication } from './types';

// Pagination wrapper type
export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Filters for properties
export interface PropertyFilters {
  region?: string;
  type?: string;
  priceMin?: string;
  priceMax?: string;
  sort?: string;
  page?: number;
  pageSize?: number;
}

// ----------------------------------------------------
// PROPERTIES HOOKS
// ----------------------------------------------------

export function useProperties(filters: PropertyFilters = {}) {
  return useQuery({
    queryKey: ['properties', filters],
    queryFn: async (): Promise<PaginatedResponse<Property>> => {
      const { data } = await apiClient.get('/properties', { params: filters });
      return data;
    },
  });
}

export function useSearchProperties(query: string) {
  return useQuery({
    queryKey: ['properties-search', query],
    queryFn: async (): Promise<PaginatedResponse<Property>> => {
      const { data } = await apiClient.get('/properties/search', { params: { q: query } });
      return data;
    },
    enabled: !!query,
  });
}

export function useProperty(id: string) {
  return useQuery({
    queryKey: ['property', id],
    queryFn: async (): Promise<Property> => {
      const { data } = await apiClient.get(`/properties/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function usePropertyReviews(id: string) {
  return useQuery({
    queryKey: ['property-reviews', id],
    queryFn: async (): Promise<PaginatedResponse<Review>> => {
      const { data } = await apiClient.get(`/properties/${id}/reviews`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCreateProperty() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: Partial<Property>) => {
      const { data } = await apiClient.post('/properties', payload);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['properties'] });
    },
  });
}

export function useUpdateProperty(id: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: Partial<Property>) => {
      const { data } = await apiClient.put(`/properties/${id}`, payload);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['properties'] });
      queryClient.invalidateQueries({ queryKey: ['property', id] });
    },
  });
}

// ----------------------------------------------------
// TOURS HOOKS
// ----------------------------------------------------

export function useTours(params: { page?: number; pageSize?: number } = {}) {
  return useQuery({
    queryKey: ['tours', params],
    queryFn: async (): Promise<PaginatedResponse<Tour>> => {
      const { data } = await apiClient.get('/tours', { params });
      return data;
    },
  });
}

export function useTour(id: string) {
  return useQuery({
    queryKey: ['tour', id],
    queryFn: async (): Promise<Tour & { itineraryDays: any[]; departures: any[] }> => {
      const { data } = await apiClient.get(`/tours/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

// ----------------------------------------------------
// ROUTES & MAP HOOKS
// ----------------------------------------------------

export function useRoutes() {
  return useQuery({
    queryKey: ['routes'],
    queryFn: async (): Promise<{ items: Route[]; totalCount: number }> => {
      const { data } = await apiClient.get('/routes');
      return data;
    },
  });
}

export function useRoute(id: string) {
  return useQuery({
    queryKey: ['route', id],
    queryFn: async (): Promise<Route> => {
      const { data } = await apiClient.get(`/routes/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useLocations(type?: string) {
  return useQuery({
    queryKey: ['locations', type],
    queryFn: async (): Promise<{ items: Location[]; totalCount: number }> => {
      const { data } = await apiClient.get('/locations', { params: { type } });
      return data;
    },
  });
}

// ----------------------------------------------------
// AUTH & USERS HOOKS
// ----------------------------------------------------

export function useCurrentUser() {
  const token = localStorage.getItem('safartj_token');
  return useQuery({
    queryKey: ['users-me'],
    queryFn: async (): Promise<User | null> => {
      try {
        const { data } = await apiClient.get('/users/me');
        return data;
      } catch (err) {
        return null;
      }
    },
    enabled: !!token,
    retry: false,
  });
}

export function useUpdateProfile() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: Partial<User>) => {
      const { data } = await apiClient.patch('/users/me', payload);
      return data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(['users-me'], data);
    },
  });
}

export function useUserBookings() {
  return useQuery({
    queryKey: ['users-bookings'],
    queryFn: async (): Promise<PaginatedResponse<Booking>> => {
      const { data } = await apiClient.get('/users/me/bookings');
      return data;
    },
  });
}

export function useUserFavorites() {
  return useQuery({
    queryKey: ['users-favorites'],
    queryFn: async (): Promise<Property[]> => {
      const { data } = await apiClient.get('/users/me/favorites');
      return data;
    },
  });
}

export function useToggleFavorite() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ propertyId, isFavorite }: { propertyId: string; isFavorite: boolean }) => {
      if (isFavorite) {
        await apiClient.delete(`/users/me/favorites/${propertyId}`);
      } else {
        await apiClient.post('/users/me/favorites', { propertyId });
      }
      return { propertyId, isFavorite: !isFavorite };
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['users-favorites'] });
    },
  });
}

export function useRemoveFavorite() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (propertyId: string) => {
      await apiClient.delete(`/users/me/favorites/${propertyId}`);
      return propertyId;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['users-favorites'] });
    },
  });
}


// ----------------------------------------------------
// BOOKINGS & PAYMENTS HOOKS
// ----------------------------------------------------

export function useCreateBooking() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: { propertyId?: string; tourId?: string; checkInDate?: string; checkOutDate?: string; guestsCount: number }) => {
      const { data } = await apiClient.post('/bookings', payload);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['users-bookings'] });
    },
  });
}

export function useBooking(id: string) {
  return useQuery({
    queryKey: ['booking', id],
    queryFn: async (): Promise<Booking> => {
      const { data } = await apiClient.get(`/bookings/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCancelBooking() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (id: string) => {
      const { data } = await apiClient.post(`/bookings/${id}/cancel`);
      return data;
    },
    onSuccess: (_, id) => {
      queryClient.invalidateQueries({ queryKey: ['booking', id] });
      queryClient.invalidateQueries({ queryKey: ['users-bookings'] });
    },
  });
}

export function useSubmitBookingReview(bookingId: string) {
  return useMutation({
    mutationFn: async (payload: { ratingCleanliness: number; ratingLocation: number; ratingAccuracy: number; ratingHospitality: number; ratingOverall: number; text: string }) => {
      const { data } = await apiClient.post(`/bookings/${bookingId}/review`, payload);
      return data;
    },
  });
}

export function useInitiatePayment() {
  return useMutation({
    mutationFn: async (bookingId: string): Promise<{ paymentUrl: string }> => {
      const { data } = await apiClient.post(`/payments/${bookingId}/initiate`);
      return data;
    },
  });
}

export function useConfirmPayment(bookingId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async () => {
      const { data } = await apiClient.post(`/bookings/${bookingId}/confirm-payment`);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['booking', bookingId] });
      queryClient.invalidateQueries({ queryKey: ['users-bookings'] });
    },
  });
}

// ----------------------------------------------------
// GBAO PERMIT HOOKS
// ----------------------------------------------------

export function useGbaoApplications() {
  return useQuery({
    queryKey: ['gbao-applications'],
    queryFn: async (): Promise<GbaoPermitApplication[]> => {
      const { data } = await apiClient.get('/gbao-applications/me');
      return data;
    },
  });
}

export function useApplyGbao() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: Omit<GbaoPermitApplication, 'id' | 'userId' | 'status' | 'createdAt'>) => {
      const { data } = await apiClient.post('/gbao-applications', payload);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['gbao-applications'] });
    },
  });
}

// ----------------------------------------------------
// PARTNER HOOKS
// ----------------------------------------------------

export function usePartnerProfile() {
  return useQuery({
    queryKey: ['partner-profile'],
    queryFn: async () => {
      const { data } = await apiClient.get('/partners/me');
      return data;
    },
  });
}

export function usePartnerBookings() {
  return useQuery({
    queryKey: ['partner-bookings'],
    queryFn: async (): Promise<{ items: Booking[]; totalCount: number }> => {
      const { data } = await apiClient.get('/partners/me/bookings');
      return data;
    },
  });
}

// ----------------------------------------------------
// AUTH HOOKS
// ----------------------------------------------------

export function useLogin() {
  return useMutation({
    mutationFn: async (credentials: any) => {
      const { data } = await apiClient.post('/auth/login', credentials);
      return data;
    },
  });
}

export function useRegisterUser() {
  return useMutation({
    mutationFn: async (userData: any) => {
      const { data } = await apiClient.post('/auth/register', userData);
      return data;
    },
  });
}
