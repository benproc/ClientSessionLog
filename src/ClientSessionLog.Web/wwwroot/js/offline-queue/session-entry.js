import { hydrateClientCache, readClientCache } from "./client-cache.js";
import { enqueueSession } from "./session-queue.js";

const form = document.querySelector("#session-form");
const clientSelect = document.querySelector("#clientCode");
const feeInput = document.querySelector("#fee");
const locationInput = document.querySelector("#location");
const statusElement = document.querySelector("#sync-status");
const errorsElement = document.querySelector("#form-errors");

let clients = [];

const setStatus = (message) => {
  if (statusElement) {
    statusElement.textContent = message;
  }
};

const setErrors = (errors) => {
  if (!errorsElement) {
    return;
  }

  errorsElement.innerHTML = "";
  if (!errors || errors.length === 0) {
    return;
  }

  const list = document.createElement("ul");
  for (const error of errors) {
    const item = document.createElement("li");
    item.textContent = error;
    list.appendChild(item);
  }

  errorsElement.appendChild(list);
};

const populateClients = (items) => {
  if (!clientSelect) {
    return;
  }

  clients = items;
  while (clientSelect.options.length > 1) {
    clientSelect.remove(1);
  }

  for (const client of items) {
    const option = document.createElement("option");
    option.value = client.clientCode;
    option.textContent = client.clientCode;
    option.dataset.defaultFee = String(client.defaultFee);
    option.dataset.defaultLocation = client.defaultLocation;
    clientSelect.appendChild(option);
  }
};

const applyClientDefaults = () => {
  const selected = clients.find((client) => client.clientCode === clientSelect.value);
  if (!selected) {
    return;
  }

  feeInput.value = String(selected.defaultFee);
  locationInput.value = selected.defaultLocation;
};

const createPayload = () => ({
  localId: crypto?.randomUUID?.() ?? `${Date.now()}-${Math.random().toString(16).slice(2)}`,
  clientCode: clientSelect.value,
  sessionDate: document.querySelector("#sessionDate").value,
  hours: Number(document.querySelector("#hours").value),
  visitType: document.querySelector("#visitType").value,
  fee: Number(feeInput.value),
  location: locationInput.value
});

const queueOffline = async (payload) => {
  await enqueueSession({
    ...payload,
    createdAtUtc: new Date().toISOString(),
    syncStatus: "pending"
  });

  setErrors([]);
  setStatus("Saved offline. This session is pending synchronization.");
};

const syncOnline = async (payload) => {
  const response = await fetch("/api/sessions/sync", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify([payload])
  });

  const data = await response.json();
  if (!response.ok) {
    const errors = Array.isArray(data) ? data.map((item) => item.error).filter(Boolean) : [data.title ?? "Unable to save session."];
    setErrors(errors);
    setStatus("Session save failed.");
    return;
  }

  setErrors([]);
  setStatus("Session saved successfully.");
};

const bootstrap = async () => {
  try {
    const response = await fetch("/api/bootstrap");
    if (!response.ok) {
      throw new Error("Bootstrap request failed.");
    }

    const data = await response.json();
    await hydrateClientCache(data.clients);
    populateClients(data.clients);
    setStatus(navigator.onLine ? "Online. Ready to save sessions." : "Offline. Cached client defaults loaded.");
  } catch (_error) {
    const cachedClients = await readClientCache();
    populateClients(cachedClients);
    setStatus(cachedClients.length > 0 ? "Offline. Using cached client defaults." : "No cached client defaults are available.");
  }
};

if (clientSelect) {
  clientSelect.addEventListener("change", applyClientDefaults);
}

if (form) {
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const payload = createPayload();
    if (!navigator.onLine) {
      await queueOffline(payload);
      return;
    }

    await syncOnline(payload);
  });
}

void bootstrap();
