import React, { useState, useEffect } from 'react';
import { useParams, useSearchParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Header } from '../../widgets/Header/Header';
import { Footer } from '../../widgets/Footer/Footer';
import { BookingStepper } from '../../features/booking/components/BookingStepper';
import { Step1Details } from '../../features/booking/components/Step1Details';
import { Step2Contacts } from '../../features/booking/components/Step2Contacts';
import { Step3Payment } from '../../features/booking/components/Step3Payment';
import { Spinner } from '../../shared/ui/Spinner';
import { useProperty } from '../../shared/api/apiHooks';
import { motion, AnimatePresence } from 'framer-motion';

export const BookingPage: React.FC = () => {
  const { propertyId } = useParams<{ propertyId: string }>();
  const [searchParams] = useSearchParams();
  const [currentStep, setStep] = useState<number>(1);
  const [formData, setFormData] = useState<any>({
    checkIn: '',
    checkOut: '',
    guests: 1,
    comment: '',
    firstName: '',
    lastName: '',
    phone: '',
    email: '',
  });

  const { data: property, isLoading } = useProperty(propertyId || '');

  useEffect(() => {
    setFormData((prev: any) => ({
      ...prev,
      checkIn: searchParams.get('checkIn') || '',
      checkOut: searchParams.get('checkOut') || '',
      guests: Number(searchParams.get('guests')) || 1,
    }));
  }, [searchParams]);

  if (isLoading) return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <div className="flex flex-1 flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <span className="text-xs font-bold text-gray-400 uppercase tracking-widest animate-pulse">Инициализируем бронирование...</span>
      </div>
    </div>
  );

  return (
    <div className="flex min-h-screen flex-col bg-[#FAFAF8]">
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-xl px-6 py-14 flex flex-col items-center">
          <BookingStepper currentStep={currentStep} />

          <motion.div
            layout
            className="w-full rounded-[28px] border border-gray-150 bg-white p-6 md:p-8 shadow-premium"
          >
            <AnimatePresence mode="wait">
              {currentStep === 1 && property && (
                <motion.div
                  key="step1"
                  initial={{ opacity: 0, x: -10 }}
                  animate={{ opacity: 1, x: 0 }}
                  exit={{ opacity: 0, x: 10 }}
                  transition={{ duration: 0.2 }}
                >
                  <Step1Details
                    property={property}
                    formData={formData}
                    setFormData={setFormData}
                    setStep={setStep}
                  />
                </motion.div>
              )}
              {currentStep === 2 && (
                <motion.div
                  key="step2"
                  initial={{ opacity: 0, x: -10 }}
                  animate={{ opacity: 1, x: 0 }}
                  exit={{ opacity: 0, x: 10 }}
                  transition={{ duration: 0.2 }}
                >
                  <Step2Contacts
                    formData={formData}
                    setFormData={setFormData}
                    setStep={setStep}
                  />
                </motion.div>
              )}
              {currentStep === 3 && property && (
                <motion.div
                  key="step3"
                  initial={{ opacity: 0, x: -10 }}
                  animate={{ opacity: 1, x: 0 }}
                  exit={{ opacity: 0, x: 10 }}
                  transition={{ duration: 0.2 }}
                >
                  <Step3Payment
                    property={property}
                    formData={formData}
                    setStep={setStep}
                  />
                </motion.div>
              )}
            </AnimatePresence>
          </motion.div>
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default BookingPage;
