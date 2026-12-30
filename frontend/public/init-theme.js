(function () {
  try {
    var html = document.documentElement;
    var theme = localStorage.getItem('invox_theme_preference');
    if (theme !== 'light' && theme !== 'dark') {
      theme = 'light';
    }
    html.setAttribute('data-theme', theme);
    html.classList.remove('theme-light', 'theme-dark');
    html.classList.add('theme-' + theme);
    var lang = localStorage.getItem('invox_lang');
    if (lang !== 'ar' && lang !== 'en') {
      lang = 'ar';
    }
    html.lang = lang;
    html.dir = lang === 'ar' ? 'rtl' : 'ltr';
  } catch (e) {}
})();
