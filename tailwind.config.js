/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Views/**/*.cshtml",
    "./wwwroot/**/*.html",
    "./wwwroot/**/*.js"
  ],
  theme: {
    extend: {
      colors: {
        'crown-charcoal': '#121212',
        'crown-cream': '#F7F5F0',
        'crown-cyan': '#00FFFF',
        'crown-crimson': '#DC143C'
      },
      fontFamily: {
        'display': ['"Playfair Display"', 'serif'],
        'sans': ['Inter', '"Helvetica Neue"', 'sans-serif']
      }
    },
  },
  plugins: [],
}
