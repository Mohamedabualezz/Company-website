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

    // Preload cached hero background image on the home page before Angular boots (CSP-safe external script)
    var path = window.location && window.location.pathname ? window.location.pathname : '/';
    if (path === '/' || path === '') {
      var rawHero = localStorage.getItem('invox_hero_settings_v1');
      if (rawHero) {
        var hero = JSON.parse(rawHero);
        var hasVideo = hero && typeof hero.backgroundVideoUrl === 'string' && hero.backgroundVideoUrl.trim().length > 0;
        var bg = hero && typeof hero.backgroundImageUrl === 'string' ? hero.backgroundImageUrl.trim() : '';
        if (!hasVideo && bg) {
          var normalized = bg.charAt(0) === '/' || /^https?:\/\//i.test(bg) ? bg : '/' + bg;
          if ((normalized.charAt(0) === '/' && normalized.charAt(1) !== '/') || /^https?:\/\//i.test(normalized)) {
            var link = document.createElement('link');
            link.rel = 'preload';
            link.as = 'image';
            link.href = normalized;
            link.setAttribute('fetchpriority', 'high');
            document.head.appendChild(link);
          }
        }
      }
    }
  } catch (e) {}
})();
