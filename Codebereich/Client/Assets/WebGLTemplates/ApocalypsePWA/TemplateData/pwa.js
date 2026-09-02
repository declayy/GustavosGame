(function () {
  'use strict';

  var installButton = document.getElementById('pwa-install');
  var iosHint = document.getElementById('pwa-ios-hint');
  var deferredPrompt = null;
  var isIos = /iphone|ipad|ipod/i.test(window.navigator.userAgent);
  var isStandalone = window.matchMedia('(display-mode: standalone)').matches || window.navigator.standalone === true;

  function hideInstallUi() {
    if (installButton) installButton.hidden = true;
    if (iosHint) iosHint.hidden = true;
  }

  if (isStandalone) {
    hideInstallUi();
  } else if (isIos && iosHint) {
    iosHint.hidden = false;
  }

  window.addEventListener('beforeinstallprompt', function (event) {
    event.preventDefault();
    deferredPrompt = event;
    if (installButton) installButton.hidden = false;
  });

  if (installButton) {
    installButton.addEventListener('click', async function () {
      if (!deferredPrompt) return;
      deferredPrompt.prompt();
      await deferredPrompt.userChoice;
      deferredPrompt = null;
      hideInstallUi();
    });
  }

  window.addEventListener('appinstalled', function () {
    deferredPrompt = null;
    hideInstallUi();
  });

  if ('serviceWorker' in navigator) {
    navigator.serviceWorker.register('./service-worker.js', { scope: './' }).catch(function (error) {
      console.warn('PWA-Service-Worker konnte nicht registriert werden.', error);
    });
  }
}());
