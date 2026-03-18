# Tasks: Therapy Session Logging

**Input**: Design documents from `/specs/001-therapy-session-log/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Tests are REQUIRED by the constitution. Include test tasks for each user story before implementation tasks.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Single web app**: `src/ClientSessionLog.Web/`, `tests/ClientSessionLog.*/`
- **PWA assets**: `src/ClientSessionLog.Web/wwwroot/`
- **Feature docs**: `specs/001-therapy-session-log/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and the simplest viable structure

- [ ] T001 Create the solution and web project files in `ClientSessionLog.sln` and `src/ClientSessionLog.Web/ClientSessionLog.Web.csproj`
- [ ] T002 Create the test project files in `tests/ClientSessionLog.Unit/ClientSessionLog.Unit.csproj`, `tests/ClientSessionLog.Integration/ClientSessionLog.Integration.csproj`, `tests/ClientSessionLog.Contract/ClientSessionLog.Contract.csproj`, and `tests/ClientSessionLog.WebClient/package.json`
- [ ] T003 [P] Add ASP.NET Core, Microsoft.Identity.Web, and Graph integration package references in `src/ClientSessionLog.Web/ClientSessionLog.Web.csproj`
- [ ] T004 [P] Add xUnit, WebApplicationFactory, and JavaScript test tooling dependencies in `tests/ClientSessionLog.Unit/ClientSessionLog.Unit.csproj`, `tests/ClientSessionLog.Integration/ClientSessionLog.Integration.csproj`, `tests/ClientSessionLog.Contract/ClientSessionLog.Contract.csproj`, and `tests/ClientSessionLog.WebClient/package.json`
- [ ] T005 [P] Create the base application folders and placeholder files under `src/ClientSessionLog.Web/Pages/`, `src/ClientSessionLog.Web/Models/`, `src/ClientSessionLog.Web/Services/`, `src/ClientSessionLog.Web/Integrations/GraphWorkbook/`, `src/ClientSessionLog.Web/Configuration/`, and `src/ClientSessionLog.Web/wwwroot/`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T006 Configure application startup, Razor Pages, authentication, and DI wiring in `src/ClientSessionLog.Web/Program.cs`
- [ ] T007 [P] Add environment, workbook, and authentication settings scaffolding in `src/ClientSessionLog.Web/appsettings.json`, `src/ClientSessionLog.Web/appsettings.Development.json`, `src/ClientSessionLog.Web/Configuration/WorkbookOptions.cs`, and `src/ClientSessionLog.Web/Configuration/AuthOptions.cs`
- [ ] T008 [P] Implement shared Microsoft Graph workbook client abstractions in `src/ClientSessionLog.Web/Integrations/GraphWorkbook/IGraphWorkbookClient.cs`, `src/ClientSessionLog.Web/Integrations/GraphWorkbook/GraphWorkbookClient.cs`, and `src/ClientSessionLog.Web/Integrations/GraphWorkbook/GraphWorkbookModels.cs`
- [ ] T009 [P] Implement shared domain models in `src/ClientSessionLog.Web/Models/ClientMasterEntry.cs`, `src/ClientSessionLog.Web/Models/SessionDraft.cs`, `src/ClientSessionLog.Web/Models/OfflineSessionQueueItem.cs`, `src/ClientSessionLog.Web/Models/SessionRecord.cs`, `src/ClientSessionLog.Web/Models/CurrentMonthSummary.cs`, and `src/ClientSessionLog.Web/Models/LocationSessionSummary.cs`
- [ ] T010 Implement shared error handling and structured request logging in `src/ClientSessionLog.Web/Pages/Error.cshtml`, `src/ClientSessionLog.Web/Pages/Error.cshtml.cs`, and `src/ClientSessionLog.Web/Services/Diagnostics/RequestLoggingService.cs`
- [ ] T011 [P] Implement the PWA shell scaffold in `src/ClientSessionLog.Web/wwwroot/manifest.webmanifest`, `src/ClientSessionLog.Web/wwwroot/service-worker.js`, and `src/ClientSessionLog.Web/wwwroot/js/connectivity/pwa-bootstrap.js`
- [ ] T012 [P] Implement IndexedDB cache and queue infrastructure in `src/ClientSessionLog.Web/wwwroot/js/offline-queue/db.js`, `src/ClientSessionLog.Web/wwwroot/js/offline-queue/client-cache.js`, and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/session-queue.js`
- [ ] T013 [P] Implement shared sync API contracts in `src/ClientSessionLog.Web/Models/Sync/BootstrapResponse.cs`, `src/ClientSessionLog.Web/Models/Sync/SyncSessionRequest.cs`, and `src/ClientSessionLog.Web/Models/Sync/SyncSessionResult.cs`
- [ ] T014 Implement workbook schema validation for `ClientMaster`, `ClientHours`, and `SyncId` in `src/ClientSessionLog.Web/Services/WorkbookSchemaValidator.cs`

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Log a Client Session (Priority: P1) 🎯 MVP

**Goal**: Let users open a plain session-entry screen, load client defaults, save online immediately, and queue valid sessions locally when offline.

**Independent Test**: Select a client, confirm today/default values, save online and verify workbook persistence, then save offline and verify a pending local queue item is created.

### Tests for User Story 1 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T015 [P] [US1] Add unit tests for session defaulting and validation in `tests/ClientSessionLog.Unit/Sessions/SessionDraftServiceTests.cs`
- [ ] T016 [P] [US1] Add contract tests for bootstrap and initial session sync payloads in `tests/ClientSessionLog.Contract/Sessions/BootstrapAndSyncContractTests.cs`
- [ ] T017 [P] [US1] Add integration tests for the session entry page and online save flow in `tests/ClientSessionLog.Integration/Sessions/SessionEntryFlowTests.cs`
- [ ] T018 [P] [US1] Add web client tests for offline queue save and pending status feedback in `tests/ClientSessionLog.WebClient/sessions/session-entry.offline.test.js`

### Implementation for User Story 1

- [ ] T019 [P] [US1] Implement client-default and session-draft services in `src/ClientSessionLog.Web/Services/Sessions/ClientDefaultsService.cs` and `src/ClientSessionLog.Web/Services/Sessions/SessionDraftService.cs`
- [ ] T020 [P] [US1] Implement the session entry page model and markup in `src/ClientSessionLog.Web/Pages/Sessions/New.cshtml` and `src/ClientSessionLog.Web/Pages/Sessions/New.cshtml.cs`
- [ ] T021 [P] [US1] Implement bootstrap and immediate session sync route mappings in `src/ClientSessionLog.Web/Configuration/BootstrapRouteExtensions.cs` and `src/ClientSessionLog.Web/Configuration/SessionSyncRouteExtensions.cs`
- [ ] T022 [P] [US1] Implement client cache hydration and entry-form browser logic in `src/ClientSessionLog.Web/wwwroot/js/offline-queue/client-cache.js` and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/session-entry.js`
- [ ] T023 [US1] Wire the entry form to online immediate sync and offline local queue save in `src/ClientSessionLog.Web/Pages/Sessions/New.cshtml`, `src/ClientSessionLog.Web/Pages/Sessions/New.cshtml.cs`, and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/session-entry.js`
- [ ] T024 [US1] Add success, validation, and pending-sync feedback in `src/ClientSessionLog.Web/Services/Sessions/SessionCommandService.cs` and `src/ClientSessionLog.Web/Pages/Sessions/New.cshtml`

**Checkpoint**: User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - Review Session History (Priority: P2)

**Goal**: Let users view synchronized session history merged with pending or failed offline items.

**Independent Test**: Seed synchronized workbook rows and local queue items, open history, and verify reverse chronological ordering plus visible pending/failed states.

### Tests for User Story 2 ⚠️

- [ ] T025 [P] [US2] Add unit tests for merged history ordering and status mapping in `tests/ClientSessionLog.Unit/History/SessionHistoryServiceTests.cs`
- [ ] T026 [P] [US2] Add integration tests for the history page with synchronized and pending items in `tests/ClientSessionLog.Integration/History/HistoryPageTests.cs`
- [ ] T027 [P] [US2] Add web client tests for pending and failed status rendering in `tests/ClientSessionLog.WebClient/history/history-status.test.js`

### Implementation for User Story 2

- [ ] T028 [P] [US2] Implement history query models and service in `src/ClientSessionLog.Web/Models/History/SessionHistoryItem.cs` and `src/ClientSessionLog.Web/Services/History/SessionHistoryService.cs`
- [ ] T029 [US2] Implement the history page model and markup in `src/ClientSessionLog.Web/Pages/History/Index.cshtml` and `src/ClientSessionLog.Web/Pages/History/Index.cshtml.cs`
- [ ] T030 [US2] Add pending/failed sync status presentation and empty-state behavior in `src/ClientSessionLog.Web/Pages/History/Index.cshtml` and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/history-status.js`

