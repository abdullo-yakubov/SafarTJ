import React from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useTranslation } from 'react-i18next';
import { Input } from '../../../shared/ui/Input';
import { Button } from '../../../shared/ui/Button';

const schema = z.object({
  firstName: z.string().min(1, 'Введите имя'),
  lastName: z.string().min(1, 'Введите фамилию'),
  phone: z.string().min(7, 'Введите телефон'),
  email: z.string().email('Введите корректный email'),
});

type ContactsFormValues = z.infer<typeof schema>;

interface Step2ContactsProps {
  formData: any;
  setFormData: (data: any) => void;
  setStep: (step: number) => void;
}

export const Step2Contacts: React.FC<Step2ContactsProps> = ({
  formData,
  setFormData,
  setStep,
}) => {
  const { t } = useTranslation();

  const { register, handleSubmit, formState: { errors } } = useForm<ContactsFormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      firstName: formData.firstName || '',
      lastName: formData.lastName || '',
      phone: formData.phone || '',
      email: formData.email || '',
    },
  });

  const onSubmit = (data: ContactsFormValues) => {
    setFormData({ ...formData, ...data });
    setStep(3);
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
      <div className="flex gap-3">
        <Input label={t('auth.first_name')} error={errors.firstName?.message} {...register('firstName')} />
        <Input label={t('auth.last_name')} error={errors.lastName?.message} {...register('lastName')} />
      </div>
      <Input label={t('auth.phone')} type="tel" error={errors.phone?.message} autoComplete="tel" {...register('phone')} />
      <Input label={t('auth.email')} type="email" error={errors.email?.message} autoComplete="email" {...register('email')} />

      <div className="flex gap-3 mt-2">
        <Button type="button" variant="outline" onClick={() => setStep(1)} className="flex-1 rounded-2xl h-12">
          Назад
        </Button>
        <Button type="submit" className="flex-1 rounded-2xl h-12">
          Продолжить
        </Button>
      </div>
    </form>
  );
};

export default Step2Contacts;
