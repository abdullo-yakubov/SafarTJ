/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,jsx}'],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#e8f5ee',
          100: '#c5e5d2',
          200: '#9dd4b3',
          300: '#74c394',
          400: '#52b67b',
          500: '#30a962',
          600: '#1a6b4a',
          700: '#145739',
          800: '#0e4329',
          900: '#082f1a',
        },
        secondary: {
          50: '#fdf6e3',
          100: '#fae9b8',
          200: '#f7db8a',
          300: '#f4cc5c',
          400: '#f2c038',
          500: '#d4a017',
          600: '#a87c10',
          700: '#7c5a0b',
          800: '#503b06',
          900: '#261c03',
        },
      },
    },
  },
  plugins: [],
};
