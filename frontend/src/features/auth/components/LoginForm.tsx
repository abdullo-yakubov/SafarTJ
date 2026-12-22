import React from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useDispatch } from 'react-redux';
import { useNavigate, useSearchParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useMutation } from '@tanstack/react-query';
import apiClient, { tokenStorage } from '../../../shared/api/apiClient';
import { setCredentials } from '../model/authSlice';
import { LoginResponse } from '../../../shared/api/types';
import { Input } from '../../../shared/ui/Input';
import { Button } from '../../../shared/ui/Button';

const schema = z.object({
  email: z.string().email('Введите корректный email'),
  password: z.string().min(8, 'Пароль должен содержать минимум 8 символов'),
});

type LoginFormValues = z.infer<typeof schema>;

export const LoginForm: React.FC = () => {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const redirect = searchParams.get('redirect') || '/profile';

  const { mutateAsync: login, isPending: isLoading } = useMutation<LoginResponse, unknown, LoginFormValues>({
    mutationFn: async (creds) => {
      const { data } = await apiClient.post<LoginResponse>('/auth/login', creds);
      return data;
    },
  });

  const { register, handleSubmit, setError, formState: { errors } } = useForm<LoginFormValues>({
    resolver: zodResolver(schema),
  });

  const onSubmit = async (data: LoginFormValues) => {
    try {
      const result = await login(data);

      // Save access token
      tokenStorage.set(result.accessToken);

      // Hydrate Redux store with full user + roles from login response
      dispatch(setCredentials({
        user: result.user,
        accessToken: result.accessToken,
      }));

      navigate(redirect, { replace: true });
    } catch (err: any) {
      const detail =
        err?.response?.data?.detail ||
        err?.response?.data?.errors?.email?.[0] ||
        'Неверный email или пароль';
      setError('root', { message: detail });
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4.5" noValidate>
      <Input
        label={t('auth.email')}
        type="email"
        error={errors.email?.message}
        autoComplete="email"
        {...register('email')}
      />
      <Input
        label={t('auth.password')}
        type="password"
        error={errors.password?.message}
        autoComplete="current-password"
        {...register('password')}
      />
      {errors.root && (
        <p role="alert" className="text-xs font-bold text-rose-500 pl-1">{errors.root.message}</p>
      )}
      <Button type="submit" isLoading={isLoading} className="w-full h-12 rounded-2xl font-bold mt-2">
        Войти
      </Button>

      <div className="relative flex items-center gap-2 py-1.5">
        <div className="flex-1 border-t border-gray-150" />
        <span className="text-[10px] font-bold text-gray-400 uppercase tracking-widest">{t('auth.or')}</span>
        <div className="flex-1 border-t border-gray-150" />
      </div>

      <p className="text-center text-sm font-semibold text-gray-500 mt-2">
        {t('auth.no_account')}{' '}
        <Link to="/register" className="font-bold text-primary-600 hover:text-primary-750 transition-colors">
          Зарегистрироваться
        </Link>
      </p>
    </form>
  );
};

export default LoginForm;
