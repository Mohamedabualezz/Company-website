/* INVOX Web Push Service Worker */

self.addEventListener('install', () => {
  self.skipWaiting();
});

self.addEventListener('activate', (event) => {
  event.waitUntil(self.clients.claim());
});

self.addEventListener('push', (event) => {
  let data = {};

  if (event.data) {
    try {
      data = event.data.json();
    } catch {
      data = {
        title: 'INVOX',
        body: event.data.text() || 'You have a new notification.'
      };
    }
  }

  const title = data.title || 'INVOX';
  const options = {
    body: data.body || 'You have a new notification.',
    icon: data.icon || '/apple-touch-icon.png',
    badge: data.badge || '/favicon-32x32.png',
    tag: data.tag || 'invox-notification',
    renotify: Boolean(data.tag),
    dir: 'auto',
    data: {
      url: data.url || '/',
      type: data.type || 'general',
      entityId: data.entityId || null
    }
  };

  event.waitUntil(self.registration.showNotification(title, options));
});

self.addEventListener('notificationclick', (event) => {
  event.notification.close();

  const targetPath = (event.notification.data && event.notification.data.url) || '/';
  const targetUrl = new URL(targetPath, self.location.origin).href;

  event.waitUntil(
    self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then((windowClients) => {
      for (const client of windowClients) {
        if (client.url.startsWith(self.location.origin) && 'focus' in client) {
          client.focus();
          if ('navigate' in client) {
            return client.navigate(targetUrl).catch(() => client);
          }
          return client;
        }
      }

      if (self.clients.openWindow) {
        return self.clients.openWindow(targetUrl);
      }

      return undefined;
    })
  );
});
