import React from 'react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { GbaoForm } from '../../features/gbao/components/GbaoForm';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { useGbaoApplications } from '../../shared/api/apiHooks';
import { Badge } from '../../shared/ui/Badge';
import { ShieldAlert, Info, Clock, AlertTriangle, ArrowRight } from 'lucide-react';
import { motion } from 'framer-motion';

export const GbaoPermitPage: React.FC = () => {
  const { t } = useTranslation();
  const { isAuthenticated } = useAuth();
  const { data: applications = [] } = useGbaoApplications();

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-3xl px-6 py-12 flex flex-col">

          {/* Info Card */}
          <motion.div
            initial={{ opacity: 0, y: 15 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.4 }}
            className="mb-8 rounded-[28px] border border-primary-200/30 bg-gradient-to-br from-primary-900 to-primary-950 p-6 md:p-8 text-white shadow-premium relative overflow-hidden"
          >
            <div className="absolute top-0 right-0 p-8 text-white/5 text-9xl font-bold select-none pointer-events-none">GBAO</div>

            <h1 className="text-3xl font-black tracking-tight">{t('gbao.title')}</h1>

            <h2 className="mt-6 font-bold text-primary-200 text-sm uppercase tracking-wider flex items-center gap-1.5">
              <Info size={14} />
              {t('gbao.info_title')}
            </h2>
            <p className="mt-2 text-sm text-primary-100/80 leading-relaxed font-medium">{t('gbao.info_text')}</p>

            <h2 className="mt-6 font-bold text-primary-200 text-sm uppercase tracking-wider flex items-center gap-1.5">
              <AlertTriangle size={14} />
              {t('gbao.why_title')}
            </h2>
            <p className="mt-2 text-sm text-primary-100/80 leading-relaxed font-medium">{t('gbao.why_text')}</p>
          </motion.div>

          {/* Active Applications */}
          {isAuthenticated && applications.length > 0 && (
            <motion.div
              initial={{ opacity: 0, y: 15 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.4, delay: 0.15 }}
              className="mb-8 rounded-[28px] border border-gray-150 bg-white p-6 shadow-premium"
            >
              <h2 className="mb-4 font-extrabold text-gray-900 tracking-tight text-sm flex items-center gap-1.5">
                <Clock size={16} className="text-primary-600" />
                {t('gbao.my_applications')}
              </h2>
              <div className="flex flex-col gap-3">
                {applications.map((app) => (
                  <div key={app.id} className="flex items-center justify-between rounded-2xl border border-gray-100 bg-gray-50/50 p-4 text-sm font-semibold">
                    <span className="text-gray-700">Заявка от {app.createdAt?.split('T')[0]}</span>
                    <Badge status={app.status} label={t(`gbao.status_${app.status}`)} />
                  </div>
                ))}
              </div>
            </motion.div>
          )}

          {/* Permit Request Form */}
          <motion.div
            initial={{ opacity: 0, y: 15 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.4, delay: 0.2 }}
            className="rounded-[28px] border border-gray-150 bg-white p-6 md:p-8 shadow-premium"
          >
            <h2 className="mb-6 text-lg font-black text-gray-900 tracking-tight border-b border-gray-100 pb-3.5">{t('gbao.form_title')}</h2>
            {isAuthenticated ? (
              <GbaoForm />
            ) : (
              <div className="flex flex-col items-center gap-4 py-8 text-center">
                <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-amber-50 text-amber-500 border border-amber-100 text-3xl">
                  <ShieldAlert size={28} />
                </div>
                <p className="text-sm font-semibold text-gray-500 max-w-sm mt-1">{t('gbao.login_required')}</p>
                <Link to="/login?redirect=/gbao-permit" className="mt-2 w-full max-w-[200px]">
                  <Button className="w-full rounded-2xl h-11 flex items-center justify-center gap-1.5 font-bold">
                    <span>Войти</span>
                    <ArrowRight size={14} strokeWidth={2.5} />
                  </Button>
                </Link>
              </div>
            )}
          </motion.div>

        </div>
      </main>
      <Footer />
    </div>
  );
};

export default GbaoPermitPage;
