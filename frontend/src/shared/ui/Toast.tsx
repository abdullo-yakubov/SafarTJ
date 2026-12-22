import React, { createContext, useCallback, useContext, useReducer } from 'react';
import { motion, AnimatePresence } from 'framer-motion';

// ─────────────────────────────────────────────────────────────────────────────
// Types
// ─────────────────────────────────────────────────────────────────────────────

type ToastType = 'success' | 'error' | 'warning' | 'info';

interface Toast {
  id: string;
  type: ToastType;
  message: string;
  duration?: number;
}

type ToastAction =
  | { type: 'ADD'; toast: Toast }
  | { type: 'REMOVE'; id: string };

const ToastContext = createContext<{
  toast: (message: string, type?: ToastType, duration?: number) => void;
} | null>(null);

// ─────────────────────────────────────────────────────────────────────────────
// Reducer
// ─────────────────────────────────────────────────────────────────────────────

function toastReducer(state: Toast[], action: ToastAction): Toast[] {
  switch (action.type) {
    case 'ADD': return [...state, action.toast];
    case 'REMOVE': return state.filter(t => t.id !== action.id);
    default: return state;
  }
}

// ─────────────────────────────────────────────────────────────────────────────
// Icons
// ─────────────────────────────────────────────────────────────────────────────

const icons: Record<ToastType, React.ReactNode> = {
  success: <span>✓</span>,
  error: <span>✕</span>,
  warning: <span>⚠</span>,
  info: <span>ℹ</span>,
};

const colours: Record<ToastType, string> = {
  success: 'bg-emerald-50 border-emerald-300 text-emerald-900',
  error:   'bg-rose-50 border-rose-300 text-rose-900',
  warning: 'bg-amber-50 border-amber-300 text-amber-900',
  info:    'bg-sky-50 border-sky-300 text-sky-900',
};

// ─────────────────────────────────────────────────────────────────────────────
// Provider
// ─────────────────────────────────────────────────────────────────────────────

let activeToastFn: (message: string, type: ToastType, duration?: number) => void = () => {};

export const ToastProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [toasts, dispatch] = useReducer(toastReducer, []);

  const toast = useCallback((message: string, type: ToastType = 'info', duration = 4000) => {
    const id = Math.random().toString(36).slice(2);
    dispatch({ type: 'ADD', toast: { id, type, message, duration } });
    if (duration > 0) {
      setTimeout(() => dispatch({ type: 'REMOVE', id }), duration);
    }
  }, []);

  activeToastFn = toast;

  return (
    <ToastContext.Provider value={{ toast }}>
      {children}
      {/* Toast container */}
      <div className="fixed bottom-6 right-6 z-[9999] flex flex-col gap-2" role="alert" aria-live="polite">
        <AnimatePresence>
          {toasts.map(t => (
            <motion.div
              key={t.id}
              initial={{ opacity: 0, y: 20, scale: 0.95 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              exit={{ opacity: 0, y: -10, scale: 0.95 }}
              transition={{ type: 'spring', damping: 25, stiffness: 400 }}
              className={`flex items-center gap-3 rounded-2xl border px-4 py-3 shadow-lg text-sm font-semibold max-w-sm ${colours[t.type]}`}
            >
              <span className="flex-shrink-0 font-black">{icons[t.type]}</span>
              <span className="flex-1">{t.message}</span>
              <button
                onClick={() => dispatch({ type: 'REMOVE', id: t.id })}
                className="flex-shrink-0 opacity-50 hover:opacity-100 transition-opacity font-black text-base"
                aria-label="Закрыть"
              >
                ×
              </button>
            </motion.div>
          ))}
        </AnimatePresence>
      </div>
    </ToastContext.Provider>
  );
};

// ─────────────────────────────────────────────────────────────────────────────
// Standalone toast helper object
// ─────────────────────────────────────────────────────────────────────────────

export const toast = Object.assign(
  (message: string, type: ToastType = 'info', duration?: number) => activeToastFn(message, type, duration),
  {
    success: (message: string, duration?: number) => activeToastFn(message, 'success', duration),
    error: (message: string, duration?: number) => activeToastFn(message, 'error', duration),
    warning: (message: string, duration?: number) => activeToastFn(message, 'warning', duration),
    info: (message: string, duration?: number) => activeToastFn(message, 'info', duration),
  }
);

// ─────────────────────────────────────────────────────────────────────────────
// Hook
// ─────────────────────────────────────────────────────────────────────────────

export function useToast() {
  const ctx = useContext(ToastContext);
  if (!ctx) throw new Error('useToast must be used inside <ToastProvider>');
  return ctx.toast;
}

export default ToastProvider;
