import React from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Link, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useRegisterUser } from '../../../shared/api/apiHooks';
import { Input } from '../../../shared/ui/Input';
import { Button } from '../../../shared/ui/Button';

const schema = z.object({
  firstName: z.string().min(1, 'Введите имя'),
  lastName: z.string().optional(),
  email: z.string().email('Введите корректный email'),
  password: z
    .string()
    .min(8, 'Минимум 8 символов')
    .regex(/[A-Z]/, 'Нужна хотя бы 1 заглавная буква')
    .regex(/[0-9]/, 'Нужна хотя бы 1 цифра'),
  preferredLanguage: z.enum(['ru', 'en', 'tj']).default('ru'),
});

type RegisterFormValues = z.infer<typeof schema>;

export const RegisterForm: React.FC = () => {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { mutateAsync: registerUser, isPending: isSubmitting } = useRegisterUser();

  const { register, handleSubmit, setError, formState: { errors } } = useForm<RegisterFormValues>({
    resolver: zodResolver(schema),
    defaultValues: { preferredLanguage: 'ru' },
  });

  const onSubmit = async (data: RegisterFormValues) => {
    try {
      await registerUser(data);
      navigate('/login?registered=1');
    } catch (err: any) {
      setError('root', { message: err?.response?.data?.detail || 'Не удалось зарегистрироваться. Возможно email уже занят.' });
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
      <div className="flex gap-3">
        <Input
          label={t('auth.first_name')}
          error={errors.firstName?.message}
          autoComplete="given-name"
          {...register('firstName')}
        />
        <Input
          label={t('auth.last_name')}
          error={errors.lastName?.message}
          autoComplete="family-name"
          {...register('lastName')}
        />
      </div>
      <Input
        label={t('auth.email')}
        type="email"
        error={errors.email?.message}
        autoComplete="email"
        {...register('email')}
      />
      <div className="flex flex-col gap-1">
        <Input
          label={t('auth.password')}
          type="password"
          error={errors.password?.message}
          autoComplete="new-password"
          {...register('password')}
        />
        <p className="text-[10px] font-bold text-gray-400 pl-1">{t('auth.password_hint')}</p>
      </div>

      <div className="flex flex-col gap-1.5">
        <label className="text-xs font-bold text-gray-500 uppercase tracking-wider">{t('auth.preferred_language')}</label>
        <select
          {...register('preferredLanguage')}
          className="w-full rounded-2xl border border-gray-200 bg-gray-50/30 hover:bg-gray-50/70 focus:bg-white px-4 py-3 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-primary-500/10 transition-all text-gray-700 cursor-pointer"
        >
          <option value="ru">Русский</option>
          <option value="en">English</option>
          <option value="tj">Тоҷикӣ</option>
        </select>
      </div>

      {errors.root && (
        <p role="alert" className="text-xs font-bold text-rose-500 pl-1">{errors.root.message}</p>
      )}

      <Button type="submit" isLoading={isSubmitting} className="w-full h-12 rounded-2xl font-bold mt-2">
        Зарегистрироваться
      </Button>

      <p className="text-center text-sm font-semibold text-gray-500 mt-2">
        {t('auth.has_account')}{' '}
        <Link to="/login" className="font-bold text-primary-600 hover:text-primary-750 transition-colors">
          Войти
        </Link>
      </p>
    </form>
  );
};

export default RegisterForm;
