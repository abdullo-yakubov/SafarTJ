import React from 'react';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { RegisterForm } from '../../features/auth/components/RegisterForm';
import { motion } from 'framer-motion';

export const RegisterPage: React.FC = () => {
  const { t } = useTranslation();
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
          <h1 className="mb-6 text-center text-2xl font-black text-gray-900 tracking-tight">{t('auth.register_title')}</h1>
          <RegisterForm />
        </motion.div>
      </main>
      <Footer />
    </div>
  );
};

export default RegisterPage;
