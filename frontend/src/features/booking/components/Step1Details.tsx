import React from 'react';
import { useTranslation } from 'react-i18next';
import { Button } from '../../../shared/ui/Button';
import { HoldTimer } from './HoldTimer';
import { formatDate } from '../../../shared/lib/utils/formatDate';
import { formatPriceShort } from '../../../shared/lib/utils/formatPrice';
import { diffDays } from '../../../shared/lib/utils/formatDate';
import { Property } from '../../../shared/api/types';
import { CalendarDays, AlertTriangle } from 'lucide-react';

interface Step1DetailsProps {
  property: Property;
  formData: any;
  setFormData: (data: any) => void;
  setStep: (step: number) => void;
  holdExpiresAt?: string | null;
}

export const Step1Details: React.FC<Step1DetailsProps> = ({
  property,
  formData,
  setFormData,
  setStep,
  holdExpiresAt,
}) => {
  const { t, i18n } = useTranslation();
  const { checkIn, checkOut, guests = 1, comment = '' } = formData;

  const nights = checkIn && checkOut ? diffDays(checkIn, checkOut) : 0;
  const total = Math.round(nights * (property?.pricePerNight || 0) * 1.1);

  const policyMap: Record<string, string> = {
    Flexible: t('booking.flexible'),
    Moderate: t('booking.moderate'),
    Strict: t('booking.strict'),
  };

  return (
    <div className="flex flex-col gap-6">
      {holdExpiresAt && <HoldTimer holdExpiresAt={holdExpiresAt} />}

      <div className="rounded-2xl border border-gray-150 p-5 bg-gray-50/30 flex flex-col gap-4">
        <h3 className="font-extrabold text-gray-800 tracking-tight text-sm flex items-center gap-1.5">
          <CalendarDays size={16} className="text-primary-600" />
          Детали проживания
        </h3>

        <div className="grid grid-cols-2 gap-4 text-xs font-semibold">
          <div className="flex flex-col gap-0.5">
            <span className="text-gray-400 uppercase tracking-wider">{t('property.checkin')}</span>
            <p className="text-sm font-bold text-gray-750">{formatDate(checkIn, i18n.language)}</p>
          </div>
          <div className="flex flex-col gap-0.5">
            <span className="text-gray-400 uppercase tracking-wider">{t('property.checkout')}</span>
            <p className="text-sm font-bold text-gray-750">{formatDate(checkOut, i18n.language)}</p>
          </div>
          <div className="flex flex-col gap-0.5">
            <span className="text-gray-400 uppercase tracking-wider">{t('property.guests')}</span>
            <p className="text-sm font-bold text-gray-750">{guests} чел.</p>
          </div>
          <div className="flex flex-col gap-0.5">
            <span className="text-gray-400 uppercase tracking-wider">{t('property.total')}</span>
            <p className="text-sm font-black text-primary-600">{formatPriceShort(total)}</p>
          </div>
        </div>

        {property?.cancellationPolicy && (
          <div className="rounded-xl bg-amber-50/40 border border-amber-200/30 p-3.5 text-xs font-bold text-amber-700 flex items-start gap-2">
            <AlertTriangle size={14} className="mt-0.5" />
            <span>
              <span className="underline">{t('booking.cancellation_policy')}:</span>{' '}
              {policyMap[property.cancellationPolicy] || property.cancellationPolicy}
            </span>
          </div>
        )}
      </div>

      <div className="flex flex-col gap-1.5">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{t('booking.comment')}</label>
        <textarea
          value={comment}
          onChange={(e) => setFormData({ ...formData, comment: e.target.value.slice(0, 500) })}
          placeholder={t('booking.comment_placeholder')}
          rows={3}
          className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 resize-none text-gray-750 transition-all"
        />
        <p className="text-[10px] font-bold text-gray-400 pl-1">{t('booking.comment_limit', { count: comment.length })}</p>
      </div>

      <Button onClick={() => setStep(2)} className="w-full h-12 rounded-2xl font-bold">
        Продолжить
      </Button>
    </div>
  );
};

export default Step1Details;
