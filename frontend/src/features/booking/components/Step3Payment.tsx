import React, { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { Button } from '../../../shared/ui/Button';
import { formatPriceShort } from '../../../shared/lib/utils/formatPrice';
import { diffDays } from '../../../shared/lib/utils/formatDate';
import { useCreateBooking, useInitiatePayment } from '../../../shared/api/apiHooks';
import { Property } from '../../../shared/api/types';
import { CreditCard, ShieldCheck } from 'lucide-react';
import { motion } from 'framer-motion';

interface Step3PaymentProps {
  property: Property;
  formData: any;
  setStep: (step: number) => void;
}

export const Step3Payment: React.FC<Step3PaymentProps> = ({
  property,
  formData,
  setStep,
}) => {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [paymentMethod, setPaymentMethod] = useState('');
  const [agreed, setAgreed] = useState(false);

  const { mutateAsync: createBooking, isPending: creating } = useCreateBooking();
  const { mutateAsync: initiatePayment, isPending: paying } = useInitiatePayment();

  const nights = diffDays(formData.checkIn, formData.checkOut);
  const total = Math.round(nights * (property?.pricePerNight || 0) * 1.1);

  const handlePay = async () => {
    try {
      const booking = await createBooking({
        propertyId: property?.id,
        checkInDate: formData.checkIn,
        checkOutDate: formData.checkOut,
        guestsCount: formData.guests || 1,
      });

      const payment = await initiatePayment(booking.id);

      if (payment.paymentUrl && !payment.paymentUrl.startsWith('#mock')) {
        window.location.href = payment.paymentUrl;
      } else {
        navigate(`/checkout/${booking.id}`);
      }
    } catch (err) {
      console.error('Payment error', err);
    }
  };

  const isDisabled = !paymentMethod || !agreed || creating || paying;

  return (
    <div className="flex flex-col gap-6">
      <div>
        <h3 className="mb-3 text-xs font-bold text-gray-400 uppercase tracking-widest">{t('booking.payment_method')}</h3>
        <div className="flex flex-col gap-3">
          {[
            { id: 'kortimilli', label: 'Корти Милли (Локальная карта)' },
            { id: 'stripe', label: 'Stripe (Иностранная карта / Visa / MasterCard)' }
          ].map((method) => {
            const isSelected = paymentMethod === method.id;
            return (
              <motion.label
                key={method.id}
                whileTap={{ scale: 0.99 }}
                className={`flex cursor-pointer items-center gap-3 rounded-2xl border p-4 transition-all duration-300 ${
                  isSelected
                    ? 'border-primary-500 bg-primary-50/40 shadow-xs'
                    : 'border-gray-200 hover:border-gray-300 hover:bg-gray-50/30'
                }`}
              >
                <input
                  type="radio"
                  name="payment"
                  value={method.id}
                  checked={isSelected}
                  onChange={() => setPaymentMethod(method.id)}
                  className="text-primary-600 focus:ring-primary-500"
                />
                <div className="flex items-center gap-2">
                  <CreditCard size={15} className="text-gray-400" />
                  <span className="text-sm font-bold text-gray-800">{method.label}</span>
                </div>
              </motion.label>
            );
          })}
        </div>
      </div>

      <label className="flex cursor-pointer items-start gap-2.5">
        <input
          type="checkbox"
          checked={agreed}
          onChange={(e) => setAgreed(e.target.checked)}
          className="mt-0.5 h-4 w-4 rounded-sm border-gray-300 text-primary-600 focus:ring-primary-500 cursor-pointer"
        />
        <span className="text-xs font-semibold text-gray-500 leading-relaxed">
          {t('booking.agree_terms')}
        </span>
      </label>

      {/* Safety Notice */}
      <div className="rounded-2xl bg-emerald-50/40 border border-emerald-200/30 p-4 text-xs font-bold text-emerald-700 flex items-start gap-2.5">
        <ShieldCheck size={16} className="mt-0.5 flex-shrink-0" />
        <span>Ваши платежные данные надежно защищены 256-битным шифрованием SSL. SafarTJ гарантирует безопасность транзакций.</span>
      </div>

      <div className="flex gap-3">
        <Button
          type="button"
          variant="outline"
          onClick={() => setStep(2)}
          className="flex-1 rounded-2xl h-12"
        >
          Назад
        </Button>
        <Button
          className="flex-1 rounded-2xl h-12 font-bold"
          disabled={isDisabled}
          isLoading={creating || paying}
          onClick={handlePay}
        >
          Оплатить {formatPriceShort(total)}
        </Button>
      </div>
    </div>
  );
};

export default Step3Payment;
