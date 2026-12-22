import React from 'react';
import { clsx } from 'clsx';
import { twMerge } from 'tailwind-merge';

interface SkeletonProps {
  className?: string;
}

export const Skeleton: React.FC<SkeletonProps> = ({ className }) => {
  return (
    <div className={twMerge(clsx('shimmer rounded-lg bg-gray-100', className))} />
  );
};

export const CardSkeleton: React.FC = () => {
  return (
    <div className="flex flex-col gap-3 rounded-[20px] p-4 glass-card">
      <Skeleton className="aspect-video w-full rounded-2xl" />
      <Skeleton className="h-5 w-2/3" />
      <Skeleton className="h-4 w-1/2" />
      <div className="flex justify-between items-center mt-2">
        <Skeleton className="h-6 w-1/4" />
        <Skeleton className="h-8 w-1/3 rounded-full" />
      </div>
    </div>
  );
};

export const ListingGridSkeleton: React.FC<{ count?: number }> = ({ count = 6 }) => {
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
      {Array.from({ length: count }).map((_, i) => (
        <CardSkeleton key={i} />
      ))}
    </div>
  );
};
