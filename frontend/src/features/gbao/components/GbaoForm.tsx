import React from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useTranslation } from 'react-i18next';
import { useApplyGbao } from '../../../shared/api/apiHooks';
import { Input } from '../../../shared/ui/Input';
import { Button } from '../../../shared/ui/Button';
import { CheckCircle2, UploadCloud } from 'lucide-react';
import { motion } from 'framer-motion';

const schema = z.object({
  passportNumber: z.string().min(5, 'Введите номер паспорта'),
  fullName: z.string().min(2, 'Введите ФИО'),
  nationality: z.string().min(2, 'Введите гражданство'),
  tripStartDate: z.string().min(1, 'Укажите дату начала'),
  tripEndDate: z.string().min(1, 'Укажите дату окончания'),
  routeDescription: z.string().optional(),
});

type GbaoFormValues = z.infer<typeof schema>;

interface GbaoFormProps {
  onSuccess?: () => void;
}

export const GbaoForm: React.FC<GbaoFormProps> = ({ onSuccess }) => {
  const { t } = useTranslation();
  const { mutateAsync: applyGbao, isPending: isLoading, isSuccess } = useApplyGbao();

  const { register, handleSubmit, formState: { errors } } = useForm<GbaoFormValues>({
    resolver: zodResolver(schema),
  });

  const onSubmit = async (data: GbaoFormValues) => {
    try {
      await applyGbao({
        passportNumber: data.passportNumber,
        citizenship: data.nationality,
        plannedEntryDate: data.tripStartDate,
        regionsRequested: data.routeDescription ? [data.routeDescription] : [],
        passportPhotoUrl: 'https://picsum.photos/seed/passport/400/300', // Mock photo upload URL
      });
      onSuccess?.();
    } catch (err) {
      console.error(err);
    }
  };

  if (isSuccess) {
    return (
      <motion.div
        initial={{ scale: 0.95, opacity: 0 }}
        animate={{ scale: 1, opacity: 1 }}
        className="rounded-2xl bg-emerald-50 border border-emerald-250/30 p-5 text-emerald-800 flex items-center gap-3"
      >
        <CheckCircle2 className="text-emerald-500 flex-shrink-0" size={24} />
        <div className="text-sm font-semibold">{t('gbao.submit_success')}</div>
      </motion.div>
    );
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
      <Input label={t('gbao.full_name')} error={errors.fullName?.message} {...register('fullName')} />
      <Input label={t('gbao.passport_number')} error={errors.passportNumber?.message} {...register('passportNumber')} />
      <Input label={t('gbao.nationality')} error={errors.nationality?.message} {...register('nationality')} />

      <div className="flex gap-3">
        <Input label="Дата заезда" type="date" error={errors.tripStartDate?.message} {...register('tripStartDate')} />
        <Input label="Дата выезда" type="date" error={errors.tripEndDate?.message} {...register('tripEndDate')} />
      </div>

      <div className="flex flex-col gap-1.5">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{t('gbao.route_desc')}</label>
        <textarea
          {...register('routeDescription')}
          rows={3}
          className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 resize-none text-gray-755 transition-all"
        />
      </div>

      <div className="flex flex-col gap-2">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{t('gbao.passport_scan')}</label>
        <div className="relative group border-2 border-dashed border-gray-200 hover:border-primary-500/40 hover:bg-primary-50/5/30 transition-all rounded-2xl p-6 text-center cursor-pointer flex flex-col items-center gap-1 bg-gray-50/20">
          <UploadCloud size={24} className="text-gray-400 group-hover:text-primary-500 transition-colors" />
          <span className="text-xs font-bold text-gray-700">Перетащите скан паспорта сюда</span>
          <span className="text-[10px] font-bold text-gray-450 uppercase tracking-wider">PDF, PNG, JPG (Макс. 5MB)</span>
          <input
            type="file"
            accept=".pdf,.jpg,.jpeg,.png"
            className="absolute inset-0 opacity-0 cursor-pointer"
          />
        </div>
      </div>

      <Button type="submit" isLoading={isLoading} className="w-full h-12 rounded-2xl font-bold mt-2">
        {t('gbao.submit')}
      </Button>
    </form>
  );
};

export default GbaoForm;
