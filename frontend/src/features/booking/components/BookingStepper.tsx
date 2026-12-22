import React from 'react';
import { useTranslation } from 'react-i18next';
import { Check } from 'lucide-react';
import { motion } from 'framer-motion';

interface BookingStepperProps {
  currentStep: number;
}

export const BookingStepper: React.FC<BookingStepperProps> = ({ currentStep }) => {
  const { t } = useTranslation();
  const steps = [
    { num: 1, label: 'Выбор дат' },
    { num: 2, label: 'Контакты' },
    { num: 3, label: 'Оплата' },
  ];

  return (
    <div className="flex items-center justify-center gap-1.5 mb-8 w-full">
      {steps.map((step, idx) => {
        const isCompleted = currentStep > step.num;
        const isActive = currentStep === step.num;

        return (
          <div key={step.num} className="flex items-center">
            <div className="flex flex-col items-center gap-1.5">
              <motion.div
                initial={false}
                animate={{
                  backgroundColor: isCompleted || isActive ? 'rgb(45, 106, 79)' : 'rgb(243, 244, 246)',
                  color: isCompleted || isActive ? '#fff' : '#9ca3af',
                  scale: isActive ? 1.05 : 1,
                }}
                className="flex h-8 w-8 items-center justify-center rounded-full text-xs font-bold border border-gray-200/50 shadow-sm"
              >
                {isCompleted ? <Check size={14} strokeWidth={3} /> : step.num}
              </motion.div>
              <span className={`text-[10px] font-bold uppercase tracking-wider ${isActive ? 'text-primary-600' : 'text-gray-400'}`}>
                {step.label}
              </span>
            </div>
            {idx < steps.length - 1 && (
              <div className="h-0.5 w-16 mb-4 mx-3 rounded-full bg-gray-200 overflow-hidden">
                <motion.div
                  initial={{ width: 0 }}
                  animate={{ width: isCompleted ? '100%' : '0%' }}
                  className="h-full bg-primary-600"
                  transition={{ duration: 0.3 }}
                />
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
};

export default BookingStepper;
