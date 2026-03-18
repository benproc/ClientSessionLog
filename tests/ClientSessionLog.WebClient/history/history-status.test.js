import { JSDOM } from "jsdom";
import { describe, expect, it } from "vitest";
import { renderQueueItems } from "../../../src/ClientSessionLog.Web/wwwroot/js/offline-queue/history-status.js";

describe("history status rendering", () => {
  it("renders pending and failed queue items with distinct status labels", () => {
    const dom = new JSDOM(`
      <div>
        <div data-history-empty-state>Empty</div>
        <ul data-history-list></ul>
      </div>
    `);

    renderQueueItems(dom.window.document, [
      {
        localId: "pending-1",
        clientCode: "A003",
        sessionDate: "2026-03-18",
        fee: 65,
        location: "Ab Natural Health",
        syncStatus: "pending"
      },
      {
        localId: "failed-1",
        clientCode: "A004",
        sessionDate: "2026-03-17",
        fee: 55,
        location: "Clinic",
        syncStatus: "failed",
        lastSyncError: "Workbook unavailable"
      }
    ]);

    const html = dom.window.document.body.textContent;
    expect(html).toContain("Pending Sync");
    expect(html).toContain("Failed Sync");
    expect(html).toContain("Workbook unavailable");
  });
});
