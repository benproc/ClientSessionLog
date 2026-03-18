const registerServiceWorker = async () => {
  if (!("serviceWorker" in navigator)) {
    return;
  }

  try {
    const registration = await navigator.serviceWorker.register("/service-worker.js");
    if (registration.sync) {
      await registration.sync.register("session-queue-sync");
    }
  } catch (error) {
    console.warn("PWA bootstrap registration failed", error);
  }
};

void registerServiceWorker();
