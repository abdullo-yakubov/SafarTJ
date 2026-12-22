import React from 'react';

const colorMap: Record<string, string> = {
  Published: 'bg-emerald-50 text-emerald-700 border-emerald-200/50',
  Confirmed: 'bg-emerald-50 text-emerald-700 border-emerald-200/50',
  Open: 'bg-emerald-50 text-emerald-700 border-emerald-200/50',
  Approved: 'bg-emerald-50 text-emerald-700 border-emerald-200/50',
  CompletedTrip: 'bg-blue-50 text-blue-755 border-blue-200/50',
  Draft: 'bg-gray-50 text-gray-600 border-gray-200/50',
  Archived: 'bg-gray-50 text-gray-600 border-gray-200/50',
  Expired: 'bg-gray-50 text-gray-500 border-gray-200/50',
  PendingReview: 'bg-amber-50 text-amber-700 border-amber-250/50',
  Pending: 'bg-amber-50 text-amber-700 border-amber-250/50',
  AwaitingPayment: 'bg-amber-50 text-amber-700 border-amber-250/50',
  PendingModeration: 'bg-amber-50 text-amber-700 border-amber-250/50',
  Submitted: 'bg-amber-50 text-amber-700 border-amber-250/50',
  InReview: 'bg-blue-50 text-blue-700 border-blue-200/50',
  Caution: 'bg-orange-50 text-orange-700 border-orange-200/50',
  Rejected: 'bg-rose-50 text-rose-700 border-rose-200/50',
  Cancelled: 'bg-rose-50 text-rose-700 border-rose-200/50',
  Refunded: 'bg-purple-50 text-purple-700 border-purple-200/50',
  Closed: 'bg-rose-50 text-rose-700 border-rose-200/50',
  Easy: 'bg-emerald-50 text-emerald-700 border-emerald-200/50',
  Medium: 'bg-amber-50 text-amber-700 border-amber-200/50',
  Hard: 'bg-rose-50 text-rose-700 border-rose-200/50',
};

interface BadgeProps {
  status: string;
  label?: string;
  className?: string;
}

export const Badge: React.FC<BadgeProps> = ({ status, label, className = '' }) => {
  const colorClass = colorMap[status] || 'bg-gray-50 text-gray-600 border-gray-200/50';
  return (
    <span className={`inline-flex items-center rounded-full border px-2.5 py-0.5 text-xs font-bold ${colorClass} ${className}`}>
      {label || status}
    </span>
  );
};

export default Badge;
