import React, { useState } from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useDispatch } from 'react-redux';
import { motion, AnimatePresence } from 'framer-motion';
import { useAuth } from '../../shared/lib/hooks/useAuth';
import { logout } from '../../features/auth';
import { Menu, X, ChevronDown, User as UserIcon, LogOut, Compass, Map, FileText, Bookmark, Calendar } from 'lucide-react';

const LANGUAGES = [
  { code: 'ru', label: 'RU', flag: '🇷🇺' },
  { code: 'en', label: 'EN', flag: '🇬🇧' },
  { code: 'tj', label: 'TJ', flag: '🇹🇯' },
];

export const Header: React.FC = () => {
  const { t, i18n } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const location = useLocation();
  const { isAuthenticated, user } = useAuth();

  const [langOpen, setLangOpen] = useState(false);
  const [userMenuOpen, setUserMenuOpen] = useState(false);
  const [mobileOpen, setMobileOpen] = useState(false);

  const changeLang = (code: string) => {
    i18n.changeLanguage(code);
    localStorage.setItem('safartj_lang', code);
    setLangOpen(false);
  };

  const handleLogout = () => {
    dispatch(logout() as any);
    setUserMenuOpen(false);
    navigate('/');
  };

  const currentLang = LANGUAGES.find((l) => l.code === i18n.language) || LANGUAGES[0];

  const menuItems = [
    { path: '/search', label: t('nav.search'), icon: Compass },
    { path: '/map', label: t('nav.map'), icon: Map },
    { path: '/gbao-permit', label: 'GBAO', icon: FileText },
  ];

  return (
    <header className="sticky top-0 z-50 glass-panel border-b border-gray-200/40 w-full">
      <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
        {/* Logo */}
        <Link to="/" className="flex items-center gap-2.5 text-xl font-bold tracking-tight text-primary-600 hover:opacity-90 transition-opacity">
          <motion.div
            animate={{ rotate: [0, 5, -5, 0] }}
            transition={{ duration: 4, repeat: Infinity, ease: "easeInOut" }}
            className="text-2xl"
          >
            🏔️
          </motion.div>
          <span className="font-extrabold bg-gradient-to-r from-primary-700 to-primary-500 bg-clip-text text-transparent">SafarTJ</span>
        </Link>

        {/* Desktop Nav */}
        <nav className="hidden md:flex items-center gap-8 text-sm font-semibold text-gray-600">
          {menuItems.map((item) => {
            const isActive = location.pathname === item.path;
            return (
              <Link
                key={item.path}
                to={item.path}
                className={`relative py-1.5 transition-colors duration-300 hover:text-primary-600 ${isActive ? 'text-primary-600 font-bold' : 'text-gray-600'}`}
              >
                {item.label}
                {isActive && (
                  <motion.div
                    layoutId="activeNavIndicator"
                    className="absolute bottom-0 left-0 right-0 h-0.5 bg-primary-500 rounded-full"
                    transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                  />
                )}
              </Link>
            );
          })}
        </nav>

        {/* Right controls */}
        <div className="flex items-center gap-4">
          {/* Language Switcher */}
          <div className="relative">
            <button
              onClick={() => setLangOpen((o) => !o)}
              className="flex items-center gap-1.5 rounded-full bg-gray-50/50 hover:bg-gray-100/80 border border-gray-200/50 px-3 py-1.5 text-sm font-semibold text-gray-700 transition-all cursor-pointer"
            >
              <span>{currentLang.flag}</span>
              <span className="hidden sm:inline text-xs tracking-wide">{currentLang.label}</span>
              <ChevronDown size={14} className={`text-gray-400 transition-transform ${langOpen ? 'rotate-180' : ''}`} />
            </button>
            <AnimatePresence>
              {langOpen && (
                <motion.div
                  initial={{ opacity: 0, scale: 0.95, y: 10 }}
                  animate={{ opacity: 1, scale: 1, y: 0 }}
                  exit={{ opacity: 0, scale: 0.95, y: 10 }}
                  className="absolute right-0 top-full mt-2 w-32 rounded-2xl border border-gray-100 bg-white p-1.5 shadow-premium z-50"
                >
                  {LANGUAGES.map((lang) => (
                    <button
                      key={lang.code}
                      onClick={() => changeLang(lang.code)}
                      className={`flex w-full items-center gap-2.5 px-3.5 py-2.5 text-sm rounded-xl hover:bg-gray-50 transition-colors cursor-pointer ${i18n.language === lang.code ? 'text-primary-600 bg-primary-50/40 font-bold' : 'text-gray-700'}`}
                    >
                      <span>{lang.flag}</span>
                      <span>{lang.label}</span>
                    </button>
                  ))}
                </motion.div>
              )}
            </AnimatePresence>
          </div>

          {/* Auth Button/Menu */}
          {isAuthenticated ? (
            <div className="relative">
              <button
                onClick={() => setUserMenuOpen((o) => !o)}
                className="flex items-center gap-2 rounded-full hover:bg-gray-50 border border-gray-150 p-1 pr-3 transition-colors cursor-pointer"
              >
                <div className="flex h-8 w-8 items-center justify-center rounded-full bg-gradient-to-tr from-primary-600 to-primary-400 text-xs font-bold text-white shadow-sm shadow-primary-500/10">
                  {user?.firstName?.[0] || 'U'}
                </div>
                <span className="hidden md:inline text-xs font-bold text-gray-700">{user?.firstName}</span>
                <ChevronDown size={14} className="text-gray-400" />
              </button>
              <AnimatePresence>
                {userMenuOpen && (
                  <motion.div
                    initial={{ opacity: 0, scale: 0.95, y: 10 }}
                    animate={{ opacity: 1, scale: 1, y: 0 }}
                    exit={{ opacity: 0, scale: 0.95, y: 10 }}
                    className="absolute right-0 top-full mt-2 w-52 rounded-2xl border border-gray-100 bg-white p-2 shadow-premium z-50"
                  >
                    <div className="px-3 py-2 border-b border-gray-50 mb-1">
                      <p className="text-xs font-medium text-gray-400">Аккаунт</p>
                      <p className="text-sm font-bold text-gray-800 truncate">{user?.email}</p>
                    </div>
                    <Link to="/profile" onClick={() => setUserMenuOpen(false)} className="flex items-center gap-2 px-3 py-2.5 text-sm text-gray-700 rounded-xl hover:bg-gray-50 transition-colors">
                      <UserIcon size={16} className="text-gray-400" /> {t('nav.profile')}
                    </Link>
                    <Link to="/profile/bookings" onClick={() => setUserMenuOpen(false)} className="flex items-center gap-2 px-3 py-2.5 text-sm text-gray-700 rounded-xl hover:bg-gray-50 transition-colors">
                      <Calendar size={16} className="text-gray-400" /> {t('nav.bookings')}
                    </Link>
                    <Link to="/profile/favorites" onClick={() => setUserMenuOpen(false)} className="flex items-center gap-2 px-3 py-2.5 text-sm text-gray-700 rounded-xl hover:bg-gray-50 transition-colors">
                      <Bookmark size={16} className="text-gray-400" /> {t('nav.favorites')}
                    </Link>
                    <hr className="my-1.5 border-gray-100" />
                    <button onClick={handleLogout} className="flex w-full items-center gap-2 px-3 py-2.5 text-sm text-rose-600 rounded-xl hover:bg-rose-50/50 transition-colors cursor-pointer font-semibold">
                      <LogOut size={16} /> {t('nav.logout')}
                    </button>
                  </motion.div>
                )}
              </AnimatePresence>
            </div>
          ) : (
            <div className="hidden sm:flex items-center gap-3">
              <Link to="/login" className="px-4 py-2 text-sm font-bold text-gray-600 hover:text-primary-600 transition-colors">{t('nav.login')}</Link>
              <Link to="/register" className="bg-primary-600 hover:bg-primary-700 text-white rounded-full px-5 py-2 text-sm font-bold shadow-sm shadow-primary-500/10 transition-all duration-300 hover:shadow-md hover:scale-[1.02] active:scale-[0.98]">{t('nav.register')}</Link>
            </div>
          )}

          {/* Mobile burger */}
          <button
            className="md:hidden rounded-full p-2 bg-gray-50/50 border border-gray-200/30 hover:bg-gray-100 transition-colors cursor-pointer"
            onClick={() => setMobileOpen((o) => !o)}
            aria-label="Menu"
          >
            {mobileOpen ? <X size={20} className="text-gray-700" /> : <Menu size={20} className="text-gray-700" />}
          </button>
        </div>
      </div>

      {/* Mobile nav */}
      <AnimatePresence>
        {mobileOpen && (
          <motion.div
            initial={{ opacity: 0, height: 0 }}
            animate={{ opacity: 1, height: 'auto' }}
            exit={{ opacity: 0, height: 0 }}
            className="md:hidden border-t border-gray-100 bg-white/95 backdrop-blur-md px-6 pb-6 pt-3 flex flex-col gap-3 shadow-inner"
          >
            {menuItems.map((item) => (
              <Link
                key={item.path}
                to={item.path}
                onClick={() => setMobileOpen(false)}
                className="flex items-center gap-2.5 py-2.5 text-base font-semibold text-gray-700 hover:text-primary-600 transition-colors"
              >
                <item.icon size={18} className="text-gray-400" />
                {item.label}
              </Link>
            ))}
            {!isAuthenticated && (
              <div className="flex flex-col gap-2 mt-2 pt-4 border-t border-gray-50">
                <Link to="/login" onClick={() => setMobileOpen(false)} className="flex justify-center py-2.5 rounded-full border border-gray-200 text-sm font-bold text-gray-700 hover:bg-gray-50 transition-colors">{t('nav.login')}</Link>
                <Link to="/register" onClick={() => setMobileOpen(false)} className="flex justify-center py-2.5 rounded-full bg-primary-600 text-sm font-bold text-white hover:bg-primary-700 transition-colors">{t('nav.register')}</Link>
              </div>
            )}
          </motion.div>
        )}
      </AnimatePresence>
    </header>
  );
};

export default Header;