**Checkpoint**: User Story 2 should be fully functional and testable independently

---

## Phase 5: User Story 3 - Synchronize Offline Sessions (Priority: P3)

**Goal**: Automatically synchronize queued offline sessions on reconnect or app resume without creating duplicate workbook rows.

**Independent Test**: Seed pending queue items, restore connectivity, verify automatic queue flush, populated `SyncId`, and no duplicate row creation on retry.

### Tests for User Story 3 ⚠️

- [ ] T031 [P] [US3] Add unit tests for queue state transitions and duplicate-safe sync decisions in `tests/ClientSessionLog.Unit/Sync/OfflineSyncServiceTests.cs`
- [ ] T032 [P] [US3] Add contract tests for `SyncId` handling and duplicate responses in `tests/ClientSessionLog.Contract/Sync/SessionSyncContractTests.cs`
- [ ] T033 [P] [US3] Add integration tests for reconnect sync and retry behavior in `tests/ClientSessionLog.Integration/Sync/ReconnectSyncTests.cs`
- [ ] T034 [P] [US3] Add web client tests for reconnect and app-resume queue flush behavior in `tests/ClientSessionLog.WebClient/sync/reconnect-sync.test.js`

### Implementation for User Story 3

- [ ] T035 [P] [US3] Implement `SyncId` lookup and workbook append orchestration in `src/ClientSessionLog.Web/Integrations/GraphWorkbook/SessionWorkbookRepository.cs` and `src/ClientSessionLog.Web/Services/Sync/OfflineSyncService.cs`
- [ ] T036 [P] [US3] Implement client refresh and duplicate-aware sync route mappings in `src/ClientSessionLog.Web/Configuration/ClientRefreshRouteExtensions.cs` and `src/ClientSessionLog.Web/Configuration/SessionSyncRouteExtensions.cs`
- [ ] T037 [P] [US3] Implement reconnect and app-resume sync client logic in `src/ClientSessionLog.Web/wwwroot/js/connectivity/network-monitor.js` and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/queue-sync.js`
- [ ] T038 [US3] Update the service worker and PWA bootstrap for cache management and optional Background Sync registration in `src/ClientSessionLog.Web/wwwroot/service-worker.js` and `src/ClientSessionLog.Web/wwwroot/js/connectivity/pwa-bootstrap.js`
- [ ] T039 [US3] Add sync failure recovery messaging and diagnostics in `src/ClientSessionLog.Web/Services/Sync/OfflineSyncNotifier.cs` and `src/ClientSessionLog.Web/Pages/Shared/_SyncStatusPartial.cshtml`

**Checkpoint**: User Story 3 should be fully functional and testable independently

---

## Phase 6: User Story 4 - View Current Month Summary (Priority: P4)

**Goal**: Show synchronized current-month totals and session counts by location without overstating totals because of pending offline items.

**Independent Test**: Seed synchronized workbook rows across multiple locations plus pending local items, open the summary page, and verify totals only include synchronized rows while pending counts remain separate.

### Tests for User Story 4 ⚠️

- [ ] T040 [P] [US4] Add unit tests for current-month summary calculations and fee fallback behavior in `tests/ClientSessionLog.Unit/Summary/CurrentMonthSummaryServiceTests.cs`
- [ ] T041 [P] [US4] Add integration tests for the summary page totals by location in `tests/ClientSessionLog.Integration/Summary/CurrentMonthSummaryPageTests.cs`
- [ ] T042 [P] [US4] Add web client tests for summary zero-state and pending-count presentation in `tests/ClientSessionLog.WebClient/summary/current-month-summary.test.js`

### Implementation for User Story 4

- [ ] T043 [P] [US4] Implement summary view models and calculation service in `src/ClientSessionLog.Web/Models/Summary/CurrentMonthSummaryViewModel.cs` and `src/ClientSessionLog.Web/Services/Summary/CurrentMonthSummaryService.cs`
- [ ] T044 [US4] Implement the current-month summary page model and markup in `src/ClientSessionLog.Web/Pages/Summary/CurrentMonth.cshtml` and `src/ClientSessionLog.Web/Pages/Summary/CurrentMonth.cshtml.cs`
- [ ] T045 [US4] Add pending-offline count presentation and zero-state behavior in `src/ClientSessionLog.Web/Pages/Summary/CurrentMonth.cshtml`

**Checkpoint**: All user stories should now be independently functional

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] T046 [P] Update workbook schema and setup documentation in `docs/schema_egs/ClientHours.md` and `specs/001-therapy-session-log/quickstart.md`
- [ ] T047 Refine logging, retry thresholds, and failure messaging in `src/ClientSessionLog.Web/Services/Sync/OfflineSyncService.cs`, `src/ClientSessionLog.Web/Services/Diagnostics/RequestLoggingService.cs`, and `src/ClientSessionLog.Web/Services/Sync/OfflineSyncNotifier.cs`
- [ ] T048 [P] Add regression coverage for combined online/offline flows in `tests/ClientSessionLog.Integration/Regression/OfflineOnlineRegressionTests.cs` and `tests/ClientSessionLog.WebClient/regression/pwa-shell-regression.test.js`
- [ ] T049 Harden token handling and offline storage safeguards in `src/ClientSessionLog.Web/Program.cs` and `src/ClientSessionLog.Web/wwwroot/js/offline-queue/db.js`
- [ ] T050 Run the quickstart validation flow and record any fixes in `specs/001-therapy-session-log/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel if staffed
  - Or sequentially in priority order (P1 → P2 → P3 → P4)
