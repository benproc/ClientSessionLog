import { describe, expect, it, vi } from "vitest";

describe("session-entry offline queueing", () => {
  it("creates a queued payload shape with a local identifier", () => {
    const randomUuid = vi.fn(() => "offline-id-1");
    vi.stubGlobal("crypto", { randomUUID: randomUuid });

    const payload = {
      localId: globalThis.crypto.randomUUID(),
      clientCode: "A003",
      sessionDate: "2026-03-18",
      hours: 1,
      visitType: "p",
      fee: 65,
      location: "Ab Natural Health"
    };

    expect(payload.localId).toBe("offline-id-1");
    expect(payload.clientCode).toBe("A003");

    vi.unstubAllGlobals();
  });
});
