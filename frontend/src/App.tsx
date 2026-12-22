import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { ProtectedRoute } from './features/auth';
import { ErrorBoundary } from './shared/ui/ErrorBoundary';
import { ToastProvider } from './shared/ui/Toast';
import { OfflineBanner } from './widgets/OfflineBanner/OfflineBanner';

// ─── Pages ───────────────────────────────────────────────────────────────────
import { HomePage }                from './pages/Home';
import { SearchPage }              from './pages/Search';
import { PropertyDetailPage }      from './pages/PropertyDetail';
import { BookingPage }             from './pages/Booking';
import { CheckoutPage }            from './pages/Checkout';
import { LoginPage }               from './pages/Login';
import { RegisterPage }            from './pages/Register';
import { MapPage }                 from './pages/Map';
import { GbaoPermitPage }          from './pages/GbaoPermit';
import { RouteDetailPage }         from './pages/RouteDetail';
import { TourDetailPage }          from './pages/TourDetail';
import { ProfilePage }             from './pages/Profile';
import { ProfileBookingsPage }     from './pages/ProfileBookings';
import { ProfileFavoritesPage }    from './pages/ProfileFavorites';
import { PartnerDashboardPage }    from './pages/PartnerDashboard';
import { PartnerCreateListingPage } from './pages/PartnerCreateListing';
import { PartnerEditListingPage }  from './pages/PartnerEditListing';

export const App: React.FC = () => {
  return (
    <ErrorBoundary>
      <ToastProvider>
        <OfflineBanner />
        <Routes>
          {/* ── Public ────────────────────────────────────────────────── */}
          <Route path="/"              element={<HomePage />} />
          <Route path="/search"        element={<SearchPage />} />
          <Route path="/properties/:id" element={<PropertyDetailPage />} />
          <Route path="/tours/:id"     element={<TourDetailPage />} />
          <Route path="/map"           element={<MapPage />} />
          <Route path="/routes/:id"    element={<RouteDetailPage />} />
          <Route path="/gbao-permit"   element={<GbaoPermitPage />} />

          {/* ── Auth ──────────────────────────────────────────────────── */}
          <Route path="/login"         element={<LoginPage />} />
          <Route path="/register"      element={<RegisterPage />} />

          {/* ── Tourist (requires login) ──────────────────────────────── */}
          <Route
            path="/booking/:propertyId"
            element={
              <ProtectedRoute roles={['Tourist']}>
                <BookingPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/checkout/:bookingId"
            element={
              <ProtectedRoute roles={['Tourist']}>
                <CheckoutPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/profile"
            element={
              <ProtectedRoute>
                <ProfilePage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/profile/bookings"
            element={
              <ProtectedRoute>
                <ProfileBookingsPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/profile/favorites"
            element={
              <ProtectedRoute roles={['Tourist']}>
                <ProfileFavoritesPage />
              </ProtectedRoute>
            }
          />

          {/* ── Partner ───────────────────────────────────────────────── */}
          <Route
            path="/partner/dashboard"
            element={
              <ProtectedRoute roles={['Partner']}>
                <PartnerDashboardPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/partner/listings/new"
            element={
              <ProtectedRoute roles={['Partner']}>
                <PartnerCreateListingPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/partner/listings/:id/edit"
            element={
              <ProtectedRoute roles={['Partner']}>
                <PartnerEditListingPage />
              </ProtectedRoute>
            }
          />

          {/* ── Fallback ──────────────────────────────────────────────── */}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </ToastProvider>
    </ErrorBoundary>
  );
};

export default App;
