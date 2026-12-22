import React from 'react';
import { useTranslation } from 'react-i18next';
import { useSearchParams } from 'react-router-dom';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { LoginForm } from '../../features/auth/components/LoginForm';
import { motion } from 'framer-motion';

export const LoginPage: React.FC = () => {
  const { t } = useTranslation();
  const [searchParams] = useSearchParams();
  const registered = searchParams.get('registered');

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex flex-1 items-center justify-center px-6 py-16">
        <motion.div
          initial={{ opacity: 0, scale: 0.96, y: 15 }}
          animate={{ opacity: 1, scale: 1, y: 0 }}
          transition={{ type: 'spring', damping: 25, stiffness: 350 }}
          className="w-full max-w-md rounded-[32px] border border-gray-150 bg-white p-8 shadow-premium"
        >
          <h1 className="mb-6 text-center text-2xl font-black text-gray-900 tracking-tight">{t('auth.login_title')}</h1>
          {registered && (
            <div className="mb-5 rounded-2xl bg-emerald-50 border border-emerald-250/30 p-4 text-xs font-bold text-emerald-800">
              ✓ {t('auth.register_success')}
            </div>
          )}
          <LoginForm />
        </motion.div>
      </main>
      <Footer />
    </div>
  );
};

export default LoginPage;
