import React, { forwardRef } from 'react';
import { clsx } from 'clsx';
import { twMerge } from 'tailwind-merge';

export interface InputProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string;
  error?: string;
}

export const Input = forwardRef<HTMLInputElement, InputProps>(
  ({ label, error, id, type = 'text', className = '', ...props }, ref) => {
    const inputId = id || label?.toLowerCase().replace(/\s+/g, '-');
    return (
      <div className="flex flex-col gap-1.5 w-full">
        {label && (
          <label htmlFor={inputId} className="text-xs font-bold text-gray-500 uppercase tracking-wider">
            {label}
          </label>
        )}
        <input
          ref={ref}
          id={inputId}
          type={type}
          aria-invalid={!!error}
          aria-describedby={error ? `${inputId}-error` : undefined}
          className={twMerge(
            clsx(
              "w-full rounded-2xl border px-4 py-3 text-sm font-semibold outline-none transition-all focus:ring-2 disabled:opacity-50 disabled:bg-gray-50",
              error
                ? "border-rose-350 bg-rose-50/20 focus:ring-rose-500/10 text-rose-900 focus:border-rose-500"
                : "border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white text-gray-805 focus:border-primary-500 focus:ring-primary-500/10"
            ),
            className
          )}
          {...props}
        />
        {error && (
          <p id={`${inputId}-error`} role="alert" className="text-xs font-bold text-rose-550 pl-1 mt-0.5">
            {error}
          </p>
        )}
      </div>
    );
  }
);

Input.displayName = 'Input';
export default Input;
