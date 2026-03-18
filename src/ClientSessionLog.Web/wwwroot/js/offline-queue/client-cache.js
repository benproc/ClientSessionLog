import { getAllRecords, putRecord } from "./db.js";

export const hydrateClientCache = async (clients) => {
  for (const client of clients) {
    await putRecord("client-cache", client);
  }
};

export const readClientCache = async () => {
  return getAllRecords("client-cache");
};
