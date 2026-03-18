# Data Model: Therapy Session Logging

## Overview

The application has two durable data tiers:

- Back-end system of record: the existing Office 365 workbook tables `ClientMaster` and `ClientHours`
- Device-local offline tier: cached client defaults and a pending session queue stored in IndexedDB

The application model preserves workbook compatibility while adding local queue state required for offline capture and reconnect synchronization.

## Entities

### ClientMasterEntry

Represents one client row from the `ClientMaster` worksheet table and its locally cached equivalent.

| Field | Type | Source | Required | Rules |
|---|---|---|---|---|
| clientCode | string | `Client` | Yes | Unique identifier; required; trimmed; case-preserving |
| isCurrent | boolean | `Current` | Yes | `1`, `1.0`, `1.00`, `true`, `yes` map to active |
| defaultFee | decimal | `DefaultFee` | Yes | Must be numeric and greater than or equal to 0 |
| defaultLocation | string | `DefaultLocation` | Yes | Required for active clients; trimmed |
| lastSyncedAtUtc | datetime | local cache metadata | Yes | Timestamp of last successful client cache refresh |

Validation rules:
- `clientCode` must be unique within the client table.
- Active clients must have a default fee and default location.
- Inactive clients may be excluded from selection UI and offline cache refresh results.

Relationships:
- One `ClientMasterEntry` can have many `SessionRecord` entries.
- One `ClientMasterEntry` can be referenced by many `OfflineSessionQueueItem` entries.

### SessionDraft

Represents the client-facing editable session before local save or synchronization.

| Field | Type | Required | Rules |
|---|---|---|---|
| clientCode | string | Yes | Must reference a cached active client |
| sessionDate | date | Yes | Defaults to today |
| hours | decimal | Yes | Defaults to `1`; must be greater than `0` |
| visitType | string | Yes | Defaults to `p` |
| fee | decimal | Yes | Defaults from selected client; must be non-negative |
| location | string | Yes | Defaults from selected client; required |

State transitions:
- Draft -> Validation error
- Draft -> Queued offline session
- Draft -> Synchronized session

### OfflineSessionQueueItem

Represents a locally stored session awaiting or undergoing synchronization.

| Field | Type | Source | Required | Rules |
|---|---|---|---|---|
| localId | string | local | Yes | Client-generated unique identifier; stable across retries |
| clientCode | string | local | Yes | Must reference cached client data |
| sessionDate | date | local | Yes | Stored in normalized date form |
| hours | decimal | local | Yes | Must be positive |
| visitType | string | local | Yes | Workbook-compatible code |
| fee | decimal | local | Yes | Explicit fee value to write to workbook |
| location | string | local | Yes | Explicit location value to write to workbook |
| createdAtUtc | datetime | local | Yes | Queue insertion timestamp |
| syncStatus | enum | local | Yes | `pending`, `syncing`, `synced`, `failed` |
| syncAttemptCount | integer | local | Yes | Starts at `0`; increments per sync attempt |
| lastSyncAttemptAtUtc | datetime? | local | No | Null until first attempt |
| lastSyncError | string? | local | No | Sanitized operational error summary |
| backendRowReference | string? | derived | No | Stores confirmed workbook reference when available |

Validation rules:
- `localId` must be unique within the device queue.
- All fields required for workbook append must be present before status moves to `syncing`.
- `syncStatus = synced` requires a confirmed successful workbook write.

State transitions:
- `pending` -> `syncing`
- `syncing` -> `synced`
- `syncing` -> `failed`
- `failed` -> `syncing`

### SessionRecord

Represents one synchronized client session row from the `ClientHours` worksheet table.

| Field | Type | Source | Required | Rules |
|---|---|---|---|---|
| rowIndex | integer | Graph row metadata | Yes | Stable workbook row reference for display and diagnostics |
| clientCode | string | `Client` | Yes | Must reference an existing client |
| sessionDate | date | `Date` | Yes | Workbook-compatible date |
| hours | decimal | `Hours` | Yes | Positive |
| visitType | string | `Private?` | Yes | Workbook-compatible code |
| fee | decimal? | `Fee` | Conditionally | Required for all new synchronized writes; may be blank in legacy rows |
| location | string | `Locations` | Yes | Required |
| syncId | string? | `SyncId` | Conditionally | Required for all newly synchronized writes; blank permitted for legacy rows |
| feeSource | enum | derived | Yes | `explicit` or `client-default-fallback` |

Validation rules:
- `clientCode` must exist in `ClientMasterEntry`.
- `sessionDate` must be a valid calendar date.
- `hours` must be positive.
- `location` is required.

Relationships:
- Many `SessionRecord` entries belong to one `ClientMasterEntry`.

`SyncId` rules:
- `SyncId` is a dedicated text column on the `ClientHours` table.
- Existing rows created before offline-sync support may leave `SyncId` blank.
- New synchronized writes must always populate `SyncId`.
- `SyncId` values must be unique across synchronized rows.
- `SyncId` is immutable after the row is created.

### CurrentMonthSummary

Represents the calculated summary for the current calendar month based on synchronized workbook rows.

| Field | Type | Derived From | Required | Rules |
|---|---|---|---|---|
| monthStart | date | system date | Yes | First day of current month |
| monthEnd | date | system date | Yes | Last day of current month |
| totalFees | decimal | synchronized `SessionRecord.fee` | Yes | Sum of synchronized current-month fees after fallback resolution |
| totalSessions | integer | synchronized row count | Yes | Count of synchronized current-month rows |
| locations | list of LocationSessionSummary | grouped synchronized sessions | Yes | One entry per location |
| pendingOfflineCount | integer | local queue | Yes | Count of unsynchronized current-month local sessions, displayed separately if needed |

### LocationSessionSummary

Represents one location group within the current-month summary.

| Field | Type | Derived From | Required | Rules |
|---|---|---|---|---|
| location | string | `SessionRecord.location` | Yes | Grouping key |
| sessionCount | integer | grouped synchronized sessions | Yes | Count of synchronized sessions for that location |

## Derived and Compatibility Rules

- New session entries must always persist explicit `fee` and `location` values in the queue and in synchronized workbook writes.
- New synchronized workbook writes must always persist `SyncId` alongside the business fields.
- Legacy workbook rows with blank `Fee` use the current client default fee for summary calculations and are marked with `feeSource = client-default-fallback`.
- History view merges synchronized workbook rows with local queue entries, with local queue state visibly marked.
- Monthly summary totals are based on synchronized workbook rows only; pending offline rows must not inflate back-end totals.
- Cached client data must be refreshed online before the app can guarantee offline entry for newly changed clients.

## Data Integrity Considerations

- Workbook writes remain append-only for MVP; edit and delete flows are out of scope.
- Queue processing must be idempotent or correlation-safe to avoid duplicate workbook rows after reconnect retries.
- Validation occurs before queue insertion and again before synchronization.
- Workbook column names remain contract-sensitive integration points.
- `ClientHours.SyncId` is the durable workbook correlation field used to make reconnect retries duplicate-safe.