- **Polish (Phase 7)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational - MVP path
- **User Story 2 (P2)**: Can start after Foundational - independent if synchronized and pending data are seeded for testing
- **User Story 3 (P3)**: Can start after Foundational - independent if queue items are seeded for testing
- **User Story 4 (P4)**: Can start after Foundational - independent if synchronized workbook rows are seeded for testing

### Within Each User Story

- Tests MUST be written and fail before implementation
- Models and service contracts before route/page wiring
- Browser queue/sync logic before final UI wiring that depends on it
- Core implementation before diagnostics and polish inside the story

### Parallel Opportunities

- Setup tasks marked `[P]` can run in parallel
- Foundational tasks marked `[P]` can run in parallel
- Once Foundational completes, different user stories can be assigned in parallel
- Contract, integration, unit, and web client tests within a story can run in parallel
- Service and client-side implementation tasks in different files can run in parallel

---

## Parallel Example: User Story 1

```text
T015 SessionDraftServiceTests.cs
T016 BootstrapAndSyncContractTests.cs
T017 SessionEntryFlowTests.cs
T018 session-entry.offline.test.js

T019 ClientDefaultsService.cs + SessionDraftService.cs
T020 New.cshtml + New.cshtml.cs
T021 BootstrapRouteExtensions.cs + SessionSyncRouteExtensions.cs
T022 client-cache.js + session-entry.js
```

