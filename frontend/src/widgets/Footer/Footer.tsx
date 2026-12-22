import React from 'react';
import { Link } from 'react-router-dom';
import { Globe, Heart, Shield, Landmark } from 'lucide-react';

export const Footer: React.FC = () => {
  return (
    <footer className="border-t border-gray-100 bg-white/60 backdrop-blur-md mt-auto w-full">
      <div className="mx-auto max-w-7xl px-6 py-16">
        <div className="grid grid-cols-2 gap-8 md:grid-cols-4 lg:gap-12">
          {/* Section 1 */}
          <div className="flex flex-col gap-3">
            <h3 className="text-xs font-bold text-gray-400 uppercase tracking-widest">О проекте</h3>
            <ul className="flex flex-col gap-2.5 text-sm font-medium text-gray-500">
              <li><Link to="/" className="hover:text-primary-600 transition-colors">SafarTJ Platform</Link></li>
              <li><Link to="/" className="hover:text-primary-600 transition-colors">О нашей миссии</Link></li>
              <li><Link to="/" className="hover:text-primary-600 transition-colors">Эко-туризм в РТ</Link></li>
            </ul>
          </div>

          {/* Section 2 */}
          <div className="flex flex-col gap-3">
            <h3 className="text-xs font-bold text-gray-400 uppercase tracking-widest">Поддержка</h3>
            <ul className="flex flex-col gap-2.5 text-sm font-medium text-gray-500">
              <li><Link to="/" className="hover:text-primary-600 transition-colors">Центр помощи (FAQ)</Link></li>
              <li><Link to="/" className="hover:text-primary-600 transition-colors">Служба заботы</Link></li>
              <li><Link to="/" className="hover:text-primary-600 transition-colors">Правила безопасности</Link></li>
            </ul>
          </div>

          {/* Section 3 */}
          <div className="flex flex-col gap-3">
            <h3 className="text-xs font-bold text-gray-400 uppercase tracking-widest">Для партнёров</h3>
            <ul className="flex flex-col gap-2.5 text-sm font-medium text-gray-500">
              <li><Link to="/register" className="hover:text-primary-600 transition-colors">Стать хостом / гидом</Link></li>
              <li><Link to="/partner/dashboard" className="hover:text-primary-600 transition-colors">Кабинет партнёра</Link></li>
              <li><Link to="/" className="hover:text-primary-600 transition-colors">Стандарты качества</Link></li>
            </ul>
          </div>

          {/* Section 4 */}
          <div className="flex flex-col gap-3">
            <h3 className="text-xs font-bold text-gray-400 uppercase tracking-widest">Медиа & Сеть</h3>
            <ul className="flex flex-col gap-2.5 text-sm font-medium text-gray-500">
              <li><a href="#" className="hover:text-primary-600 transition-colors">Instagram</a></li>
              <li><a href="#" className="hover:text-primary-600 transition-colors">Telegram PAMIR</a></li>
              <li><a href="#" className="hover:text-primary-600 transition-colors">Facebook Community</a></li>
            </ul>
          </div>
        </div>

        {/* Bottom Panel */}
        <div className="mt-12 flex flex-col items-center justify-between gap-6 border-t border-gray-100 pt-8 sm:flex-row w-full">
          <div className="flex flex-col sm:flex-row items-center gap-2 sm:gap-6 text-sm text-gray-400">
            <span className="font-semibold text-gray-500">© 2026 SafarTJ. Все права защищены.</span>
            <div className="flex items-center gap-1.5 hover:text-gray-600 transition-colors cursor-pointer">
              <Shield size={14} />
              <span>Политика конфиденциальности</span>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex items-center gap-1.5 rounded-full bg-gray-50 border border-gray-150 px-3.5 py-1.5 text-xs font-bold text-gray-600 shadow-inner">
              <Globe size={13} className="text-gray-400" />
              <span>Таджикистан (TJS)</span>
            </div>
            <div className="flex items-center gap-1.5 rounded-full bg-gray-50 border border-gray-150 px-3.5 py-1.5 text-xs font-bold text-gray-600 shadow-inner">
              <Landmark size={13} className="text-gray-400" />
              <span>Курс НБТ</span>
            </div>
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
