import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { Provider } from 'react-redux';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { store } from './app/store';
import { setUser, setInitialised, logout } from './features/auth';
import { apiClient, tokenStorage } from './shared/api/apiClient';
import './app/i18n';
import './index.css';
import App from './App';

// ─────────────────────────────────────────────────────────────────────────────
// React Query client — retry 1 time on network errors, don't retry on 4xx
// ─────────────────────────────────────────────────────────────────────────────

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      retry: (failureCount, error: any) => {
        if (error?.response?.status >= 400 && error?.response?.status < 500) return false;
        return failureCount < 1;
      },
      staleTime: 30_000,
    },
  },
});

// ─────────────────────────────────────────────────────────────────────────────
// Restore session: if we have a stored access token, fetch the user profile.
// On failure we silently try /auth/refresh (handled by interceptor). If that
// also fails the interceptor fires 'auth:logout' and we clear the token.
// ─────────────────────────────────────────────────────────────────────────────

async function restoreSession() {
  const token = tokenStorage.get();
  if (!token) {
    store.dispatch(setInitialised());
    return;
  }
  try {
    const { data } = await apiClient.get('/users/me');
    store.dispatch(setUser({
      id: data.id,
      email: data.email,
      firstName: data.firstName,
      lastName: data.lastName ?? null,
      avatarUrl: data.avatarUrl ?? null,
      roles: data.roles ?? [],
    }));
  } catch {
    // Token invalid and refresh also failed — the interceptor already cleared token
    store.dispatch(setInitialised());
  }
}

// ─────────────────────────────────────────────────────────────────────────────
// Global logout listener — triggered by apiClient interceptor when refresh fails
// ─────────────────────────────────────────────────────────────────────────────

window.addEventListener('auth:logout', () => {
  store.dispatch(logout());
  queryClient.clear();
  window.location.href = '/login';
});

// ─────────────────────────────────────────────────────────────────────────────
// Bootstrap
// ─────────────────────────────────────────────────────────────────────────────

restoreSession().then(() => {
  const rootElement = document.getElementById('root');
  if (!rootElement) return;

  createRoot(rootElement).render(
    <StrictMode>
      <Provider store={store}>
        <QueryClientProvider client={queryClient}>
          <BrowserRouter>
            <App />
          </BrowserRouter>
        </QueryClientProvider>
      </Provider>
    </StrictMode>
  );
});

// Service Worker (PWA)
if ('serviceWorker' in navigator) {
  window.addEventListener('load', () => {
    navigator.serviceWorker
      .register('/sw.js')
      .catch((err) => console.error('SW registration failed:', err));
  });
}
