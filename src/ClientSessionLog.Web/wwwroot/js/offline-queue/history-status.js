import { readQueue } from "./session-queue.js";

export const formatStatusLabel = (status) => {
  switch (String(status).toLowerCase()) {
    case "failed":
      return "Failed Sync";
    case "syncing":
      return "Syncing";
    default:
      return "Pending Sync";
  }
};

export const renderQueueItems = (doc, queueItems) => {
  const historyList = doc.querySelector("[data-history-list]");
  const emptyState = doc.querySelector("[data-history-empty-state]");

  if (!historyList) {
    return 0;
  }

  historyList.querySelectorAll("[data-local-history-item]").forEach((item) => item.remove());

  const relevantItems = [...queueItems]
    .filter((item) => ["pending", "failed", "syncing"].includes(String(item.syncStatus).toLowerCase()))
    .sort((left, right) => String(right.sessionDate).localeCompare(String(left.sessionDate)));

  for (const item of relevantItems) {
    const listItem = doc.createElement("li");
    listItem.dataset.localHistoryItem = "true";

    const details = [
      item.clientCode,
      item.sessionDate,
      item.location,
      Number(item.fee).toFixed(2),
      formatStatusLabel(item.syncStatus),
      item.lastSyncError
    ].filter(Boolean);

    listItem.textContent = details.join(" ");
    historyList.prepend(listItem);
  }

  if (emptyState) {
    emptyState.hidden = historyList.children.length > 0;
  }

  return relevantItems.length;
};

export const hydrateHistoryFromQueue = async (doc = document) => {
  try {
    const queueItems = await readQueue();
    return renderQueueItems(doc, queueItems);
  } catch (_error) {
    return 0;
  }
};

if (typeof document !== "undefined") {
  void hydrateHistoryFromQueue();
}