## Parallel Example: User Story 2

```text
T025 SessionHistoryServiceTests.cs
T026 HistoryPageTests.cs
T027 history-status.test.js

T028 SessionHistoryItem.cs + SessionHistoryService.cs
T029 Index.cshtml + Index.cshtml.cs
```

## Parallel Example: User Story 3

```text
T031 OfflineSyncServiceTests.cs
T032 SessionSyncContractTests.cs
T033 ReconnectSyncTests.cs
T034 reconnect-sync.test.js

T035 SessionWorkbookRepository.cs + OfflineSyncService.cs
T036 ClientRefreshRouteExtensions.cs + SessionSyncRouteExtensions.cs
T037 network-monitor.js + queue-sync.js
```

## Parallel Example: User Story 4

```text
T040 CurrentMonthSummaryServiceTests.cs
T041 CurrentMonthSummaryPageTests.cs
T042 current-month-summary.test.js

T043 CurrentMonthSummaryViewModel.cs + CurrentMonthSummaryService.cs
T044 CurrentMonth.cshtml + CurrentMonth.cshtml.cs
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Confirm online save, offline queue save, and pending feedback work end-to-end
5. Demo the MVP before expanding scope

### Incremental Delivery

1. Complete Setup + Foundational → foundation ready
2. Add User Story 1 → validate session entry online and offline
3. Add User Story 2 → validate merged history view
4. Add User Story 3 → validate reconnect sync and duplicate-safe retries
5. Add User Story 4 → validate synchronized monthly totals
6. Finish Polish → run quickstart validation and regression coverage

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
   - Developer D: User Story 4
3. Integrate each story behind passing tests before moving to polish

---

## Notes

- `[P]` tasks touch different files and can be worked in parallel
- `[US#]` labels map each task directly to a user story for traceability
- `SyncId` support in the workbook is assumed to be available before User Story 3 implementation is validated
- Avoid introducing extra server infrastructure beyond the single web app and workbook