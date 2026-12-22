import React from 'react';
import { useSelector } from 'react-redux';
import { Navigate, useLocation } from 'react-router-dom';
import { RootState } from '../../../app/store';

interface ProtectedRouteProps {
  children: React.ReactNode;
  /** Optional list of required roles. Any match grants access. */
  roles?: string[];
}

/**
 * ProtectedRoute — redirects unauthenticated users to /login with ?redirect= param.
 * When roles are provided, unauthorized users (wrong role) get a 403 page.
 */
export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, roles }) => {
  const { isAuthenticated, isInitialised, user } = useSelector((s: RootState) => s.auth);
  const location = useLocation();

  // Wait until session restore is complete before rendering anything
  if (!isInitialised) {
    return (
      <div className="flex min-h-screen items-center justify-center">
        <div className="h-8 w-8 animate-spin rounded-full border-4 border-primary-500 border-t-transparent" />
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to={`/login?redirect=${encodeURIComponent(location.pathname)}`} replace />;
  }

  if (roles && roles.length > 0) {
    const userRoles = user?.roles ?? [];
    const hasRole = roles.some((r) => userRoles.includes(r));
    if (!hasRole) {
      return (
        <div className="flex min-h-screen flex-col items-center justify-center gap-4 text-center">
          <h1 className="text-4xl font-black text-rose-500">403</h1>
          <p className="text-lg font-semibold text-gray-700">У вас нет доступа к этой странице</p>
          <a href="/" className="text-primary-600 font-bold hover:underline">На главную</a>
        </div>
      );
    }
  }

  return <>{children}</>;
};

export default ProtectedRoute;
