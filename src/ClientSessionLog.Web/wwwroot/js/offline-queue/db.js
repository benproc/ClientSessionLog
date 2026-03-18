const databaseName = "client-session-log";
const databaseVersion = 1;

export const openDatabase = () => new Promise((resolve, reject) => {
  const request = indexedDB.open(databaseName, databaseVersion);

  request.onupgradeneeded = () => {
    const database = request.result;
    if (!database.objectStoreNames.contains("client-cache")) {
      database.createObjectStore("client-cache", { keyPath: "clientCode" });
    }
    if (!database.objectStoreNames.contains("session-queue")) {
      database.createObjectStore("session-queue", { keyPath: "localId" });
    }
  };

  request.onsuccess = () => resolve(request.result);
  request.onerror = () => reject(request.error);
});

export const putRecord = async (storeName, value) => {
  const database = await openDatabase();
  await new Promise((resolve, reject) => {
    const transaction = database.transaction(storeName, "readwrite");
    transaction.objectStore(storeName).put(value);
    transaction.oncomplete = () => resolve();
    transaction.onerror = () => reject(transaction.error);
  });
};

export const getAllRecords = async (storeName) => {
  const database = await openDatabase();
  return new Promise((resolve, reject) => {
    const transaction = database.transaction(storeName, "readonly");
    const request = transaction.objectStore(storeName).getAll();
    request.onsuccess = () => resolve(request.result ?? []);
    request.onerror = () => reject(request.error);
  });
};
