import { getAllRecords, putRecord } from "./db.js";

export const enqueueSession = async (queueItem) => {
  await putRecord("session-queue", queueItem);
  return queueItem;
};

export const readQueue = async () => {
  return getAllRecords("session-queue");
};
