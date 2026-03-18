# Research: Therapy Session Logging

## Decision 1: Deliver as a single installable responsive web application with offline support

- Decision: Build one ASP.NET Core web application that behaves as a progressive web app (PWA), serves browser users on desktop, iOS, and Android, and adds a small client-side offline layer for caching and deferred sync.
- Rationale: Offline capture now makes a purely server-rendered online-only app insufficient. A single PWA preserves the constitution's simplicity goals while avoiding separate native mobile apps or a fully separate SPA plus API system.
- Alternatives considered:
  - Native iOS and Android apps: Rejected because they add significant build and maintenance overhead for a handful of users.
  - Separate SPA frontend plus backend API: Rejected because it adds another deployable layer when the product only needs a plain interface and a small sync queue.
  - Online-only web app: Rejected because it cannot satisfy the offline capture requirement.

## Decision 2: Keep the existing Office 365 workbook as the system of record

- Decision: Keep the existing Excel workbook in Office 365 as the authoritative back-end data store, reading from `ClientMaster` and appending synchronized session rows to `ClientHours`.
- Rationale: The workbook already exists, the user wants to continue using it, and introducing another durable back-end store would create dual-write integrity risks.
- Alternatives considered:
  - Add a relational database and sync back to Excel: Rejected because it breaks simplicity and creates two sources of truth.
  - Replace Excel entirely: Rejected because it would require migration outside the requested scope.

## Decision 3: Use Microsoft Graph Excel APIs for synchronized back-end reads and writes

- Decision: Use Microsoft Graph Excel REST APIs with persistent workbook sessions for grouped operations against workbook tables.
- Rationale: Microsoft Graph supports listing workbook table rows and adding rows to workbook tables in Office 365 business storage, which matches the workbook-backed design.
- Alternatives considered:
  - Direct file access via synced storage: Rejected because it is brittle and unsuitable for shared mobile/browser access.
  - CSV export/import workflow: Rejected because it would not provide live history and summary behavior.

## Decision 4: Use delegated Microsoft 365 sign-in, not app-only writes

- Decision: Authenticate users with Microsoft 365 and call Microsoft Graph using delegated permissions, with `Files.ReadWrite` as the least-privilege workbook write permission.
- Rationale: Microsoft Graph Excel row-add support is delegated-only for this workflow. This fits the small-user model where each signed-in user already has access to the workbook.
- Alternatives considered:
  - App-only service principal writes: Rejected because workbook row insertion does not support application permissions for this scenario.
  - Anonymous access: Rejected because the workbook is protected in Office 365.

## Decision 5: Store offline queue and client defaults locally with IndexedDB

- Decision: Store cached client defaults and pending offline session entries in IndexedDB on the device.
- Rationale: IndexedDB supports structured client-side storage at meaningful size and is broadly appropriate for offline-capable web apps. It is better suited than localStorage for queued structured records.
- Alternatives considered:
  - localStorage: Rejected because it is too limited and not appropriate for a structured offline queue.
  - File-based downloads/uploads: Rejected because they complicate the user workflow and weaken integrity.

## Decision 6: Use service workers for offline shell caching, but not as the only sync mechanism

- Decision: Use a service worker to cache the app shell and enable offline loading, while implementing sync retry in the application itself on reconnect and app resume, with optional Background Sync when supported.
- Rationale: Service workers are the standard mechanism for offline-capable web apps. However, Background Sync is not supported in Safari or iOS Safari, so automatic synchronization cannot rely on it alone. The reliable cross-platform approach is: cache the shell, queue records locally, detect reconnect/app resume, and flush the queue when the app is active.
- Alternatives considered:
  - Background Sync as the sole sync engine: Rejected because Safari and iOS Safari do not support it.
  - No service worker: Rejected because the application shell would not reliably load offline.

## Decision 7: Preserve the workbook schema and add compatibility rules in the app

- Decision: Keep the workbook table structure compatible with the provided examples and apply normalization rules in the application service layer.
- Rationale: The existing `ClientMaster` and `ClientHours` sheets already encode the operating model, so the app should adapt to them rather than force workbook redesign.
- Alternatives considered:
  - Redesign workbook columns immediately: Rejected because it adds migration risk.
  - Mirror workbook data into a separate app-specific schema: Rejected because it duplicates logic and storage.

### Compatibility rules

- `ClientMaster.Current` is treated as an active-flag field where `1`, `1.0`, or `1.00` means active.
- `ClientHours.Locations` maps to the user-facing session location field.
- New synchronized writes must store explicit `Fee` and `Locations` values even when derived from defaults so historical summaries stay stable if client defaults later change.
- `Hours` defaults to `1` for standard therapy sessions unless a later requirement introduces variable duration.
- `Private?` defaults to `p` unless later requirements introduce more visit types.
- Legacy `ClientHours` rows where `Fee` is blank use the current client default fee during summary calculation and are flagged in logs.

## Decision 8: Calculate history and monthly summary in the application, not in Excel formulas

- Decision: Read synchronized session rows from `ClientHours` and calculate history ordering and current-month summary inside the application.
- Rationale: Application-side calculation is easier to test and avoids coupling the UI to workbook formulas or report tabs.
- Alternatives considered:
  - Store formulas or pivot logic in Excel: Rejected because it makes troubleshooting and change management harder.
  - Maintain a separate summary store: Rejected because it adds avoidable duplication.

## Decision 9: Prevent duplicate workbook writes with client-generated sync identifiers

- Decision: Add a dedicated text column named `SyncId` to the `ClientHours` Excel table. Every locally captured session gets a client-generated sync identifier that is persisted in the offline queue and written into `ClientHours.SyncId` when synchronization succeeds.
- Rationale: Duplicate-safe retry is a hard requirement. A durable `SyncId` column lets the application detect whether a queued session was already written to the workbook after an ambiguous timeout or reconnect retry.
- Alternatives considered:
  - Trusting timestamp plus client plus date uniqueness: Rejected because legitimate sessions can share similar values.
  - Best-effort duplicate detection only in the client: Rejected because it cannot safely resolve ambiguous network failures.

### `SyncId` workbook column guidance

- Add the column to the `ClientHours` table, not `ClientMaster`.
- Column name: `SyncId`
- Data type: text/general format in Excel
- Existing historical rows may remain blank.
- Every newly synchronized offline-capable write must populate `SyncId` with the client-generated identifier.
- The value should be treated as immutable once written.
- The application should search for an existing `SyncId` before retrying a queued write after an uncertain failure.

## Decision 10: Use test-first coverage across domain, sync, and workbook boundaries

- Decision: Cover validation, summary logic, queue state transitions, and duplicate-safe sync behavior with unit tests, and cover workbook synchronization flows with integration and contract tests.
- Rationale: Offline queueing and synchronization increase the number of state transitions and the risk of subtle data-integrity bugs.
- Alternatives considered:
  - Manual testing only: Rejected because reconnect timing and duplicate-prevention logic need repeatable verification.
  - End-to-end browser tests as the only safety net: Rejected because they are heavier than necessary for the initial scope.
